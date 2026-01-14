//Controller/ThanhToanMuaThueCanHoController.cs

using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.VnPay;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Controllers
{
    [Authorize(Roles = "Customer")]
    public class ThanhToanMuaThueCanHoController : Controller
    {
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ILoaiHopDongRepository _loaiHopDongRepository;
        private readonly IVaiTroHDRepository _vaiTroHDRepository;
        private readonly ICT_ThanhToanRepository _ctThanhToanRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ICT_HDHDRepository _ctHdhdRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly IKyTTRepository _kyTTRepository;
        private readonly ILoaiTTHDRepository _loaiTTHDRepository;
       private readonly IVnPayService _vnPayService;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly ApplicationDbContext _context;

        public ThanhToanMuaThueCanHoController(
            IKhachHangRepository khachHangRepository,
            ICanHoRepository canHoRepository,
            IHopDongRepository hopDongRepository,
            ILoaiHopDongRepository loaiHopDongRepository,
            IVaiTroHDRepository vaiTroHDRepository,
            ICT_ThanhToanRepository ctThanhToanRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ICT_HDHDRepository ctHdhdRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            IPTTTRepository ptttRepository,
            IKyTTRepository kyTTRepository,
            ILoaiTTHDRepository loaiTTHDRepository,
            IVnPayService vnPayService,
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context)
        {
            _khachHangRepository = khachHangRepository;
            _canHoRepository = canHoRepository;
            _hopDongRepository = hopDongRepository;
            _loaiHopDongRepository = loaiHopDongRepository;
            _vaiTroHDRepository = vaiTroHDRepository;
            _ctThanhToanRepository = ctThanhToanRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _ctHdhdRepository = ctHdhdRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _ptttRepository = ptttRepository;
            _kyTTRepository = kyTTRepository;
            _loaiTTHDRepository = loaiTTHDRepository;
            _vnPayService = vnPayService;
            _userManager = userManager;
            _context = context;
        }

        // GET: /ThanhToanMuaThueCanHo/Index
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachPTTT()
        {
            var ds = await _ptttRepository.GetAllAsync();
            return Json(new { success = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });
        }

        // Nhận danh sách căn hộ + loại (mua hoặc thuê)
        [HttpPost]
        public async Task<IActionResult> LayCanHoCanThanhToan(int[] maCanHoList, string[] loaiList)
        {
            if (maCanHoList == null || loaiList == null || maCanHoList.Length != loaiList.Length || maCanHoList.Length == 0)
                return Json(new { success = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var result = new List<object>();
            long tongTien = 0;

            for (int i = 0; i < maCanHoList.Length; i++)
            {
                var canHo = await _canHoRepository.GetByIdAsync(maCanHoList[i]);
                if (canHo == null) continue;

                long gia = loaiList[i] == "mua" ? (canHo.Gia ?? 0) : (canHo.GiaThue ?? 0);
                if (gia <= 0) continue;
                long giaCoc = 1000000;
                tongTien += giaCoc;

                result.Add(new
                {
                    maCanHo = canHo.MaCanHo,
                    tenCanHo = canHo.TenCanHo,
                    toaNhaTang = $"{canHo.Tang?.ToaNha?.TenToaNha} - {canHo.Tang?.TenTang}",
                    gia = gia,
                    loai = loaiList[i] // mua hoặc thuê
                });
            }

            return Json(new
            {
                success = true,
                data = result,
                tongTien = tongTien
            });
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var tt = await _context.TrangThai.FirstOrDefaultAsync(t => t.TenTT == tenTrangThai);
            return tt?.MaTT ?? 0;
        }

        [HttpPost]
        public async Task<IActionResult> XacNhanThanhToanMuaThue(
            int[] maCanHoList, string[] loaiList, int maPT, string? tenTT)
        {
            if (maCanHoList == null || loaiList == null || maCanHoList.Length != loaiList.Length || maCanHoList.Length == 0)
                return Json(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var hopDongList = new List<HopDong>();
            var ctThanhToanList = new List<(CT_ThanhToan ct, long conThieu)>();
            long tongTienThanhToan = 0;


            var loaiTTTraTruoc = await _loaiTTHDRepository.LayLoaiTTHDTuTenAsync("Đặt cọc");
            var kyTTCoc = await _kyTTRepository.LayKyTTTuTenAsync("Cọc");



            //Kiểm tra xem có ai đang thanh toán không

            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");
            

            var maHDHDDaThanhToan = await _lsTTHDHDRepository.GetMaHDHDDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDHDRepository.GetMaHDDHDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDHDDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < maCanHoList.Length; i++)
            {
                int maCanHo = maCanHoList[i];
                int maKyTT = kyTTCoc.MaKyTT;
                var canHo = await _canHoRepository.GetByIdAsync(maCanHoList[i]);
                var ct = new CT_ThanhToan();
                    ct = await _ctThanhToanRepository.GetByIdAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT);
                if (ct == null)
                {
                    // Tạo CT_ThanhToan (cọc 1 triệu)
                    var ctThanhToan = new CT_ThanhToan
                    {
                        MaLoaiTT = loaiTTTraTruoc.MaLoaiTT,
                        MaCanHo = canHo.MaCanHo,
                        MaKyTT = kyTTCoc.MaKyTT,
                        Gia = 1000000,
                        NgayDenHan = DateTime.Now.AddDays(1),
                        GhiChu = "Tiền cọc đặt mua/thuê căn hộ"
                    };
                    await _ctThanhToanRepository.AddAsync(ctThanhToan);
                    ct = await _ctThanhToanRepository.GetByIdAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT);
                }
                

                long tongDaThanhToan = await _ctHdhdRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT, hoaDonBiKhoa);
                long conThieu = ct.Gia.Value - tongDaThanhToan;
                if (conThieu > 0)
                {
                    ctThanhToanList.Add((ct, conThieu));
                }
            }

            if (!ctThanhToanList.Any())
                return Json(new { thanhCong = false, thongDiep = "Tất cả kỳ đã được thanh toán đủ!" });







            // Lấy MaLoaiHD, MaVaiTroHD, LoaiTT "Trả trước", KyTT "Cọc"
            var loaiMua = await _loaiHopDongRepository.LayLoaiHoDongTuTenAsync("Mua/Bán");
            var loaiThue = await _loaiHopDongRepository.LayLoaiHoDongTuTenAsync("Thuê");
            var vaiTroMua = await _vaiTroHDRepository.LayVaiTriHDTuTenAsync("Người mua");
            var vaiTroThue = await _vaiTroHDRepository.LayVaiTriHDTuTenAsync("Người thuê");
            

            if (loaiTTTraTruoc == null || kyTTCoc == null)
                return Json(new { thanhCong = false, thongDiep = "Không tìm thấy loại trả trước hoặc kỳ cọc!" });

            

            for (int i = 0; i < maCanHoList.Length; i++)
            {
                var canHo = await _canHoRepository.GetByIdAsync(maCanHoList[i]);
                if (canHo == null) continue;

                bool laMua = loaiList[i] == "mua";
                long gia = laMua ? (canHo.Gia ?? 0) : (canHo.GiaThue ?? 0);
                if (gia <= 0) continue;

                tongTienThanhToan += 1000000;

                bool? trangThaiHD = null;
                if(tenTT == "Chờ thanh toán")
                {
                    trangThaiHD = false;
                }
                // Tạo Hợp đồng
                var hopDong = new HopDong
                {
                    MaKH = kh.MaKH,
                    MaCanHo = canHo.MaCanHo,
                    MaLoaiHD = laMua ? loaiMua.MaLoaiHD : loaiThue.MaLoaiHD,
                    MaVaiTroHD = laMua ? vaiTroMua.MaVaitroHD : vaiTroThue.MaVaitroHD,
                    GiaTriCanHo = canHo.Gia,
                    GiaThoaThuan = gia,
                    NgayLap = DateTime.Now,
                    NgayXuLyDuKien = DateTime.Now.AddDays(1),
                    NgayHieuLuc = null,
                    NgayHetHan = null,
                    DiaChiKyHopDong = null,
                    UrlAnhHD = null,
                    SDTNhanLienLac = kh.DTKH,
                    SoLanDoiTT = 0,
                    TrạngThaiHD = trangThaiHD
                };
                await _hopDongRepository.AddAsync(hopDong);
                hopDongList.Add(hopDong);
               
            }

            if (!hopDongList.Any())
                return Json(new { thanhCong = false, thongDiep = "Không có căn hộ hợp lệ để thanh toán!" });

            var layHopDongVuaTao = new HopDong();
            if (maCanHoList.Any())
            {
                layHopDongVuaTao = await _hopDongRepository.LayHopDongTuaMaKhachHangVaMaCanHoAsync(kh.MaKH, maCanHoList[0]);
            }
           
 
            // Tạo hoá đơn
            var hoaDon = new HD_HopDong
            {
                MaHopDong = layHopDongVuaTao.MaHopDong,
                MaPT = maPT,
                NgayThanhToan = DateTime.Now,
                GhiChu = "CanHoList:" + string.Join(",", maCanHoList)
            };
            await _hdHopDongRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            // Tạo chi tiết hoá đơn

            var chiTiets = ctThanhToanList.Select(item => new CT_HDHD
            {
                MaLoaiTT = loaiTTTraTruoc.MaLoaiTT,
                MaCanHo = item.ct.MaCanHo,
                MaKyTT = item.ct.MaKyTT,
                MaHDHD = hoaDon.MaHDHD,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();
            await _ctHdhdRepository.AddRangeAsync(chiTiets);


            // Lịch sử trạng thái
            int maTT = await LayMaTrangThaiTheoTen(tenTT ?? "Đang thanh toán");
            var lichSu = new LS_TTHDHD
            {
                MaHDHD = hoaDon.MaHDHD,
                MaTT = maTT,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = "Tạo hoá đơn đặt cọc mua/thuê căn hộ"
            };
            await _lsTTHDHDRepository.AddAsync(lichSu);

            return Json(new
            {
                thanhCong = true,
                thongDiep = $"Tạo thành công {hopDongList.Count} hợp đồng và hoá đơn cọc!",
                tongTien = tongTienThanhToan,
                maHoaDon = hoaDon.MaHDHD
            });
        }

        [HttpPost]

        public async Task<IActionResult> TaoHoaDonVaChuyenVnpay(

     int[] maCanHoList, string[] loaiList, int maPT, string? tenTT)

        {

            var ketQua = await XacNhanThanhToanMuaThue(maCanHoList, loaiList, maPT, tenTT);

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

                OrderDescription = $"Đặt cọc mua/thuê căn hộ - Hoá đơn #{maHoaDon}",

                OrderType = "buy_rent_deposit",

                Name = "Đặt cọc căn hộ|buy_rent_deposit"

            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);

            return Json(new { thanhCong = true, urlVnpay, maHoaDon });

        }


        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);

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
