//Areas/Admin/Controller/DichVuController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DichVuController : Controller
    {
        private readonly IDichVuRepository _dichVuRepository;
        private readonly ApplicationDbContext _context;

        public DichVuController(IDichVuRepository dichVuRepository, ApplicationDbContext context)
        {
            _dichVuRepository = dichVuRepository;
            _context = context;
        }

        // Hiển thị danh sách dịch vụ và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string sapXepTenDV = "macDinh")
        {
            var dichVus = (await _dichVuRepository.GetAllAsync()).ToList();

            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["sapXepTenDV"] = sapXepTenDV;

            // Lọc theo trạng thái
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    dichVus = dichVus.Where(d => !d.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    dichVus = dichVus.Where(d => d.TTHienThi).ToList();
                    break;
            }

            // Sắp xếp theo tên dịch vụ
            switch (sapXepTenDV)
            {
                case "aDenZ":
                    dichVus = dichVus.OrderBy(d => d.TenDV).ToList();
                    break;
                case "zDenA":
                    dichVus = dichVus.OrderByDescending(d => d.TenDV).ToList();
                    break;
                default:
                    break;
            }

            // Tìm kiếm
            if (string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                return View(dichVus);
            }

            var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ketQuaTimKiem = new List<DichVu>();
            var diemSo = new List<int>();

            for (int i = 0; i < dichVus.Count; i++)
            {
                int diem = TinhSoTuKhop(dichVus[i], tuKhoaArray);
                if (diem > 0)
                {
                    ketQuaTimKiem.Add(dichVus[i]);
                    diemSo.Add(diem);
                }
            }

            for (int i = 0; i < ketQuaTimKiem.Count - 1; i++)
            {
                for (int j = i + 1; j < ketQuaTimKiem.Count; j++)
                {
                    if (diemSo[i] < diemSo[j])
                    {
                        var temp = ketQuaTimKiem[i];
                        ketQuaTimKiem[i] = ketQuaTimKiem[j];
                        ketQuaTimKiem[j] = temp;
                        var tempDiem = diemSo[i];
                        diemSo[i] = diemSo[j];
                        diemSo[j] = tempDiem;
                    }
                }
            }

            if (ketQuaTimKiem.Count > 0)
            {
                return View(ketQuaTimKiem);
            }
            else
            {
                ViewBag.KetQuaTimKiem = "Không có dịch vụ liên quan.";
                var goiY = dichVus.Take(3).ToList();
                return View(goiY);
            }
        }

        // Action gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            var dichVus = (await _dichVuRepository.GetAllAsync()).ToList();

            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    dichVus = dichVus.Where(d => !d.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    dichVus = dichVus.Where(d => d.TTHienThi).ToList();
                    break;
            }

            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();

            for (int i = 0; i < dichVus.Count; i++)
            {
                int diem = TinhSoKyTuKhop(dichVus[i], tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new
                    {
                        maDV = dichVus[i].MaDV,
                        tenDV = dichVus[i].TenDV,
                        urlIcon = dichVus[i].UrlIcon
                    });
                    diemSo.Add(diem);
                }
            }

            for (int i = 0; i < goiY.Count - 1; i++)
            {
                for (int j = i + 1; j < goiY.Count; j++)
                {
                    if (diemSo[i] < diemSo[j])
                    {
                        var temp = goiY[i];
                        goiY[i] = goiY[j];
                        goiY[j] = temp;
                        var tempDiem = diemSo[i];
                        diemSo[i] = diemSo[j];
                        diemSo[j] = tempDiem;
                    }
                }
            }

            var ketQua = new List<object>();
            for (int i = 0; i < 3 && i < goiY.Count; i++)
            {
                ketQua.Add(goiY[i]);
            }

            return Json(ketQua);
        }

        // Hàm tính số từ khớp
        private int TinhSoTuKhop(DichVu dichVu, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenDV = (" " + (dichVu.TenDV?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenDV.Contains(tuKhoa))
                    soTuKhop += 1;
            }
            return soTuKhop;
        }

        // Hàm tính số ký tự khớp
        private int TinhSoKyTuKhop(DichVu dichVu, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenDV = dichVu.TenDV?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tu in tuKhoaArray)
            {
                if (tenDV.Contains(tu))
                    soKyTuKhop += tu.Length;
            }
            return soKyTuKhop;
        }

        // Hiển thị form thêm dịch vụ mới
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }

        // Hiển thị thông tin chi tiết dịch vụ
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Display(int id)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu == null)
            {
                return NotFound();
            }
            return View(dichVu);
        }

        // Xử lý thêm dịch vụ
        [HttpPost]
        public async Task<IActionResult> Add(DichVu dichVu, IFormFile urlIcon)
        {
            ModelState.Remove("UrlIcon"); // Loại bỏ validation cho UrlIcon

            if (urlIcon == null || urlIcon.Length == 0)
            {
                ModelState.AddModelError("UrlIcon", "Vui lòng chọn icon dịch vụ.");
            }

            if (ModelState.IsValid)
            {
                if (urlIcon != null && urlIcon.Length > 0)
                {
                    dichVu.UrlIcon = await SaveImage(urlIcon);
                }

                dichVu.TTHienThi = true;
                await _dichVuRepository.AddAsync(dichVu);
                return RedirectToAction(nameof(Index));
            }

            return View(dichVu);
        }

        // Hiển thị form cập nhật dịch vụ
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Update(int id)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu == null)
            {
                return NotFound();
            }
            return View(dichVu);
        }

        // Xử lý cập nhật dịch vụ
        [HttpPost]
        public async Task<IActionResult> Update(int id, DichVu dichVu, IFormFile urlIcon)
        {
            ModelState.Remove("UrlIcon");
            if (id != dichVu.MaDV)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingDichVu = await _dichVuRepository.GetByIdAsync(id);
                if (existingDichVu == null)
                {
                    return NotFound();
                }

                // Xử lý ảnh
                if (urlIcon != null && urlIcon.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existingDichVu.UrlIcon))
                    {
                        var oldPath = Path.Combine("wwwroot", existingDichVu.UrlIcon.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    existingDichVu.UrlIcon = await SaveImage(urlIcon);
                }

                existingDichVu.TenDV = dichVu.TenDV;
                existingDichVu.TTHienThi = dichVu.TTHienThi;

                await _dichVuRepository.UpdateAsync(existingDichVu);
                return RedirectToAction(nameof(Index));
            }

            return View(dichVu);
        }

        // Hiển thị form xác nhận xóa dịch vụ
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu == null)
            {
                return NotFound();
            }
            return View(dichVu);
        }

        // Xử lý xóa dịch vụ
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu != null)
            {
                if (!string.IsNullOrEmpty(dichVu.UrlIcon))
                {
                    var imagePath = Path.Combine("wwwroot", dichVu.UrlIcon.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
                await _dichVuRepository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }

        // Xử lý xóa nhiều dịch vụ
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNhieuDichVu(List<int> selectedDichVuMaDV)
        {
            if (selectedDichVuMaDV == null || selectedDichVuMaDV.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một dịch vụ để xóa.";
                return RedirectToAction("Index");
            }

            for (int i = 0; i < selectedDichVuMaDV.Count; i++)
            {
                var dichVu = await _dichVuRepository.GetByIdAsync(selectedDichVuMaDV[i]);
                if (dichVu != null)
                {
                    if (!string.IsNullOrEmpty(dichVu.UrlIcon))
                    {
                        var imagePath = Path.Combine("wwwroot", dichVu.UrlIcon.TrimStart('/'));
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }
                    await _dichVuRepository.DeleteAsync(selectedDichVuMaDV[i]);
                }
            }

            TempData["Message"] = $"Đã xóa {selectedDichVuMaDV.Count} dịch vụ.";
            return RedirectToAction("Index");
        }

        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool status, string chonTrangThai)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu == null)
            {
                return Json(new { success = false, message = "Dịch vụ không tồn tại." });
            }

            dichVu.TTHienThi = status;
            await _dichVuRepository.UpdateAsync(dichVu);

            return Json(new { success = true });
        }

        // Cập nhật trạng thái nhiều dịch vụ
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedDichVuMaDV, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedDichVuMaDV))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một dịch vụ để cập nhật." });
            }

            var danhSachMaDV = new List<int>();
            var mangId = selectedDichVuMaDV.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maDV))
                {
                    danhSachMaDV.Add(maDV);
                }
            }

            if (danhSachMaDV.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách dịch vụ không hợp lệ." });
            }

            var updateDichVu = new List<object>();
            for (int i = 0; i < danhSachMaDV.Count; i++)
            {
                var dichVu = await _dichVuRepository.GetByIdAsync(danhSachMaDV[i]);
                if (dichVu != null)
                {
                    var trangThaiCu = dichVu.TTHienThi;
                    dichVu.TTHienThi = newTrangThai;
                    await _dichVuRepository.UpdateAsync(dichVu);
                    updateDichVu.Add(new
                    {
                        maDV = dichVu.MaDV,
                        tenDV = dichVu.TenDV,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }

            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái cho {danhSachMaDV.Count} dịch vụ.",
                updatedDichVu = updateDichVu
            });
        }

        // Hàm lưu ảnh
        private async Task<string> SaveImage(IFormFile image)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var savePath = Path.Combine("wwwroot/images/dichvu", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)); // Tạo thư mục nếu chưa có
            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return "/images/dichvu/" + fileName;
        }
    }
}
