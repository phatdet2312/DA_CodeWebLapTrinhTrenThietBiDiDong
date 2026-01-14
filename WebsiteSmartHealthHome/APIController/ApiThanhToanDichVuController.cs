using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.VnPay;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiThanhToanDichVuController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICT_DichVuRepository _ctDichVuRepository;
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly ICT_HDDVRepository _ctHddvRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly IVnPayService _vnPayService;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ApiThanhToanDichVuController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            ICT_DichVuRepository ctDichVuRepository,
            IHD_DichVuRepository hdDichVuRepository,
            ICT_HDDVRepository ctHddvRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            IPTTTRepository ptttRepository,
            IVnPayService vnPayService,
            IEmailService emailService,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _ctDichVuRepository = ctDichVuRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _ctHddvRepository = ctHddvRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _ptttRepository = ptttRepository;
            _vnPayService = vnPayService;
            _emailService = emailService;
            _context = context;
            _configuration = configuration;
        }

        // GET: api/ApiThanhToanDichVu/danh-sach-pttt
        [HttpGet("danh-sach-pttt")]
        public async Task<IActionResult> LayDanhSachPTTT()
        {
            var ds = await _ptttRepository.GetAllAsync();
            return Ok(new { thanhCong = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });
        }

        // GET: api/ApiThanhToanDichVu/ky-chua-thanh-toan?maDV=1
        [HttpGet("ky-chua-thanh-toan")]
        public async Task<IActionResult> LayKyChuaThanhToan(int maDV)
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var dsKyChuaThanhToan = await _ctDichVuRepository.GetKyChuaThanhToanByDichVuAsync(kh.MaKH, maDV);
            if (!dsKyChuaThanhToan.Any())
                return Ok(new { thanhCong = true, data = new List<object>() });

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

            return Ok(new { thanhCong = true, data });
        }

        // POST: api/ApiThanhToanDichVu/xac-nhan
        [HttpPost("xac-nhan")]
        public async Task<IActionResult> XacNhanThanhToan([FromBody] XacNhanThanhToanModel model)
        {
            // Giữ 100% logic từ XacNhanThanhToanDichVu trên web
            if (model.MaKyList == null || model.MaKyList.Length == 0 ||
                model.MaCanHoList == null || model.MaCanHoList.Length != model.MaKyList.Length)
                return Ok(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var dsCTCanThanhToan = new List<(CT_DichVu ct, long conThieu)>();
            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");

            var maHDDVDaThanhToan = await _lsTTHDDVRepository.GetMaHDDVDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDDVRepository.GetMaHDDVDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDDVDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < model.MaKyList.Length; i++)
            {
                var ct = await _ctDichVuRepository.GetByIdAsync(model.MaDV, model.MaCanHoList[i], model.MaKyList[i]);
                if (ct == null || !ct.Gia.HasValue || ct.Gia <= 0) continue;

                long tongDaThanhToan = await _ctHddvRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(
                    model.MaDV, model.MaCanHoList[i], model.MaKyList[i], hoaDonBiKhoa);
                long conThieu = ct.Gia.Value - tongDaThanhToan;
                if (conThieu > 0)
                {
                    dsCTCanThanhToan.Add((ct, conThieu));
                }
            }

            if (!dsCTCanThanhToan.Any())
                return Ok(new { thanhCong = false, thongDiep = "Kỳ đã được thanh toán đủ hoặc có người đang thực hiện thanh toán!" });

            var hoaDon = new HD_DichVu
            {
                MaKH = kh.MaKH,
                MaPT = model.MaPT,
                NgayThanhToan = DateTime.Now
            };
            await _hdDichVuRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            var chiTiets = dsCTCanThanhToan.Select(item => new CT_HDDV
            {
                MaDV = model.MaDV,
                MaCanHo = item.ct.MaCanHo,
                MaKy = item.ct.MaKy,
                MaHDDV = hoaDon.MaHDDV,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();
            await _ctHddvRepository.AddRangeAsync(chiTiets);

            int maTT = await LayMaTrangThaiTheoTen(model.TenTT ?? "Đang thanh toán");
            var lichSu = new LS_TTHDDV
            {
                MaHDDV = hoaDon.MaHDDV,
                MaTT = maTT,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = "Tạo hoá đơn thanh toán dịch vụ"
            };
            await _lsTTHDDVRepository.AddAsync(lichSu);

            await _emailService.GuiEmailThanhToanDichVuThanhCongAsync(lichSu.MaHDDV, kh.User.Email);

            long tongTien = chiTiets.Sum(x => x.DonGia);
            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Thanh toán thành công {chiTiets.Count} kỳ!",
                tongTien,
                maHoaDon = hoaDon.MaHDDV
            });
        }

        // POST: api/ApiThanhToanDichVu/tao-vnpay
        [HttpPost("tao-vnpay")]
        public async Task<IActionResult> TaoVnpay([FromBody] XacNhanThanhToanModel model)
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
                OrderDescription = $"Thanh toán dịch vụ cư dân - Hóa đơn #{maHoaDon}",
                OrderType = "service_payment",
                Name = "Thanh toán phí dịch vụ|service_payment"
            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);

            return Ok(new { thanhCong = true, urlVnpay, maHoaDon });
        }

        // POST: api/ApiThanhToanDichVu/cap-nhat-heartbeat
        [HttpPost("cap-nhat-heartbeat")]
        public async Task<IActionResult> CapNhatHeartbeat([FromBody] HeartbeatModelDichVu model)
        {
            // Giữ 100% logic từ web
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");
            var lichSuHienTai = await _lsTTHDDVRepository.GetLatestByMaHDDVAndMaTTAsync(model.MaHoaDon, trangThaiDangThanhToan);

            if (lichSuHienTai == null)
            {
                lichSuHienTai = new LS_TTHDDV
                {
                    MaHDDV = model.MaHoaDon,
                    MaTT = trangThaiDangThanhToan,
                    ThoiGianThayDoi = DateTime.Now,
                    GhiChu = "Bắt đầu thanh toán VNPAY"
                };
                await _lsTTHDDVRepository.AddAsync(lichSuHienTai);
            }
            else
            {
                lichSuHienTai.ThoiGianThayDoi = DateTime.Now;
                lichSuHienTai.GhiChu = "Heartbeat – người dùng vẫn đang thanh toán VNPAY";
                await _lsTTHDDVRepository.UpdateAsync(lichSuHienTai);
            }

            return Ok(new { thanhCong = true });
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var tt = await _context.TrangThai.FirstOrDefaultAsync(t => t.TenTT == tenTrangThai);
            return tt?.MaTT ?? 0;
        }
    }

    public class XacNhanThanhToanModel
    {
        public int MaDV { get; set; }
        public int[] MaKyList { get; set; } = Array.Empty<int>();
        public int[] MaCanHoList { get; set; } = Array.Empty<int>();
        public int MaPT { get; set; }
        public string? TenTT { get; set; }
    }

    public class HeartbeatModelDichVu
    {
        public int MaHoaDon { get; set; }
    }
}
