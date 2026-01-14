using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiDichVuController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IDichVuRepository _dichVuRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ICT_DichVuRepository _cTDichVuRepository;
        private readonly ApplicationDbContext _context;

        public ApiDichVuController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IDichVuRepository dichVuRepository,
            IHopDongRepository hopDongRepository,
            ICT_DichVuRepository cTDichVuRepository,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _dichVuRepository = dichVuRepository;
            _hopDongRepository = hopDongRepository;
            _cTDichVuRepository = cTDichVuRepository;
            _context = context;
        }

        // GET: api/ApiDichVu/dich-vu
        [HttpGet("dich-vu")]
        public async Task<IActionResult> GetDichVuJson()
        {
            // Lấy user từ JWT
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { thanhCong = false });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound(new { thanhCong = false });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(userId);
            if (khachHang == null) return NotFound(new { thanhCong = false });

            // Kiểm tra có hợp đồng hiện tại không
            var hopDongHienTai = await _hopDongRepository.GetHopDongHienTaiCuaKhachHangAsync(khachHang.MaKH);
            if (hopDongHienTai == null)
                return Ok(new { thanhCong = true, data = new List<object>() }); // Không có hợp đồng → trả rỗng

            var maCanHo = hopDongHienTai.MaCanHo;

            // Lấy kỳ hiện tại (mới nhất)
            var kyHienTai = await _context.Ky.OrderByDescending(k => k.MaKy).FirstOrDefaultAsync();
            var maKy = kyHienTai?.MaKy ?? 1;

            // Lấy tất cả dịch vụ hiển thị
            var dichVus = await _dichVuRepository.GetAllAsync();

            // Tính số hóa đơn chưa thanh toán
            var chuaThanhToanDict = await _cTDichVuRepository.GetSoHoaDonChuaThanhToanAsync(khachHang.MaKH);

            var result = dichVus
                .Where(d => d.TTHienThi)
                .Select(d => new
                {
                    d.MaDV,
                    d.TenDV,
                    tTHienThi = d.TTHienThi,
                    d.UrlIcon,
                    soHoaDonChuaThanhToan = chuaThanhToanDict.ContainsKey(d.MaDV) ? chuaThanhToanDict[d.MaDV] : 0,
                    maCanHo,
                    maKy
                })
                .ToList();

            return Ok(new { thanhCong = true, data = result });
        }
    }
}
