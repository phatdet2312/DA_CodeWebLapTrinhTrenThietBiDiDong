// Controllers/HoaDonDichVuController.cs

using Azure;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;

using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.VnPay;

namespace WebsiteSmartHealthHome.Controllers

{

    [Authorize(Roles = "Customer")]

    public class HoaDonDichVuController : Controller

    {
        private readonly IEmailService _emailervice;

        private readonly IKhachHangRepository _khachHangRepository;

        private readonly ICT_DichVuRepository _ctDichVuRepository;

        private readonly IHD_DichVuRepository _hdDichVuRepository;

        private readonly ICT_HDDVRepository _ctHddvRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
      private readonly ApplicationDbContext _context;
        private readonly IVnPayService _vnPayService;
        private readonly IConfiguration _configuration;

        public HoaDonDichVuController(
            IEmailService emailservice,
            IKhachHangRepository khachHangRepository,

            ICT_DichVuRepository ctDichVuRepository,
            ITrangThaiRepository trangThaiRepository,
            IHD_DichVuRepository hdDichVuRepository,

            ICT_HDDVRepository ctHddvRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            IPTTTRepository ptttRepository,
            IVnPayService vnPayService,
            IConfiguration configuration,

            ApplicationDbContext context)

        {
            _emailervice = emailservice;
            _khachHangRepository = khachHangRepository;

            _ctDichVuRepository = ctDichVuRepository;

            _hdDichVuRepository = hdDichVuRepository;
            _trangThaiRepository = trangThaiRepository;
            _ctHddvRepository = ctHddvRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;   
            _ptttRepository = ptttRepository;
            _vnPayService = vnPayService;
            _configuration = configuration;

            _context = context;

        }

        // GET: /HoaDonDichVu/ThanhToanDichVu?maDV=1&maCanHo=5&maKy=3

        public IActionResult ThanhToanDichVu(int maDV, int maCanHo, int maKy)

        {

            return View();

        }

        [HttpGet]

        public async Task<IActionResult> LayThongTinCanHoKy(int maDV, int maCanHo, int maKy)

        {

            var ct = await _ctDichVuRepository.GetByIdAsync(maDV, maCanHo, maKy);

            if (ct == null) return Json(new { success = false });

            return Json(new

            {

                success = true,

                data = new

                {

                    tenCanHo = ct.CanHo.TenCanHo,

                    toaNhaTang = $"{ct.CanHo.Tang.ToaNha.TenToaNha} - {ct.CanHo.Tang.TenTang}",

                    tenKy = ct.ky.TenKy,

                    ngayDenHan = ct.NgayDenHan?.ToString("dd/MM/yyyy")

                }

            });

        }

        [HttpGet]

        public async Task<IActionResult> LayDanhSachPTTT()

        {

            var ds = await _ptttRepository.GetAllAsync();

            return Json(new { success = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });

        }

        [HttpGet]

        public async Task<IActionResult> LayDichVuCanThanhToan(int maDV)

        {

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var dsKyChuaThanhToan = await _ctDichVuRepository.GetKyChuaThanhToanByDichVuAsync(kh.MaKH, maDV);

            if (!dsKyChuaThanhToan.Any())

                return Json(new { success = false, thongDiep = "Không có kỳ nào chưa thanh toán!" });

            var data = dsKyChuaThanhToan.Select(ct => new

            {

                maCanHo = ct.MaCanHo,

                maKy = ct.MaKy,

                tenCanHo = ct.CanHo.TenCanHo,

                toaNhaTang = $"{ct.CanHo.Tang.ToaNha.TenToaNha} - {ct.CanHo.Tang.TenTang}",

                tenKy = ct.ky.TenKy,

                ngayDenHan = ct.NgayDenHan?.ToString("dd/MM/yyyy") ?? "Không có hạn",

                gia = ct.Gia.Value,

                tenDV = ct.DichVu.TenDV,
                urlAnh = ct.urlAnh

            }).ToList();

            return Json(new { success = true, data });

        }

        //lấy MaTT từ tên
        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var trangThai = await _trangThaiRepository.GetByTenAsync(tenTrangThai);
            return trangThai.MaTT;
        }

        [HttpPost]
        public async Task<IActionResult> XacNhanThanhToanDichVu(
            int maDV,
            int[] maKyList,
            int[] maCanHoList,
            int maPT, string? tenTT)
        {
            if (maKyList == null || maKyList.Length == 0 ||
                maCanHoList == null || maCanHoList.Length != maKyList.Length)
                return Json(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);

            // Thay thế đoạn for cũ bằng đoạn này – HOÀN HẢO, CHÍNH XÁC 100%
            var dsCTCanThanhToan = new List<(CT_DichVu ct, long conThieu)>();

            // Lấy MaTT "Đã thanh toán" một lần duy nhất
            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");


            // Lấy danh sách MaHDDV có trạng thái MỚI NHẤT là "Đã thanh toán"
            var maHDDVDaThanhToan = await _lsTTHDDVRepository.GetMaHDDVDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDDVRepository.GetMaHDDVDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDDVDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < maKyList.Length; i++)
            {
                int maCanHo = maCanHoList[i];
                int maKy = maKyList[i];

                var ct = await _ctDichVuRepository.GetByIdAsync(maDV, maCanHo, maKy);
                if (ct == null || !ct.Gia.HasValue || ct.Gia <= 0)
                    continue;

                // Tính tổng đã thanh toán từ các hóa đơn CÓ TRẠNG THÁI "Đã thanh toán"
                long tongDaThanhToan = await _ctHddvRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(
                    maDV, maCanHo, maKy, hoaDonBiKhoa);

                long conThieu = ct.Gia.Value - tongDaThanhToan;

                if (conThieu > 0)
                {
                    dsCTCanThanhToan.Add((ct, conThieu));
                }
            }

