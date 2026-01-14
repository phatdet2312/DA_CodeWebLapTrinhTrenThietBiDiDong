using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SqlServer.Server;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Areas.Admin.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiDangNhapGoogleController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public ApiDangNhapGoogleController(
            UserManager<ThongTinNguoiDung> userManager,
            IConfiguration configuration,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _context = context;
        }

        // POST: api/ApiDangNhapGoogle/dang-nhap
        [HttpPost("dang-nhap")]
        public async Task<IActionResult> DangNhapGoogle([FromBody] GoogleLoginModel model)
        {
            try
            {
                // Bước 1: Verify ID token từ Google
                var payload = await GoogleJsonWebSignature.ValidateAsync(model.IdToken);

                if (payload == null)
                    return BadRequest(new { thanhCong = false, thongDiep = "Token Google không hợp lệ" });

                string email = payload.Email;
                string hoTen = payload.Name ?? "Khách Google";
                string emailName = email.Split('@')[0];

                // Bước 2: Tìm user theo email
                var user = await _userManager.FindByEmailAsync(email);

                // Bước 3: Nếu chưa có → tạo mới (giống web 100%)
                if (user == null)
                {
                    user = new ThongTinNguoiDung
                    {
                        UserName = emailName,
                        Email = email,
                        HoTen = hoTen,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                        return BadRequest(new { thanhCong = false, thongDiep = errors });
                    }

                    // Gán role Customer
                    await _userManager.AddToRoleAsync(user, "Customer");

                    // Thêm vào bảng KhachHang
                    var khachHang = new KhachHang
                    {
                        TenKH = hoTen,
                        UserId = user.Id
                    };
                    _context.KhachHang.Add(khachHang);
                    await _context.SaveChangesAsync();
                }

                // Bước 4: Tạo JWT (giống ApiDangNhapController)
                var roles = await _userManager.GetRolesAsync(user);
                var token = TaoJwtToken(user, roles);

                return Ok(new
                {
                    thanhCong = true,
                    thongDiep = "Đăng nhập Google thành công",
                    token,
                    nguoiDung = new
                    {
                        email = user.Email,
                        hoTen = user.HoTen,
                        userId = user.Id,
                        roles
                    }
                });
            }
            catch (InvalidJwtException)
            {
                return BadRequest(new { thanhCong = false, thongDiep = "Token Google không hợp lệ hoặc đã hết hạn" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { thanhCong = false, thongDiep = "Lỗi hệ thống: " + ex.Message });
            }
        }

        private string TaoJwtToken(ThongTinNguoiDung user, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.HoTen ?? user.Email)
            };

            // Thêm roles vào claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class GoogleLoginModel
    {
        public string IdToken { get; set; } = string.Empty;
    }
}
