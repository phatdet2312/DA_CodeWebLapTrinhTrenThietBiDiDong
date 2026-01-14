using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyLich;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLLich;

namespace WebsiteSmartHealthHome.Controllers
{
    [Authorize(Roles = "Customer")]
    public class QuanLyLichController : Controller
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ILichRepository _lichRepository;
        private readonly ISuKienRepository _suKienRepository;

        public QuanLyLichController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            ILichRepository lichRepository,
            ISuKienRepository suKienRepository)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _lichRepository = lichRepository;
            _suKienRepository = suKienRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Lấy danh sách lịch của khách hàng hiện tại
        [HttpGet]
        public async Task<IActionResult> LayDanhSachLich()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy thông tin khách hàng" });

            var danhSachLich = await _lichRepository.LayTatCaLichCuaKhachHangAsync(khachHang.MaKH);

            var result = danhSachLich.Select(l => new
            {
                maLich = l.MaLich,
                tenLich = l.TenLich ?? "Lịch không tên",
                mauSac = l.MauSac ?? "#F28C38",
                moTa = l.MoTa
            });

            return Json(new { thanhCong = true, danhSach = result });
        }

        // Thêm lịch mới
        [HttpPost]
        public async Task<IActionResult> ThemLichMoi(string tenLich, string mauSac = "#F28C38", string? moTa = null)
        {
            if (string.IsNullOrWhiteSpace(tenLich))
                return Json(new { thanhCong = false, thongDiep = "Tên lịch không được để trống" });

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy khách hàng" });

            var lichMoi = new Lich
            {
                MaKH = khachHang.MaKH,
                TenLich = tenLich.Trim(),
                MauSac = mauSac,
                MoTa = moTa?.Trim(),
                ThoiGian = DateTime.Now
            };

            await _lichRepository.ThemLichAsync(lichMoi);

            return Json(new
            {
                thanhCong = true,
                thongDiep = "Thêm lịch thành công!",
                lich = new
                {
                    maLich = lichMoi.MaLich,
                    tenLich = lichMoi.TenLich,
                    mauSac = lichMoi.MauSac,
                    moTa = lichMoi.MoTa
                }
            });
        }

        // Sửa lịch
        [HttpPost]
        public async Task<IActionResult> SuaLich(int maLich, string tenLich, string mauSac)
        {
            if (string.IsNullOrWhiteSpace(tenLich))
                return Json(new { thanhCong = false, thongDiep = "Tên lịch không được để trống" });

            var lich = await _lichRepository.LayLichTheoIdAsync(maLich);
            if (lich == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy lịch" });

            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null || lich.MaKH != khachHang.MaKH)
                return Json(new { thanhCong = false, thongDiep = "Bạn không có quyền sửa lịch này" });

            lich.TenLich = tenLich.Trim();
            lich.MauSac = mauSac;

            await _lichRepository.CapNhatLichAsync(lich);

            return Json(new
            {
                thanhCong = true,
                thongDiep = "Sửa lịch thành công!",
                lich = new
                {
                    maLich = lich.MaLich,
                    tenLich = lich.TenLich,
                    mauSac = lich.MauSac
                }
            });
        }

        
        // Xóa lịch (sẽ dùng sau)
        [HttpPost]
        public async Task<IActionResult> XoaLich(int maLich)
        {
            var lich = await _lichRepository.LayLichTheoIdAsync(maLich);
            if (lich == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy lịch" });

            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null || lich.MaKH != khachHang.MaKH)
                return Json(new { thanhCong = false, thongDiep = "Bạn không có quyền xóa lịch này" });

            await _lichRepository.XoaLichAsync(maLich);

            return Json(new { thanhCong = true, thongDiep = "Xóa lịch thành công" });
        }

        // Lấy danh sách sự kiện trong tháng hiện tại (bao gồm cả ngày bắt đầu và kết thúc)
        [HttpGet]
        public async Task<IActionResult> LaySuKienTrongThang(int nam, int thang)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { thanhCong = false });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { thanhCong = false });

            var tuNgay = new DateTime(nam, thang, 1);
            var denNgay = tuNgay.AddMonths(1);

            var suKienList = await _suKienRepository.LaySuKienTrongKhoangThoiGianAsync(tuNgay.AddMonths(-1), denNgay.AddMonths(1), khachHang.MaKH);
            // Lấy rộng hơn 1 tháng trước/sau để bắt sự kiện kéo dài qua tháng

            var result = suKienList.Select(sk => new
            {
                maSuKien = sk.MaSuKien,
                tieuDe = sk.TieuDe,
                ngayBatDau = sk.ThoiGianBatDau.Day,
                thangBatDau = sk.ThoiGianBatDau.Month,
                namBatDau = sk.ThoiGianBatDau.Year,
                ngayKetThuc = sk.ThoiGIanKetThuc.Day,
                thangKetThuc = sk.ThoiGIanKetThuc.Month,
                namKetThuc = sk.ThoiGIanKetThuc.Year,
                mauSac = sk.Lich.MauSac ?? "#F28C38",
                thoiGian = $"{sk.ThoiGianBatDau:HH:mm} - {sk.ThoiGIanKetThuc:HH:mm}",
                diaDiem = sk.DiaDiem ?? "",
                moTa = sk.MoTa ?? ""
            }).ToList();

            return Json(new { thanhCong = true, suKien = result });
        }

        // Thêm sự kiện mới
        [HttpPost]
        public async Task<IActionResult> ThemSuKienMoi(
            int maLich,
            string tieuDe,
            DateTime thoiGianBatDau,
            DateTime thoiGianKetThuc,
            string? diaDiem = null,
            string? moTa = null)
        {
            if (string.IsNullOrWhiteSpace(tieuDe))
                return Json(new { thanhCong = false, thongDiep = "Tiêu đề sự kiện không được để trống" });

            if (thoiGianBatDau >= thoiGianKetThuc)
                return Json(new { thanhCong = false, thongDiep = "Thời gian kết thúc phải sau thời gian bắt đầu" });

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy khách hàng" });

            var lich = await _lichRepository.LayLichTheoIdAsync(maLich);
            if (lich == null || lich.MaKH != khachHang.MaKH)
                return Json(new { thanhCong = false, thongDiep = "Lịch không tồn tại hoặc không thuộc về bạn" });

            var suKienMoi = new SuKien
            {
                MaLich = maLich,
                TieuDe = tieuDe.Trim(),
                ThoiGianBatDau = thoiGianBatDau,
                ThoiGIanKetThuc = thoiGianKetThuc,
                DiaDiem = diaDiem?.Trim(),
                MoTa = moTa?.Trim()
            };

            await _suKienRepository.ThemSuKienAsync(suKienMoi);

            return Json(new
            {
                thanhCong = true,
                thongDiep = "Thêm sự kiện thành công!",
                suKien = new
                {
                    maSuKien = suKienMoi.MaSuKien,
                    tieuDe = suKienMoi.TieuDe,
                    ngay = suKienMoi.ThoiGianBatDau.Day,
                    mauSac = lich.MauSac
                }
            });
        }


        // Sửa sự kiện
        [HttpPost]
        public async Task<IActionResult> SuaSuKien(
            int maSuKien,
            int maLich,
            string tieuDe,
            DateTime thoiGianBatDau,
            DateTime thoiGianKetThuc,
            string? diaDiem = null,
            string? moTa = null)
        {
            if (string.IsNullOrWhiteSpace(tieuDe))
                return Json(new { thanhCong = false, thongDiep = "Tiêu đề không được để trống" });

            if (thoiGianBatDau >= thoiGianKetThuc)
                return Json(new { thanhCong = false, thongDiep = "Thời gian kết thúc phải sau thời gian bắt đầu" });

            var suKien = await _suKienRepository.LaySuKienTheoIdAsync(maSuKien);
            if (suKien == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy sự kiện" });

            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null || suKien.Lich.MaKH != khachHang.MaKH)
                return Json(new { thanhCong = false, thongDiep = "Bạn không có quyền sửa sự kiện này" });

            suKien.MaLich = maLich;
            suKien.TieuDe = tieuDe.Trim();
            suKien.ThoiGianBatDau = thoiGianBatDau;
            suKien.ThoiGIanKetThuc = thoiGianKetThuc;
            suKien.DiaDiem = diaDiem?.Trim();
            suKien.MoTa = moTa?.Trim();

            await _suKienRepository.CapNhatSuKienAsync(suKien);

            return Json(new
            {
                thanhCong = true,
                thongDiep = "Sửa sự kiện thành công!",
                suKien = new
                {
                    maSuKien = suKien.MaSuKien,
                    tieuDe = suKien.TieuDe,
                    ngay = suKien.ThoiGianBatDau.Day,
                    mauSac = suKien.Lich.MauSac
                }
            });
        }

        // Xóa sự kiện
        [HttpPost]
        public async Task<IActionResult> XoaSuKien(int maSuKien)
        {
            var suKien = await _suKienRepository.LaySuKienTheoIdAsync(maSuKien);
            if (suKien == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy sự kiện" });

            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null || suKien.Lich.MaKH != khachHang.MaKH)
                return Json(new { thanhCong = false, thongDiep = "Bạn không có quyền xóa sự kiện này" });

            await _suKienRepository.XoaSuKienAsync(maSuKien);

            return Json(new { thanhCong = true, thongDiep = "Xóa sự kiện thành công" });
        }
    }
}
