//Controller/KhamPhaController.cs

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyLienHe;
using WebsiteSmartHealthHome.Repositories.QLBanner;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;

namespace WebsiteSmartHealthHome.Controllers
{
    public class KhamPhaController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly INguoiDungRepository _nguoiDungRepository;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IBannerQuangCaoRepository _bannerQuangCaoRepository;
        private readonly IDichVuRepository _dichVuRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly ICT_DichVuRepository _cTDichVuRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IHD_DichVuRepository _hdDichVuRepository;

        private readonly IEmailService _emailService;


        public KhamPhaController(

            INguoiDungRepository nguoiDungRepository,
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context,
            IBannerQuangCaoRepository bannerQuangCaoRepository,
            IDichVuRepository dichVuRepository,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            IHD_DichVuRepository hdDichVuRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            ITrangThaiRepository trangThaiRepository,
            ICT_DichVuRepository cTDichVuRepository,
            IEmailService emailService)
        {
            _nguoiDungRepository = nguoiDungRepository;
            _dichVuRepository = dichVuRepository;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _cTDichVuRepository = cTDichVuRepository;
            _trangThaiRepository = trangThaiRepository;
            _userManager = userManager;
            _context = context;
            _bannerQuangCaoRepository = bannerQuangCaoRepository;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Khám Phá Tiện Ích Cư Dân";
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            return View();
        }


        private async Task DatHoTenVaoViewBag()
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
        // Hàm bất đồng bộ, không trả về giá trị (Task), chỉ lấy số lượng giỏ hàng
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



        private async Task KiemTraQuyenTruyCapChucNangChoCuDan()
        {
            if (!User.Identity.IsAuthenticated)
            {
                ViewBag.DaCoHopDong = false;
                return;
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                ViewBag.DaCoHopDong = false;  
                return;
            }

            try
            {
                var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
                if (khachHang == null)
                {
                    ViewBag.DaCoHopDong = false;
                    return;
                }


                var tatCaHopDong = await _hopDongRepository.GetAllAsync();
                var coHopDong = tatCaHopDong.Any(hd => hd.MaKH == khachHang.MaKH && hd.TrạngThaiHD == true);

                ViewBag.DaCoHopDong = coHopDong;
            }
            catch
            {
                ViewBag.DaCoHopDong = false;
            }
        }

    }
}
