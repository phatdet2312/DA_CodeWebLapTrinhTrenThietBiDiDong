
//Areas/Admin/Controller/ThongKeController.cs

using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Repositories.QuanLyThongKe;
namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ThongKeController : Controller
    {

        private readonly ApplicationDbContext _context; // Thêm để truy cập trực tiếp vào DbContext
        private readonly IWebHostEnvironment _environment;
        private readonly IThongKeRepository _thongkeRepository;

        public ThongKeController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            IThongKeRepository thongKeRepository
            )
        {
            _context = context;
            _environment = environment;
            _thongkeRepository = thongKeRepository;

        }

        public IActionResult Index()
        {

            var count_ToaNha = _context.ToaNha.Count();
            var count_CanHo = _context.CanHo.Count();
            var count_HopDong = _context.HopDong.Count();
            var count_LoaiThanhToanHopDong = _context.LoaiTTHD.Count();
            var count_DichVu = _context.DichVu.Count();
            var count_ThietBiThongMinh = _context.LoaiThietBi.Count();
            var count_User = _context.KhachHang.Count();
            var count_PTTT = _context.PTTT.Count();
            var count_VaiTro = _context.Roles.Count();

            ViewBag.CountToaNha = count_ToaNha;
            ViewBag.CountCanHo = count_CanHo;
            ViewBag.CountHopDong = count_HopDong;
            ViewBag.CountDichVu = count_DichVu;
            ViewBag.CountLoaiThanhToanHopDong = count_LoaiThanhToanHopDong;
            ViewBag.CountThietBiThongMinh = count_ThietBiThongMinh;
            ViewBag.CountUser = count_User;
            ViewBag.ContPTTT = count_PTTT;
            ViewBag.ContVaiTro = count_VaiTro;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GetChartData(DateTime? startDate = null, DateTime? endDate = null)
        {
            var data = await _thongkeRepository.GetThongKeAsync(startDate, endDate);
            return Json(data);
        }

    }
}
