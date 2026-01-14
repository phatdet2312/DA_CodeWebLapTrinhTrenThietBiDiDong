//Controller/HoaDonHopDongController.cs

using System.Runtime.InteropServices;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.VnPay;

namespace WebsiteSmartHealthHome.Controllers
{
    [Authorize(Roles = "Customer")]
    public class HoaDonHopDongController : Controller
    {
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICT_ThanhToanRepository _ctThanhToanRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ICT_HDHDRepository _ctHdhdRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly ApplicationDbContext _context;
        private readonly IVnPayService _vnPayService;
        private readonly IConfiguration _configuration;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IEmailService _emailervice;

        public HoaDonHopDongController(
            IEmailService emailservice,

            IKhachHangRepository khachHangRepository,
            ICT_ThanhToanRepository ctThanhToanRepository,
            ITrangThaiRepository trangThaiRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ICT_HDHDRepository ctHdhdRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            IPTTTRepository ptttRepository,
            IVnPayService vnPayService,
            IConfiguration configuration,
            IHopDongRepository hopDongRepository,
            ApplicationDbContext context,
            UserManager<ThongTinNguoiDung> userManager)
        {
            _khachHangRepository = khachHangRepository;
            _ctThanhToanRepository = ctThanhToanRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _trangThaiRepository = trangThaiRepository;
            _ctHdhdRepository = ctHdhdRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _hopDongRepository = hopDongRepository;
            _ptttRepository = ptttRepository;
            _vnPayService = vnPayService;
            _configuration = configuration;
            _context = context;
            _userManager = userManager;
            _emailervice = emailservice;

        }

        // GET: /HoaDonHopDong/ThanhToanHopDong?maLoaiTT=1
        public IActionResult ThanhToanHopDong(int maLoaiTT)
        {
            ViewBag.MaLoaiTT = maLoaiTT;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachPTTT()
        {
            var ds = await _ptttRepository.GetAllAsync();
            return Json(new { success = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });
        }

        [HttpGet]
        public async Task<IActionResult> LayHopDongCanThanhToan(int maLoaiTT)
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var dsKyChuaThanhToan = await _ctThanhToanRepository.GetKyTTChuaThanhToanByLoaiTTAsync(kh.MaKH, maLoaiTT);
            if (!dsKyChuaThanhToan.Any())
                return Json(new { success = false, thongDiep = "Không có kỳ nào chưa thanh toán!" });

            var data = dsKyChuaThanhToan.Select(ct => new
            {
                maCanHo = ct.MaCanHo,
                maKyTT = ct.MaKyTT,
                tenCanHo = ct.CanHo.TenCanHo,
                toaNhaTang = $"{ct.CanHo.Tang.ToaNha.TenToaNha} - {ct.CanHo.Tang.TenTang}",
                tenKy = ct.kyTT.TenKyTT,
                ngayDenHan = ct.NgayDenHan?.ToString("dd/MM/yyyy") ?? "Không có hạn",
                gia = ct.Gia.Value,
                tenLoaiTT = ct.LoaiTTHD.TenLoaiTT
            }).ToList();

            return Json(new { success = true, data });
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var trangThai = await _trangThaiRepository.GetByTenAsync(tenTrangThai);
            return trangThai.MaTT;
        }

