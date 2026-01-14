//Controller/CanHoController.cs

using System.Collections.Specialized;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyTrangThai;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Services.MQTT;

namespace WebsiteSmartHealthHome.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CanHoCuaToiController : Controller
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly INguoiDungRepository _nguoiDungRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IDSACanHoRepository _dsaCanHoRepository;
        private readonly IDSAPhongRepository _dsaPhongRepository;
        private readonly IPhongRepository _phongRepository;
        private readonly ICT_ThietBiRepository _ctThietBiRepository;
        private readonly ApplicationDbContext _context;
        private readonly IMqttDieuKhienService _mqttDieuKhienService;

       public CanHoCuaToiController(
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context,
            IMqttDieuKhienService mqttDieuKhienService,
            INguoiDungRepository nguoiDungRepository,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            IDSACanHoRepository dsaCanHoRepository,
             IDSAPhongRepository dsaPhongRepository,
            IPhongRepository phongRepository,
            ICT_ThietBiRepository ctThietBiRepository,
            ICanHoRepository canHoRepository)
        {
            _userManager = userManager;
            _context = context;
            _mqttDieuKhienService = mqttDieuKhienService;
            _nguoiDungRepository = nguoiDungRepository;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _dsaCanHoRepository = dsaCanHoRepository;
            _dsaPhongRepository = dsaPhongRepository;
            _canHoRepository = canHoRepository;
            _phongRepository = phongRepository;
            _ctThietBiRepository = ctThietBiRepository;
        }

        // Trang chính – lấy dữ liệu đầu tiên
        public async Task<IActionResult> Index()
        {
            await DatHoTenVaoViewBag(); // Giữ nguyên hàm của bạn
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            ViewData["Title"] = "Căn Hộ Của Tôi";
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



        // JSON: Lấy tất cả hợp đồng của khách (để switch)
        [HttpGet]
        public async Task<IActionResult> LayDanhSachHopDongCuaKhach()
        {
            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var danhSachHopDong = await _hopDongRepository.GetAllAsync();
            var hopDongCuaKhach = danhSachHopDong
                .Where(hd => hd.MaKH == khachHang.MaKH)
                .OrderBy(hd => hd.NgayHieuLuc) // Sắp xếp theo ngày hiệu lực
                .ToList();

            var result = hopDongCuaKhach.Select(hd => new
            {
                maHopDong = hd.MaHopDong,
                maCanHo = hd.MaCanHo,
                tenCanHo = hd.CanHo.TenCanHo,
                tenTang = hd.CanHo.Tang.TenTang,
                tenToa = hd.CanHo.Tang.ToaNha.TenToaNha,
                ngayHieuLuc = hd.NgayHieuLuc?.ToString("dd/MM/yyyy"),
                ngayHetHan = hd.NgayHetHan?.ToString("dd/MM/yyyy") ?? "Vĩnh viễn",
                trangThaiHD = hd.TrạngThaiHD == true ? 1 : 0, // 1 = hiệu lực, 0 = hủy
                thanhCong= true
            }).ToList();

            return Json(result);
        }

        // JSON: Lấy chi tiết 1 hợp đồng cụ thể (khi switch)
        [HttpGet]
        public async Task<IActionResult> LayChiTietHopDong(int maHopDong)
        {
            var hopDong = await _hopDongRepository.GetByIdAsync(maHopDong);
            if (hopDong == null) 
                return Json(new { thanhCong = false, thongDiep = "Không tìm thấy hợp đồng!" });

            var canHo = await _canHoRepository.GetByIdAsync(hopDong.MaCanHo);
            
            if (hopDong == null)
                return Json(new { thanhCong = false, thongDiep = $"Không tìm thấy căn hộ với MaCanHo = {hopDong.MaCanHo}!" });
           

            // TÍNH SỐ THÀNH VIÊN = SỐ HỢP ĐỒNG ĐANG HIỆU LỰC CỦA CĂN HỘ NÀY
            var ngayHienTai = DateTime.Today;
            var soThanhVien = await _hopDongRepository.GetAllAsync();
            var dem = soThanhVien
                .Count(hd => hd.MaCanHo == hopDong.MaCanHo &&
                             hd.TrạngThaiHD == true &&
                             (!hd.NgayHetHan.HasValue || hd.NgayHetHan.Value >= ngayHienTai));

            var dsAnhPhu = await _dsaCanHoRepository.GetByMaCanHoAsync(hopDong.MaCanHo);

            var result = new
            {
                maHopDong = hopDong.MaHopDong,
                maCanHo = hopDong.MaCanHo,
                tenCanHo = canHo.TenCanHo,
                tenTang = canHo.Tang.TenTang,
                viTriDay = canHo?.ViTriDay ?? 0,
                tenToa = canHo.Tang.ToaNha.TenToaNha,
                giaTriCanHo = hopDong.GiaTriCanHo ?? 0,
                giaThoaThuan = hopDong.GiaThoaThuan ?? 0,
                ngayHieuLuc = hopDong.NgayHieuLuc?.ToString("dd/MM/yyyy") ?? "Chưa cài đặt",
                ngayHetHan = hopDong.NgayHetHan?.ToString("dd/MM/yyyy") ?? "Vĩnh viễn",
                trangThaiHD = hopDong.TrạngThaiHD == null ? "Đã huỷ" :
                              hopDong.TrạngThaiHD == true ? "Hiệu lực" : "Chờ ký",
                trangThaiMa = hopDong.TrạngThaiHD == true ? 1 : 0,
                soThanhVien = dem,
                tenLoaiHopDong = hopDong.LoaiHopDong.TenLoai ?? "Chưa rõ",
                tenVaiTro = hopDong.VaiTroHD.TenVaiTro ?? "?",
                danhSachAnh = dsAnhPhu.Select(a => a.UrlAnh).ToList(),
                urlAnh = canHo.UrlAnh ?? "/AnhHeThong/CanHo/CanHo_Chinh.png",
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

        [HttpGet]
        public async Task<IActionResult> LayYeuCauCapNhat(int maPhong)
        {
            try
            {
                await _mqttDieuKhienService.DamBaoKetNoiAsync();
                // 1. GỬI YÊU CẦU BÁO CÁO TRẠNG THÁI CHO TẤT CẢ THIẾT BỊ TRONG PHÒNG
                await _mqttDieuKhienService.YeuCauBaoCaoTrangThaiAsync(maPhong);

                return Json(new { success = true});
            }

            catch (Exception ex)
            {
                return Json(new { thanhCong = false, thongDiep = "Lỗi tải dữ liệu!" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> LayThietBiCuaPhong(int maPhong)
        {
            try {
                await LayYeuCauCapNhat(maPhong);
                await Task.Delay(3000);
                var thietBiList = await _ctThietBiRepository.LayThietBiTheoPhongAsync(maPhong);

                if (thietBiList == null)
                {
                    return Json(new { thanhCong = false, thongDiep = "Phòng không có thiết bị nào!" });
                }

               
                var result = thietBiList.Select(tb => new
                {
                    maCT = tb.MaCT,
                    tenThietBi = tb.TenThietBi,
                    loaiThietBi = tb.LoaiThietBi.TenLoai,
                    icon = tb.LoaiThietBi.Icon ?? "bi-plug-fill",
                    trangThai = tb.TrangThai,
                    nhietDo = tb.NhietDo,
                    amLuong = tb.AmLuong,
                    doMoRem = tb.DoMoRem,
                    thoigianthaydoi = tb.ThoiGianThayDoi,
                    thoigianonlinecuoi = tb.ThoigianOnlineCuoi,
                    isOnline = (DateTime.Now - tb.ThoigianOnlineCuoi).TotalSeconds <= 20

                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex) {
                return Json(new { thanhCong = false, thongDiep = "Lỗi tải dữ liệu!" });
            }
        }



        [HttpPost]
        public async Task<IActionResult> CapNhatTrangThaiThietBi(int maCT, bool trangThai)
        {
            var tb = await _ctThietBiRepository.GetByIdAsync(maCT);
            if (tb == null) return Json(new { success = false, message = "Không tìm thấy thiết bị!" });

            tb.TrangThai = trangThai;
            tb.ThoiGianThayDoi = DateTime.Now;
            await _ctThietBiRepository.CapNhatAsync(tb);


            string lenh = trangThai ? "BAT" : "TAT";
            await _mqttDieuKhienService.GuiLenhThietBiAsync(maCT, lenh);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatGiaTriThietBi(int maCT, string loaiCapNhat, int giaTri)
        {
            var tb = await _ctThietBiRepository.GetByIdAsync(maCT);
            if (tb == null) return Json(new { success = false });

            switch (loaiCapNhat.ToLower())
            {
                case "nhietdo": tb.NhietDo = giaTri; break;
                case "amluong": tb.AmLuong = giaTri; break;
                case "domorem": tb.DoMoRem = giaTri; break;
            }
            tb.ThoiGianThayDoi = DateTime.Now;
            await _ctThietBiRepository.CapNhatAsync(tb);

            await _mqttDieuKhienService.GuiLenhThietBiAsync(maCT, loaiCapNhat.ToUpper(), giaTri);


            return Json(new { success = true });
        }
    }
}