            if (!dsCTCanThanhToan.Any())
                return Json(new { thanhCong = false, thongDiep = "Kỳ đã được thanh toán đủ hoặc có người đang thực hiện thanh toán vui lòng kiểm tra hoá đơn hoặc thử lại sau 45s!" });

            // Tạo hóa đơn
            var hoaDon = new HD_DichVu
            {
                MaKH = kh.MaKH,
                MaPT = maPT,
                NgayThanhToan = DateTime.Now
            };
            await _hdDichVuRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            // Tạo chi tiết – chỉ phần còn thiếu
            var chiTiets = dsCTCanThanhToan.Select(item => new CT_HDDV
            {
                MaDV = maDV,
                MaCanHo = item.ct.MaCanHo,
                MaKy = item.ct.MaKy,
                MaHDDV = hoaDon.MaHDDV,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();


            await _ctHddvRepository.AddRangeAsync(chiTiets);

            int maTTDaThanhToan = await LayMaTrangThaiTheoTen(tenTT);

            var lichSu = new LS_TTHDDV
            {
                MaHDDV = hoaDon.MaHDDV,
                MaTT = maTTDaThanhToan,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = $"Đã tạo thanh toán"
            };
            await _lsTTHDDVRepository.AddAsync(lichSu);
            await _emailervice.GuiEmailThanhToanDichVuThanhCongAsync(lichSu.MaHDDV, kh.User.Email);
            long tongTienThanhToan = chiTiets.Sum(x => x.DonGia);

            return Json(new
            {
                thanhCong = true,
                thongDiep = $"Thanh toán thành công {chiTiets.Count} kỳ (bù thiếu {tongTienThanhToan:#,##0} ₫)!",
                tongTien = tongTienThanhToan,
                maHoaDon = hoaDon.MaHDDV
            });
        }



        [HttpPost]
        public async Task<IActionResult> TaoHoaDonVaChuyenVnpay(
            int maDV,
            int[] maKyList,
            int[] maCanHoList,
            int maPT,string? tenTT)
        {
            // DÙNG LẠI HOÀN TOÀN LOGIC ĐÃ CÓ – CHỈ THÊM TRẢ VỀ MaHDDV
            var ketQua = await XacNhanThanhToanDichVu(maDV, maKyList, maCanHoList, maPT, tenTT);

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
                OrderDescription = $"Thanh toán dịch vụ cư dân - Hóa đơn #{maHoaDon}",
                OrderType = "service_payment",
                Name = "Thanh toán phí dịch vụ|service_payment"
            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);

            return Json(new { thanhCong = true, urlVnpay, maHoaDon });
        }


        // ACTION CALLBACK TỪ VNPAY (bạn đã có sẵn rồi, chỉ cần đảm bảo tên route đúng)
        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);

            if (response.Success && response.VnPayResponseCode == "00")
            {
                if (int.TryParse(response.OrderId, out int maHoaDon))
                {
                    var hoaDon = await _hdDichVuRepository.GetByIdAsync(maHoaDon);
                    if (hoaDon != null)
                    {
                        // Cập nhật trạng thái thanh toán thành công
                        int maTTDaThanhToan = await LayMaTrangThaiTheoTen("Đã Thanh Toán");
                        var lichSu = new LS_TTHDDV
                        {
                            MaHDDV = maHoaDon,
                            MaTT = maTTDaThanhToan, // Đã thanh toán
                            ThoiGianThayDoi = DateTime.Now,
                            GhiChu = $"Thanh toán thành công qua VnPay - Mã GD: {response.TransactionId}"
                        };
                        await _lsTTHDDVRepository.AddAsync(lichSu);
                    }
                }
            }

            return View("PaymentResult", response);
        }


        [HttpPost]
        public async Task<IActionResult> CapNhatHeartbeat(int maHoaDon)
        {
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");

            // Lấy bản ghi "Đang thanh toán" MỚI NHẤT của hóa đơn này
            var lichSuHienTai = await _lsTTHDDVRepository.GetLatestByMaHDDVAndMaTTAsync(
                maHoaDon,
                trangThaiDangThanhToan);

            if (lichSuHienTai == null)
            {
                // Nếu chưa có → tạo mới 1 lần duy nhất
                lichSuHienTai = new LS_TTHDDV
                {
                    MaHDDV = maHoaDon,
                    MaTT = trangThaiDangThanhToan,
                    ThoiGianThayDoi = DateTime.Now,
                    GhiChu = "Bắt đầu thanh toán VNPAY"
                };
                await _lsTTHDDVRepository.AddAsync(lichSuHienTai);
            }
            else
            {
                // Nếu đã có → CHỈ CẬP NHẬT THỜI GIAN
                lichSuHienTai.ThoiGianThayDoi = DateTime.Now;
                lichSuHienTai.GhiChu = "Heartbeat – người dùng vẫn đang thanh toán VNPAY";
                await _lsTTHDDVRepository.UpdateAsync(lichSuHienTai); // ← DÙNG REPOSITORY!
            }

            return Ok();
        }
    }

}

