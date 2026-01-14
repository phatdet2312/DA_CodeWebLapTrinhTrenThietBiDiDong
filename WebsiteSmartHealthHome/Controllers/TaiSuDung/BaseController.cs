// Controllers/BaseController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung; // Using cho repository

namespace WebsiteSmartHealthHome.Controllers.TaiSuDung // Namespace phù hợp project
{
    public class BaseController : Controller // Kế thừa Controller
    {
        // **Inject dependencies chung (tái sử dụng)**
        protected readonly UserManager<ThongTinNguoiDung> _userManager;
        protected readonly ApplicationDbContext _context;
        protected readonly INguoiDungRepository _nguoiDungRepository;

        // Constructor base: Nhận dependencies
        public BaseController(
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context,
            INguoiDungRepository nguoiDungRepository)
        {
            _userManager = userManager;
            _context = context;
            _nguoiDungRepository = nguoiDungRepository;
        }

        // **Copy method từ HomeController, giữ nguyên comment**
        protected async Task DatHoTenVaoViewBag() // Protected để con class dùng
        {
            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var hoTen = await _nguoiDungRepository.GetHoTenByEmailAsync(email);
                ViewBag.HoTen = string.IsNullOrEmpty(hoTen) ? User.Identity.Name : hoTen;
                // Lấy AvatarUrl từ KhachHang
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var khachHang = await _context.KhachHang
                        .FirstOrDefaultAsync(kh => kh.UserId == user.Id);
                    if (khachHang != null)
                    {
                        ViewBag.AvatarUrl = khachHang.AvatarUrl;
                    }
                }
            }
            await LaySoLuongGioHang(); // Gọi để lấy số lượng
        }

        // **Copy method rỗng cho giỏ, giữ comment**
        private async Task LaySoLuongGioHang()
        {
            int soLuong = 0; //  số lượng mặc định là 0
            if (User.Identity.IsAuthenticated) // Kiểm tra đăng nhập chưa, nếu chưa SL=0
            {
                var user = await _userManager.GetUserAsync(User); // Lấy thông tin người dùng đang đăng nhập từ Identity, await đợi kết quả từ database
                if (user != null) // Kiểm tra xem lấy thông tin người dùng, nếu không soLuong = 0
                {
                    var khachHang = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.UserId == user.Id); // Tìm khách hàng trong bảng KhachHangs dựa trên Id của user, await đợi kết quả
                    if (khachHang != null) // Kiểm tra thấy khách hàng không, nếu không thì dừng, soLuong = 0
                    {
                        //var gioHang = await _context.GioHang.FirstOrDefaultAsync(g => g.MaKH == khachHang.MaKH); // Tìm giỏ hàng trong bảng GioHangs dựa trên MaKH của khách hàng, await đợi kết quả
                        //if (gioHang != null) // Kiểm tra có giỏ hàng không, nếu không thì dừng,soLuong = 0
                        //{
                        //soLuong = await _context.CTGioHang // Tính tổng số lượng từ bảng CTGioHangs
                        // .Where(ct => ct.MaGH == gioHang.MaGH) // Lọc các dòng có MaGH khớp với giỏ hàng của khách
                        // .SumAsync(ct => ct.SoLuongThem); // Cộng tất cả SoLuongThem trong các dòng lọc được, await đợi kết quả
                        // }
                    }
                }
            }
            ViewBag.SoLuongGioHang = soLuong; // Gán giá trị soLuong vào ViewBag 
        }
    }
}