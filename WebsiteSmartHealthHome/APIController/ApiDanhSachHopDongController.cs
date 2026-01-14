using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using System.IdentityModel.Tokens.Jwt;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiDanhSachHopDongController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ICT_ThanhToanRepository _cT_ThanhToanRepository;
        private readonly ApplicationDbContext _context;

        public ApiDanhSachHopDongController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            ICT_ThanhToanRepository cT_ThanhToanRepository,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _cT_ThanhToanRepository = cT_ThanhToanRepository;
            _context = context;
        }

        // GET: api/ApiHopDong/hop-dong
        [HttpGet("hop-dong")]
        public async Task<IActionResult> GetHopDongJson()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var hopDong = await _hopDongRepository.GetHopDongHienTaiCuaKhachHangAsync(kh.MaKH);
            if (hopDong == null) return Ok(new { thanhCong = true, data = new List<object>() });

            var maCanHo = hopDong.MaCanHo;

            var kyHienTai = await _context.KyTT.OrderByDescending(k => k.MaKyTT).FirstOrDefaultAsync();
            var maKyTT = kyHienTai?.MaKyTT ?? 1;

            var loaiTTHDs = await _context.LoaiTTHD.Where(l => l.TTHienThi).ToListAsync();

            var chuaThanhToanDict = await _cT_ThanhToanRepository.GetSoHoaDonChuaThanhToanAsync(kh.MaKH);

            var result = loaiTTHDs.Select(l => new
            {
                maLoaiTT = l.MaLoaiTT,
                tenLoaiTT = l.TenLoaiTT,
                tTHienThi = l.TTHienThi,
                urlIcon = l.UrlIcon ?? "",
                soHoaDonChuaThanhToan = chuaThanhToanDict.ContainsKey(l.MaLoaiTT) ? chuaThanhToanDict[l.MaLoaiTT] : 0,
                maCanHo,
                maKyTT
            }).ToList();

            return Ok(new { thanhCong = true, data = result });
        }
    }
}
