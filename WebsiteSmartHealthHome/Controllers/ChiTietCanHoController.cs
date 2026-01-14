//Controller/ChiTietCanHoController.cs

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Controllers
{
    
    public class ChiTietCanHoController : Controller
    {
       


        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly INguoiDungRepository _nguoiDungRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IDSACanHoRepository _dsaCanHoRepository;
        private readonly IDSAPhongRepository _dsaPhongRepository;
        private readonly IPhongRepository _phongRepository;
        private readonly ApplicationDbContext _context;

        public ChiTietCanHoController(
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context,
            INguoiDungRepository nguoiDungRepository,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            IDSACanHoRepository dsaCanHoRepository,
             IDSAPhongRepository dsaPhongRepository,
            IPhongRepository phongRepository,
            ICanHoRepository canHoRepository)
        {
            _userManager = userManager;
            _context = context;
            _nguoiDungRepository = nguoiDungRepository;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _dsaCanHoRepository = dsaCanHoRepository;
            _dsaPhongRepository = dsaPhongRepository;
            _canHoRepository = canHoRepository;
            _phongRepository = phongRepository;
        }

        // Trang chính – lấy dữ liệu đầu tiên
        public async Task<IActionResult> Index(int id)
        {
            await DatHoTenVaoViewBag(); // Giữ nguyên hàm của bạn
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            ViewData["Title"] = "Căn Hộ Của Tôi";
            ViewBag.MaCanHo = id;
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
            // await LaySoLuongGioHang(); // Gọi để lấy số lượng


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


        // JSON: Lấy chi tiết 1 hợp đồng cụ thể (khi switch)
        [HttpGet]
        public async Task<IActionResult> LayChiTietCanHoJson(int maCanHo)
        {

            if (maCanHo == null)
                return Json(new { thanhCong = false, thongDiep = $"Không tìm thấy căn hộ!" });
            
            var canHo = await _canHoRepository.GetByIdAsync(maCanHo);

            if (canHo == null)
                return Json(new { thanhCong = false, thongDiep = $"Không tìm thấy căn hộ!" });



            var dsAnhPhu = await _dsaCanHoRepository.GetByMaCanHoAsync(maCanHo);

            var result = new
            {
                maCanHo = canHo.MaCanHo,
                tenCanHo = canHo.TenCanHo,
                tenTang = canHo.Tang.TenTang,
                viTriDay = canHo?.ViTriDay ?? 0,
                tenToa = canHo.Tang.ToaNha.TenToaNha,
                dai = canHo.Dai,
                rong = canHo.Rong,
                cao = canHo.Cao,
                giaBan = canHo.Gia ?? 0,
                giaThue = canHo.GiaThue ?? 0,
                giaCocToiThieu = canHo.TTTTvaMucTT?.MucDo ?? 0,//giá cọc tối thiểu
                SoPhong = canHo.Phongs?.Count ?? 0,
                moTa = canHo.MoTa ?? "Căn hộ cao cấp với thiết kế hiện đại, view đẹp.",
                tamNhin = canHo.TamNhin ?? "Không xác định",
                danhSachAnh = dsAnhPhu.Select(a => a.UrlAnh).ToList(),
                urlAnh = canHo.UrlAnh ?? "/AnhHeThong/CanHo/CanHo_Chinh.png",
                // Giữ nguyên demo cho phần này
                tienIch = new[] { "Hồ bơi vô cực", "Gym cao cấp", "Spa thư giãn", "An ninh 24/7", "Hầm xe tự động" },
                danhGia = new[]
                {
                    new { ten = "Nguyễn Văn A", diem = 5.0, noiDung = "Tuyệt vời, view đẹp mê ly!" },
                    new { ten = "Trần Thị B", diem = 4.8, noiDung = "Nội thất sang trọng, dịch vụ đỉnh cao." },
                    new { ten = "Lê Minh C", diem = 4.9, noiDung = "Đáng giá từng đồng!" }
                },
                thanhCong = true
            };

            return Json(result);
        }





        [HttpGet]
        public async Task<IActionResult> LayPhongCuaCanHo(int maCanHo)
        {
            var phongs = await _phongRepository.GetByMaCanHoAsync(maCanHo);

            var result = new List<object>();

            foreach (var phong in phongs)
            {
                var dsAnhPhong = await _dsaPhongRepository.GetByMaPhongAsync(phong.MaPhong);

                result.Add(new
                {
                    maPhong = phong.MaPhong,
                    tenPhong = phong.TenPhong,
                    danhSachAnhPhong = dsAnhPhong.Select(a => a.UrlAnh).ToList()
                });
            }

            return Json(new { thanhCong = true, phongs = result });
        }


    }
}
