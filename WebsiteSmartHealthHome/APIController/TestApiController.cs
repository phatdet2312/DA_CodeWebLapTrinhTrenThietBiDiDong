using Microsoft.AspNetCore.Mvc;

namespace WebsiteSmartHealthHome.APIController
{
    [ApiController]                  // ← BẮT BUỘC cho API-style
    [Route("api/[controller]")]      // → /api/Test hoặc /api/CanHo
    public class TestApiController : ControllerBase
    {
        // GET: api/Test
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new
            {
                message = "API test thành công từ HomeConnect",
                time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }

        // GET: api/Test/ping
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("pong");
        }

        // POST: api/Test
        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            return Ok(new { received = value, status = "Đã nhận" });
        }
    }
}
