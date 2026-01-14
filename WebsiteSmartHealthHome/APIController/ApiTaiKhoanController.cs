using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.NguoiDung;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] // BẮT BUỘC CÓ DÒNG NÀY
    public class ApiTaiKhoanController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;

        public ApiTaiKhoanController(UserManager<ThongTinNguoiDung> userManager)
        {
            _userManager = userManager;
        }

        // GET: api/ApiTaiKhoan/thong-tin
        [HttpGet("thong-tin")]
        public async Task<IActionResult> LayThongTin()
        {
            // DEBUG: In toàn bộ Claims nhận được từ token
            var claims = User.Claims.Select(c => $"{c.Type}: {c.Value}");
            Console.WriteLine("=== JWT CLAIMS NHẬN ĐƯỢC ===");
            foreach (var claim in claims)
            {
                Console.WriteLine(claim);
            }
            Console.WriteLine("==============================");

            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine($"UserId từ token: {userId}");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { thanhCong = false, thongDiep = "Token không hợp lệ hoặc không có NameIdentifier" });

            var user = await _userManager.FindByIdAsync(userId);

            Console.WriteLine($"Kết quả FindByIdAsync: {(user == null ? "NULL - KHÔNG TÌM THẤY" : "TÌM THẤY")}");
            if (user != null)
            {
                Console.WriteLine($"User.Email: {user.Email}");
                Console.WriteLine($"User.HoTen: {user.HoTen}");
            }

            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng trong CSDL" });

            return Ok(new
            {
                thanhCong = true,
                nguoiDung = new
                {
                    hoTen = user.HoTen ?? "Chưa đặt tên",
                    email = user.Email,
                    userId = user.Id
                }
            });
        }

        // POST: api/ApiTaiKhoan/dang-xuat (chỉ trả về thông báo, thực tế xóa token ở client)
        [HttpPost("dang-xuat")]
        public IActionResult DangXuat()
        {
            return Ok(new { thanhCong = true, thongDiep = "Đăng xuất thành công" });
        }
    }
}
