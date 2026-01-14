using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Controllers;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiCanHoController : ControllerBase
    {
        private readonly HomeController _homeController;
        private readonly ChiTietCanHoController _chiTietCanHoController;

        public ApiCanHoController(HomeController homeController,
            ChiTietCanHoController chiTietCanHoController)
        {
            _homeController = homeController;
            _chiTietCanHoController = chiTietCanHoController;
        }

        // GET: api/ApiCanHo/can-ho-noi-bat
        [HttpGet("can-ho-noi-bat")]
        public async Task<IActionResult> LayCanHoNoiBat()
        {
            // Gọi trực tiếp action từ HomeController và lấy kết quả Json
            var result = await _homeController.LayCanHoNoiBatJson();
            return Ok(result); // Trả về đúng format { success: true, data: [...] }
        }

        [HttpGet("chi-tiet-can-ho")]
        public async Task<IActionResult> LayChiTietCanHo(int maCanHo)
        {
            var result = await _chiTietCanHoController.LayChiTietCanHoJson(maCanHo);
            return Ok(result); // Trả đúng format JSON như web
        }

        [HttpGet("phong-cua-can-ho")]
        public async Task<IActionResult> LayPhongCuaCanHo(int maCanHo)
        {
            var result = await _chiTietCanHoController.LayPhongCuaCanHo(maCanHo);
            return Ok(result);
        }
    }
}
