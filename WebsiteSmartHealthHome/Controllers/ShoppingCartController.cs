using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WebsiteSmartHealthHome.Models.NguoiDung;
using Microsoft.EntityFrameworkCore;
using Microsoft.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;
using WebsiteSmartHealthHome.Models.VaiTro;

namespace WebsiteSmartHealthHome.Controllers
{
    public class ShoppingCartController : Controller
    {
        // Các repository và dịch vụ để làm việc với giỏ hàng, sản phẩm, người dùng, và thanh toán
       
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ShoppingCartController> _logger; 

        // Constructor: Nhận các dịch vụ/repository qua dependency injection để sử dụng
        public ShoppingCartController(
            ApplicationDbContext context,
           
            UserManager<ThongTinNguoiDung> userManager,
            ILogger<ShoppingCartController> logger)
        {
           
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        /*-------------------------------------------------------------------------------------------------*/
        // Thêm sản phẩm vào giỏ hàng (GET)
        [Authorize(Roles = SD.Role_Customer)]
        [HttpGet]
        public IActionResult AddToCart(string returnUrl = null)
        {
            // Chưa đăng nhập: Chuyển hướng đến trang đăng nhập với returnUrl
            string trangTiepTuc = returnUrl ?? "/Home/Index";
            string trangDangNhap = "/Identity/Account/Login?returnUrl=";
            string duongDanDayDu = trangDangNhap + Uri.EscapeDataString(trangTiepTuc);
            return Redirect(duongDanDayDu);
        }


        

        /*-------------------------------------------------------------------------------------------------*/
        // Hiển thị giỏ hàng (GET)
        [Authorize(Roles = SD.Role_Customer)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Kiểm tra xem đã đăng nhập chưa
            if (!User.Identity.IsAuthenticated)
            {
                // Đường dẫn đến trang thanh toán (nơi quay lại sau)
                string trangTiepTuc = "/ShoppingCart/Index?returnUrl=";

                // Đường dẫn đến trang đăng nhập
                string trangDangNhap = "/Identity/Account/Login?returnUrl=";

                // Nói rõ rằng sau khi đăng nhập thì quay lại trang thanh toán
                string duongDanDayDu = trangDangNhap + trangTiepTuc;

                // Chuyển người dùng đến trang đăng nhập
                return Redirect(duongDanDayDu);
            }

            // Lấy thông tin người dùng và khách hàng
            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.UserId == user.Id);
           

            

            // Nếu giỏ trống, trả về view với giỏ rỗng
           

            // Trả về view với dữ liệu giỏ hàng
            return View();
        }


        /*-------------------------------------------------------------------------------------------------*/
        

        private async Task RemoveCartItemAsync(int maGH, int productId)
        {
            //await _ctGioHangRepository.DeleteCartItemAsync(maGH, productId);
        }

        // Xóa nhiều sản phẩm được chọn (Post)
        [Authorize(Roles = SD.Role_Customer)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveSelectedFromCart()
        {
            // Kiểm tra trạng thái đăng nhập
            if (!User.Identity.IsAuthenticated)
            {
                string trangTiepTuc = "/ShoppingCart/Index?returnUrl=";
                string trangDangNhap = "/Identity/Account/Login?returnUrl=";
                string duongDanDayDu = trangDangNhap + trangTiepTuc;
                return Redirect(duongDanDayDu);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng.";
                return RedirectToAction("Index");
            }

            var khachHang = await _context.KhachHang
                .FirstOrDefaultAsync(kh => kh.UserId == user.Id);
            if (khachHang == null)
            {
                TempData["Error"] = "Không tìm thấy khách hàng.";
                return RedirectToAction("Index");
            }

            //var luuGioHang = await _luuGioHangRepository.GetOrCreateGioHangAsync(khachHang.MaKH);
            //var cartItems = await _ctGioHangRepository.GetCartItemsAsync(luuGioHang.MaGH);
            //var selectedItems = cartItems.Where(ct => ct.TrangThaiChon).ToList();

           
            
            TempData["Message"] = "Đã xóa các sản phẩm được chọn.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = SD.Role_Customer)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveSingleFromCart(string productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                string trangTiepTuc = "/ShoppingCart/Index?returnUrl=";
                string trangDangNhap = "/Identity/Account/Login?returnUrl=";
                string duongDanDayDu = trangDangNhap + trangTiepTuc;
                return Redirect(duongDanDayDu);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng.";
                return RedirectToAction("Index");
            }

            var khachHang = await _context.KhachHang
                .FirstOrDefaultAsync(kh => kh.UserId == user.Id);
            if (khachHang == null)
            {
                TempData["Error"] = "Không tìm thấy khách hàng.";
                return RedirectToAction("Index");
            }

          
            

            

           
            TempData["Message"] = "Đã xóa sản phẩm được chọn.";
            return RedirectToAction("Index");
        }

        /*-------------------------------------------------------------------------------------------------*/
        

        /*-------------------------------------------------------------------------------------------------*/
        
    }
}