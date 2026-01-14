using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebsiteSmartHealthHome.Models.NguoiDung;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiDangNhapController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly SignInManager<ThongTinNguoiDung> _signInManager;
        private readonly IConfiguration _configuration;

        public ApiDangNhapController(
            UserManager<ThongTinNguoiDung> userManager,
            SignInManager<ThongTinNguoiDung> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        // POST: api/ApiDangNhap/dang-nhap
        [HttpPost("dang-nhap")]
        public async Task<IActionResult> DangNhap([FromBody] DangNhapModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ" });

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { thanhCong = false, thongDiep = "Email hoặc mật khẩu không đúng" });

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.MatKhau, lockoutOnFailure: false);
            if (!result.Succeeded)
                return Unauthorized(new { thanhCong = false, thongDiep = "Email hoặc mật khẩu không đúng" });

            // Tạo JWT Token
            
            var roles = await _userManager.GetRolesAsync(user);
            var token = TaoJwtToken(user, roles);
            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Đăng nhập thành công",
                token,
                nguoiDung = new
                {
                    email = user.Email,
                    hoTen = user.HoTen,
                    userId = user.Id,
                    roles = roles.ToList()
                }
            });
        }

        // POST: api/ApiDangNhap/dang-ky
        [HttpPost("dang-ky")]
        public async Task<IActionResult> DangKy([FromBody] DangKyModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ" });

            var user = new ThongTinNguoiDung
            {
                UserName = model.Email.Split('@')[0],
                Email = model.Email,
                HoTen = model.HoTen,
                EmailConfirmed = true // Tạm thời confirm luôn để app dùng được ngay
            };

            var result = await _userManager.CreateAsync(user, model.MatKhau);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return BadRequest(new { thanhCong = false, thongDiep = errors });
            }

            return Ok(new { thanhCong = true, thongDiep = "Đăng ký thành công" });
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

    public class DangNhapModel
    {
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }

    public class DangKyModel
    {
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
    }
}