        [HttpPost]
        public async Task<IActionResult> XacNhanThanhToanHopDong(
            int maLoaiTT,
            int[] maKyTTList,
            int[] maCanHoList,
            int maPT, string? tenTT)
        {
            if (maKyTTList == null || maKyTTList.Length == 0 ||
                maCanHoList == null || maCanHoList.Length != maKyTTList.Length)
                return Json(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var dsCTCanThanhToan = new List<(CT_ThanhToan ct, long conThieu)>();
            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");

            var maHDHDDaThanhToan = await _lsTTHDHDRepository.GetMaHDHDDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDHDRepository.GetMaHDDHDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDHDDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < maKyTTList.Length; i++)
            {
                int maCanHo = maCanHoList[i];
                int maKyTT = maKyTTList[i];
                var ct = await _ctThanhToanRepository.GetByIdAsync(maLoaiTT, maCanHo, maKyTT);
                if (ct == null || !ct.Gia.HasValue || ct.Gia <= 0) continue;

                long tongDaThanhToan = await _ctHdhdRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(maLoaiTT, maCanHo, maKyTT, hoaDonBiKhoa);
                long conThieu = ct.Gia.Value - tongDaThanhToan;
                if (conThieu > 0)
                {
                    dsCTCanThanhToan.Add((ct, conThieu));
                }
            }

            if (!dsCTCanThanhToan.Any())
                return Json(new { thanhCong = false, thongDiep = "Kỳ đã được thanh toán đủ hoặc có người đang thực hiện thanh toán vui lòng kiểm tra hoá đơn hoặc thử lại sau 45s!" });
            var hopDong = await _hopDongRepository.GetHopDongHienTaiCuaKhachHangAsync(kh.MaKH);
            var hoaDon = new HD_HopDong
            {
                MaHopDong = hopDong?.MaHopDong ?? 0, // Có thể để null nếu không bắt buộc
                MaPT = maPT,
                NgayThanhToan = DateTime.Now
            };
            await _hdHopDongRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            var chiTiets = dsCTCanThanhToan.Select(item => new CT_HDHD
            {
                MaLoaiTT = maLoaiTT,
                MaCanHo = item.ct.MaCanHo,
                MaKyTT = item.ct.MaKyTT,
                MaHDHD = hoaDon.MaHDHD,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();
            await _ctHdhdRepository.AddRangeAsync(chiTiets);

            int maTTDaThanhToan = await LayMaTrangThaiTheoTen(tenTT);
            var lichSu = new LS_TTHDHD
            {
                MaHDHD = hoaDon.MaHDHD,
                MaTT = maTTDaThanhToan,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = $"Đã tạo thanh toán"
            };
            await _lsTTHDHDRepository.AddAsync(lichSu);
            await _emailervice.GuiEmailThanhToanHopDongThanhCongAsync(lichSu.MaHDHD, hoaDon.HopDong.KhachHang.User.Email);

            long tongTienThanhToan = chiTiets.Sum(x => x.DonGia);
            return Json(new
            {
                thanhCong = true,
                thongDiep = $"Thanh toán thành công {chiTiets.Count} kỳ (bù thiếu {tongTienThanhToan:#,##0} ₫)!",
                tongTien = tongTienThanhToan,
                maHoaDon = hoaDon.MaHDHD
            });
        }

        [HttpPost]
        public async Task<IActionResult> TaoHoaDonVaChuyenVnpay(
            int maLoaiTT,
            int[] maKyTTList,
            int[] maCanHoList,
            int maPT, string? tenTT)
        {
            var ketQua = await XacNhanThanhToanHopDong(maLoaiTT, maKyTTList, maCanHoList, maPT, tenTT);
            var jsonResult = ketQua as JsonResult;
            var data = jsonResult?.Value;
            if (data == null || !(bool)data.GetType().GetProperty("thanhCong")!.GetValue(data))
            {
                return Json(new { thanhCong = false, thongDiep = data?.GetType().GetProperty("thongDiep")?.GetValue(data) ?? "Lỗi hệ thống" });
            }

            var tongTien = (long)data.GetType().GetProperty("tongTien")!.GetValue(data);
            var maHoaDon = (int)data.GetType().GetProperty("maHoaDon")!.GetValue(data);

            var thongTinThanhToan = new PaymentInformationModel
            {
                OrderId = maHoaDon,
                Amount = tongTien,
                OrderDescription = $"Thanh toán hợp đồng - Hóa đơn #{maHoaDon}",
                OrderType = "contract_payment",
                Name = "Thanh toán hợp đồng|contract_payment"
            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);
            return Json(new { thanhCong = true, urlVnpay, maHoaDon });
        }

        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);
            if (response.Success && response.VnPayResponseCode == "00")
            {
                if (int.TryParse(response.OrderId, out int maHoaDon))
                {
                    var hoaDon = await _hdHopDongRepository.GetByIdAsync(maHoaDon);
                    if (hoaDon != null)
                    {
                        int maTTDaThanhToan = await LayMaTrangThaiTheoTen("Đã Thanh Toán");
                        var lichSu = new LS_TTHDHD
                        {
                            MaHDHD = maHoaDon,
                            MaTT = maTTDaThanhToan,
                            ThoiGianThayDoi = DateTime.Now,
                            GhiChu = $"Thanh toán thành công qua VnPay - Mã GD: {response.TransactionId}"
                        };
                        await _lsTTHDHDRepository.AddAsync(lichSu);
                    }
                }
            }
            return View("PaymentResult", response);
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatHeartbeat(int maHoaDon)
        {
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");
            var lichSuHienTai = await _lsTTHDHDRepository.GetLatestByMaHDHDAndMaTTAsync(maHoaDon, trangThaiDangThanhToan);
            if (lichSuHienTai == null)
            {
                lichSuHienTai = new LS_TTHDHD
                {
                    MaHDHD = maHoaDon,
                    MaTT = trangThaiDangThanhToan,
                    ThoiGianThayDoi = DateTime.Now,
                    GhiChu = "Bắt đầu thanh toán VNPAY"
                };
                await _lsTTHDHDRepository.AddAsync(lichSuHienTai);
            }
            else
            {
                lichSuHienTai.ThoiGianThayDoi = DateTime.Now;
                lichSuHienTai.GhiChu = "Heartbeat – người dùng vẫn đang thanh toán VNPAY";
                await _lsTTHDHDRepository.UpdateAsync(lichSuHienTai);
            }
            return Ok();
        }
    }
}
