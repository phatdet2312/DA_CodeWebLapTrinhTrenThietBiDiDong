using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.VnPay;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiThanhToanHopDongController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICT_ThanhToanRepository _ctThanhToanRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ICT_HDHDRepository _ctHdhdRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly IVnPayService _vnPayService;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _context;

        public ApiThanhToanHopDongController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            ICT_ThanhToanRepository ctThanhToanRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ICT_HDHDRepository ctHdhdRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            IPTTTRepository ptttRepository,
            IVnPayService vnPayService,
            IEmailService emailService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _ctThanhToanRepository = ctThanhToanRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _ctHdhdRepository = ctHdhdRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _ptttRepository = ptttRepository;
            _vnPayService = vnPayService;
            _emailService = emailService;
            _context = context;
        }

        // GET: api/ApiThanhToanHopDong/danh-sach-pttt
        [HttpGet("danh-sach-pttt")]
        public async Task<IActionResult> LayDanhSachPTTT()
        {
            var ds = await _ptttRepository.GetAllAsync();
            return Ok(new { thanhCong = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });
        }

        // GET: api/ApiThanhToanHopDong/ky-chua-thanh-toan?maLoaiTT=1
        [HttpGet("ky-chua-thanh-toan")]
        public async Task<IActionResult> LayKyChuaThanhToan(int maLoaiTT)
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var dsKyChuaThanhToan = await _ctThanhToanRepository.GetKyTTChuaThanhToanByLoaiTTAsync(kh.MaKH, maLoaiTT);
            if (!dsKyChuaThanhToan.Any())
                return Ok(new { thanhCong = true, data = new List<object>() });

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

            return Ok(new { thanhCong = true, data });
        }

        // POST: api/ApiThanhToanHopDong/xac-nhan
        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanThanhToan([FromBody] XacNhanThanhToanHopDongModel model)
        {
            // Logic giống hệt XacNhanThanhToanHopDong trên web
            if (model.MaKyTTList == null || model.MaKyTTList.Length == 0 ||
                model.MaCanHoList == null || model.MaCanHoList.Length != model.MaKyTTList.Length)
                return Ok(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var dsCTCanThanhToan = new List<(CT_ThanhToan ct, long conThieu)>();
            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");

            var maHDHDDaThanhToan = await _lsTTHDHDRepository.GetMaHDHDDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDHDRepository.GetMaHDDHDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDHDDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < model.MaKyTTList.Length; i++)
            {
                var ct = await _ctThanhToanRepository.GetByIdAsync(model.MaLoaiTT, model.MaCanHoList[i], model.MaKyTTList[i]);
                if (ct == null || !ct.Gia.HasValue || ct.Gia <= 0) continue;

                long tongDaThanhToan = await _ctHdhdRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(
                    model.MaLoaiTT, model.MaCanHoList[i], model.MaKyTTList[i], hoaDonBiKhoa);
                long conThieu = ct.Gia.Value - tongDaThanhToan;
                if (conThieu > 0)
                {
                    dsCTCanThanhToan.Add((ct, conThieu));
                }
            }

            if (!dsCTCanThanhToan.Any())
                return Ok(new { thanhCong = false, thongDiep = "Kỳ đã được thanh toán đủ hoặc có người đang thực hiện thanh toán!" });

            var hopDong = await _context.HopDong.FirstOrDefaultAsync(h => h.MaKH == kh.MaKH && h.TrạngThaiHD == true);
            var hoaDon = new HD_HopDong
            {
                MaHopDong = hopDong?.MaHopDong ?? 0,
                MaPT = model.MaPT,
                NgayThanhToan = DateTime.Now
            };
            await _hdHopDongRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            var chiTiets = dsCTCanThanhToan.Select(item => new CT_HDHD
            {
                MaLoaiTT = model.MaLoaiTT,
                MaCanHo = item.ct.MaCanHo,
                MaKyTT = item.ct.MaKyTT,
                MaHDHD = hoaDon.MaHDHD,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();
            await _ctHdhdRepository.AddRangeAsync(chiTiets);

            int maTT = await LayMaTrangThaiTheoTen(model.TenTT ?? "Đang thanh toán");
            var lichSu = new LS_TTHDHD
            {
                MaHDHD = hoaDon.MaHDHD,
                MaTT = maTT,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = "Tạo hoá đơn thanh toán hợp đồng"
            };
            await _lsTTHDHDRepository.AddAsync(lichSu);

            long tongTien = chiTiets.Sum(x => x.DonGia);
            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Thanh toán thành công {chiTiets.Count} kỳ!",
                tongTien,
                maHoaDon = hoaDon.MaHDHD
            });
        }

        // POST: api/ApiThanhToanHopDong/tao-vnpay
        [HttpPost("tao-vnpay")]
        public async Task<IActionResult> TaoVnpay([FromBody] XacNhanThanhToanHopDongModel model)
        {
            var ketQua = await XacNhanThanhToan(model);
            var jsonResult = ketQua as OkObjectResult;
            var data = jsonResult?.Value as dynamic;

            if (data == null || !data.thanhCong)
                return Ok(new { thanhCong = false, thongDiep = data?.thongDiep ?? "Lỗi hệ thống" });

            var tongTien = (long)data.tongTien;
            var maHoaDon = (int)data.maHoaDon;

            var thongTinThanhToan = new PaymentInformationModel
            {
                OrderId = maHoaDon,
                Amount = tongTien,
                OrderDescription = $"Thanh toán hợp đồng - Hóa đơn #{maHoaDon}",
                OrderType = "contract_payment",
                Name = "Thanh toán hợp đồng|contract_payment"
            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);

            return Ok(new { thanhCong = true, urlVnpay, maHoaDon });
        }

        // POST: api/ApiThanhToanHopDong/cap-nhat-heartbeat
        [HttpPost("cap-nhat-heartbeat")]
        public async Task<IActionResult> CapNhatHeartbeat([FromBody] HeartbeatModelHopDong model)
        {
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");
            var lichSuHienTai = await _lsTTHDHDRepository.GetLatestByMaHDHDAndMaTTAsync(model.MaHoaDon, trangThaiDangThanhToan);

            if (lichSuHienTai == null)
            {
                lichSuHienTai = new LS_TTHDHD
                {
                    MaHDHD = model.MaHoaDon,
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

            return Ok(new { thanhCong = true });
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var tt = await _context.TrangThai.FirstOrDefaultAsync(t => t.TenTT == tenTrangThai);
            return tt?.MaTT ?? 0;
        }
    }

    public class XacNhanThanhToanHopDongModel
    {
        public int MaLoaiTT { get; set; }
        public int[] MaKyTTList { get; set; } = Array.Empty<int>();
        public int[] MaCanHoList { get; set; } = Array.Empty<int>();
        public int MaPT { get; set; }
        public string? TenTT { get; set; }
    }

    public class HeartbeatModelHopDong
    {
        public int MaHoaDon { get; set; }
    }
}
