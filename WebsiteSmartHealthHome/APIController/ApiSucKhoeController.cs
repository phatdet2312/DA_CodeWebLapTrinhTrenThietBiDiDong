using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Migrations;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLSucKhoe;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiSucKhoeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IChiSoSucKhoeRepository _chiSoSucKhoeRepository;
        private readonly IEmailService _emailService;
        public ApiSucKhoeController(
            ApplicationDbContext context,
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IChiSoSucKhoeRepository chiSoSucKhoeRepository,
            IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _chiSoSucKhoeRepository = chiSoSucKhoeRepository;
            _emailService = emailService;
        }

        // POST: api/ApiSucKhoe/luu-ket-qua
        [HttpPost("luu-ket-qua")]
        public async Task<IActionResult> LuuKetQua([FromBody] KetQuaDoModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ" });

            // Lấy userId từ JWT
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được người dùng" });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy tài khoản" });

            // Tìm MaKH từ UserId
            var khachHang = await _khachHangRepository.GetByUserIdAsync(userId);
            if (khachHang == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy thông tin khách hàng" });

            var chiSo = new ChiSoSucKhoe
            {
                MaKH = khachHang.MaKH,
                NhipTim_Bpm = model.Bpm,
                OxyMau_Sp02 = model.SpO2,
                NhipTho_Breath = model.Breath,
                HuyetAp_Pressure = model.Pressure,
                DoCanThang_Stress = model.Stress,
                HVR = model.Hrv,
                ThoiGianDo = DateTime.Now // Lấy thời gian server (chính xác hơn)
            };

            _context.ChiSoSucKhoe.Add(chiSo);
            await _context.SaveChangesAsync();

            await GuiEmailSucKhoe(chiSo.MaSucKhoe);
            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Lưu kết quả đo thành công",
                maSucKhoe = chiSo.MaSucKhoe
            });
        }
    

            [HttpPost]
        public async Task<IActionResult> GuiEmailSucKhoe(int maSucKhoe) // ← Đổi thành maSucKhoe
        {
            var chiSo = await _chiSoSucKhoeRepository.LayTheoIdAsync(maSucKhoe);
            if (chiSo == null)
                return Ok(new { success = false, message = "Không tìm thấy dữ liệu đo!" });

            var kh = chiSo.KhachHang;
            if (kh == null || string.IsNullOrEmpty(kh.EmailKH))
                return Ok(new { thanhCong = true, message = "Khách hàng không có email!" });

            var loi = new List<string>();

            if (chiSo.NhipTim_Bpm.HasValue)
            {
                if (chiSo.NhipTim_Bpm < 60) loi.Add($"Nhịp tim thấp: {chiSo.NhipTim_Bpm} BPM");
                if (chiSo.NhipTim_Bpm > 100) loi.Add($"Nhịp tim cao: {chiSo.NhipTim_Bpm} BPM");
            }
            if (chiSo.OxyMau_Sp02.HasValue && chiSo.OxyMau_Sp02 < 95)
                loi.Add($"Oxy máu thấp: {chiSo.OxyMau_Sp02}%");
            if (chiSo.NhipTho_Breath.HasValue)
            {
                if (chiSo.NhipTho_Breath < 12) loi.Add($"Nhịp thở chậm: {chiSo.NhipTho_Breath} lần/phút");
                if (chiSo.NhipTho_Breath > 20) loi.Add($"Nhịp thở nhanh: {chiSo.NhipTho_Breath} lần/phút");
            }
            if (!string.IsNullOrEmpty(chiSo.HuyetAp_Pressure) && chiSo.HuyetAp_Pressure != "-")
            {
                var parts = chiSo.HuyetAp_Pressure.Split('/');
                if (parts.Length == 2 && double.TryParse(parts[0], out double tt) && double.TryParse(parts[1], out double td))
                {
                    if (tt < 90 || tt > 140) loi.Add($"Huyết áp tâm thu bất thường: {tt} mmHg");
                    if (td < 60 || td > 90) loi.Add($"Huyết áp tâm trương bất thường: {td} mmHg");
                }
            }
            if (!string.IsNullOrEmpty(chiSo.DoCanThang_Stress) &&
                (chiSo.DoCanThang_Stress.Contains("CĂNG THẲNG") || chiSo.DoCanThang_Stress.Contains("CỰC KỲ")))
                loi.Add($"Căng thẳng nghiêm trọng: {chiSo.DoCanThang_Stress}");

            if (chiSo.HVR.HasValue && chiSo.HVR < 30)
                loi.Add($"HVR thấp: {chiSo.HVR} ms (nguy cơ cao)");

            if (loi.Count > 0)
            {
                string loiKhuyen = loi.Count >= 3
                ? "Tình trạng RẤT NGHIÊM TRỌNG! Vui lòng đến bệnh viện NGAY LẬP TỨC!"
                : "Hãy nghỉ ngơi, uống nước, hít thở sâu. Liên hệ bác sĩ nếu không cải thiện.";

                await _emailService.GuiEmailCanhBaoSucKhoeAsync(
                    maSucKhoe,
                    kh.EmailKH,
                    kh.TenKH ?? "Quý cư dân",
                    loi,
                    chiSo.ThoiGianDo,
                    loiKhuyen
                );
            }

            return Ok(new { thanhCong = true, message = "Đã gửi cảnh báo thành công!" });
        }





        // GET: api/ApiSucKhoe/thong-bao
        [HttpGet("thong-bao")]
        public async Task<IActionResult> LayThongBaoSucKhoe()
        {
            // Lấy userId từ JWT
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được người dùng" });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy tài khoản" });

            // Tìm MaKH từ UserId
            var khachHang = await _khachHangRepository.GetByUserIdAsync(userId);
            if (khachHang == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy thông tin khách hàng" });

            // Lấy danh sách thông báo theo MaKH
            var thongBaoList = await _chiSoSucKhoeRepository.LayTatCaThongBaoSucKhoeTuMaKHAsync(khachHang.MaKH);

            // Xử lý loại thông báo từ NoiDung
            var result = thongBaoList.Select(tb => new
            {
                maTB = tb.MaTB,
                thoiGianGui = tb.ThoiGianGui.ToString("dd/MM/yyyy HH:mm"),
                loai = tb.NoiDung.Contains("CẢNH BÁO") ? "Cảnh báo sức khỏe" : (tb.NoiDung.Contains("Nhắc Nhở") ? "Nhắc nhở đo sức khỏe" : "Thông báo khác"),
                noiDung = tb.NoiDung,  // HTML đầy đủ
                daDoc = tb.TrangThaiXemTB
            }).OrderByDescending(tb => tb.thoiGianGui).ToList();

            return Ok(new
            {
                thanhCong = true,
                thongBao = result,
                soLuongChuaDoc = result.Count(x => !x.daDoc)
            });
        }

        // POST: api/ApiSucKhoe/danh-dau-da-doc/{maTB}
        [HttpPost("danh-dau-da-doc/{maTB}")]
        public async Task<IActionResult> DanhDauDaDoc(int maTB)
        {
            var thongBao = await _context.TBGmailSucKhoe.FindAsync(maTB);
            if (thongBao == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy thông báo" });

            // Kiểm tra quyền sở hữu (tùy chọn, nhưng nên có)
            var chiSo = await _chiSoSucKhoeRepository.LayChiSoTuMaTBAsync(maTB);
            if (chiSo == null) return NotFound();

            var khachHang = await _khachHangRepository.GetByIdAsync(chiSo.MaKH);
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserKH = await _khachHangRepository.GetByUserIdAsync(userId);
            if (currentUserKH?.MaKH != khachHang?.MaKH)
                return Forbid(); // Không cho phép đọc thông báo của người khác

            thongBao.TrangThaiXemTB = true;
            await _context.SaveChangesAsync();

            return Ok(new { thanhCong = true, thongDiep = "Đã đánh dấu đã đọc" });
        }



        // GET: api/ApiSucKhoe/lich-su-do
        [HttpGet("lich-su-do")]
        public async Task<IActionResult> LayLichSuDo()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được người dùng" });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(userId);
            if (khachHang == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy khách hàng" });

            var lichSu = await _chiSoSucKhoeRepository.LayTheoMaKHAsync(khachHang.MaKH);

            var result = lichSu.Select(c => new
            {
                thoiGian = c.ThoiGianDo.ToString("dd/MM/yyyy HH:mm"),
                nhipTim = $"{c.NhipTim_Bpm ?? 0} BPM",
                oxy = $"{c.OxyMau_Sp02 ?? 0}%",
                tho = $"{c.NhipTho_Breath ?? 0} lần/phút",
                ap = c.HuyetAp_Pressure ?? "-",
                stress = c.DoCanThang_Stress ?? "BÌNH THƯỜNG"
            })
            .OrderByDescending(x => x.thoiGian)
            .ToList();

            return Ok(new { thanhCong = true, lichSu = result });
        }
    }



    public class KetQuaDoModel
    {
        public double? Bpm { get; set; }
        public double? SpO2 { get; set; }
        public int? Breath { get; set; }
        public string? Pressure { get; set; }
        public string? Stress { get; set; }
        public double? Hrv { get; set; }
    }
}
