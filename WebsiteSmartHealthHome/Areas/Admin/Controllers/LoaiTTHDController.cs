//Areas/Admin/Controller/LoaiTTHDController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoaiTTHDController : Controller
    {
        private readonly ILoaiTTHDRepository _loaiTTHDRepository;
        private readonly ApplicationDbContext _context;

        public LoaiTTHDController(ILoaiTTHDRepository loaiTTHDRepository, ApplicationDbContext context)
        {
            _loaiTTHDRepository = loaiTTHDRepository;
            _context = context;
        }

        // Hiển thị danh sách loại thanh toán hợp đồng và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string sapXepTenLoaiTTHD = "macDinh")
        {
            var loaiTTHDs = (await _loaiTTHDRepository.GetAllAsync()).ToList();

            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["sapXepTenLoaiTTHD"] = sapXepTenLoaiTTHD;

            // Lọc theo trạng thái
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    loaiTTHDs = loaiTTHDs.Where(d => !d.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    loaiTTHDs = loaiTTHDs.Where(d => d.TTHienThi).ToList();
                    break;
            }

            // Sắp xếp theo tên loại thanh toán
            switch (sapXepTenLoaiTTHD)
            {
                case "aDenZ":
                    loaiTTHDs = loaiTTHDs.OrderBy(d => d.TenLoaiTT).ToList();
                    break;
                case "zDenA":
                    loaiTTHDs = loaiTTHDs.OrderByDescending(d => d.TenLoaiTT).ToList();
                    break;
                default:
                    break;
            }

            // Tìm kiếm – giống hệt DichVu
            if (string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                return View(loaiTTHDs);
            }

            var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ketQuaTimKiem = new List<LoaiTTHD>();
            var diemSo = new List<int>();

            for (int i = 0; i < loaiTTHDs.Count; i++)
            {
                int diem = TinhSoTuKhop(loaiTTHDs[i], tuKhoaArray);
                if (diem > 0)
                {
                    ketQuaTimKiem.Add(loaiTTHDs[i]);
                    diemSo.Add(diem);
                }
            }

            // Sắp xếp theo độ khớp
            for (int i = 0; i < ketQuaTimKiem.Count - 1; i++)
            {
                for (int j = i + 1; j < ketQuaTimKiem.Count; j++)
                {
                    if (diemSo[i] < diemSo[j])
                    {
                        (ketQuaTimKiem[i], ketQuaTimKiem[j]) = (ketQuaTimKiem[j], ketQuaTimKiem[i]);
                        (diemSo[i], diemSo[j]) = (diemSo[j], diemSo[i]);
                    }
                }
            }

            if (ketQuaTimKiem.Count > 0)
            {
                return View(ketQuaTimKiem);
            }
            else
            {
                ViewBag.KetQuaTimKiem = "Không có loại thanh toán hợp đồng nào liên quan.";
                var goiY = loaiTTHDs.Take(3).ToList();
                return View(goiY);
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            var loaiTTHDs = (await _loaiTTHDRepository.GetAllAsync()).ToList();

            switch (chonTrangThai)
            {
                case "tatCa": break;
                case "tatHienThi":
                    loaiTTHDs = loaiTTHDs.Where(d => !d.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    loaiTTHDs = loaiTTHDs.Where(d => d.TTHienThi).ToList();
                    break;
            }

            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();

            for (int i = 0; i < loaiTTHDs.Count; i++)
            {
                int diem = TinhSoKyTuKhop(loaiTTHDs[i], tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new
                    {
                        maLoaiTT = loaiTTHDs[i].MaLoaiTT,
                        tenLoaiTT = loaiTTHDs[i].TenLoaiTT,
                        urlIcon = loaiTTHDs[i].UrlIcon
                    });
                    diemSo.Add(diem);
                }
            }

            // Sắp xếp giống hệt
            for (int i = 0; i < goiY.Count - 1; i++)
            {
                for (int j = i + 1; j < goiY.Count; j++)
                {
                    if (diemSo[i] < diemSo[j])
                    {
                        (goiY[i], goiY[j]) = (goiY[j], goiY[i]);
                        (diemSo[i], diemSo[j]) = (diemSo[j], diemSo[i]);
                    }
                }
            }

            return Json(goiY.Take(3));
        }

        private int TinhSoTuKhop(LoaiTTHD loai, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var ten = (" " + (loai.TenLoaiTT?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (ten.Contains(tu)) soTuKhop += 1;
            }
            return soTuKhop;
        }

        private int TinhSoKyTuKhop(LoaiTTHD loai, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var ten = loai.TenLoaiTT?.ToLower() ?? "";
            var arr = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in arr)
            {
                if (ten.Contains(tu)) soKyTuKhop += tu.Length;
            }
            return soKyTuKhop;
        }

        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Display(int id)
        {
            var loaiTTHD = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loaiTTHD == null)
            {
                return NotFound();
            }
            return View(loaiTTHD);
        }


        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(LoaiTTHD loaiTTHD, IFormFile urlIcon)
        {
            ModelState.Remove("UrlIcon");

            if (urlIcon == null || urlIcon.Length == 0)
            {
                ModelState.AddModelError("UrlIcon", "Vui lòng chọn icon loại thanh toán.");
            }

            if (ModelState.IsValid)
            {
                if (urlIcon != null && urlIcon.Length > 0)
                {
                    loaiTTHD.UrlIcon = await SaveImage(urlIcon);
                }
                loaiTTHD.TTHienThi = true;
                await _loaiTTHDRepository.AddAsync(loaiTTHD);
                return RedirectToAction(nameof(Index));
            }
            return View(loaiTTHD);
        }

        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Update(int id)
        {
            var loai = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loai == null) return NotFound();
            return View(loai);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, LoaiTTHD loaiTTHD, IFormFile urlIcon)
        {
            ModelState.Remove("UrlIcon");
            if (id != loaiTTHD.MaLoaiTT) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _loaiTTHDRepository.GetByIdAsync(id);
                if (existing == null) return NotFound();

                if (urlIcon != null && urlIcon.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existing.UrlIcon))
                    {
                        var oldPath = Path.Combine("wwwroot", existing.UrlIcon.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }
                    existing.UrlIcon = await SaveImage(urlIcon);
                }

                existing.TenLoaiTT = loaiTTHD.TenLoaiTT;
                existing.TTHienThi = loaiTTHD.TTHienThi;

                await _loaiTTHDRepository.UpdateAsync(existing);
                return RedirectToAction(nameof(Index));
            }
            return View(loaiTTHD);
        }

        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var loai = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loai == null) return NotFound();
            return View(loai);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loai = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loai != null)
            {
                if (!string.IsNullOrEmpty(loai.UrlIcon))
                {
                    var path = Path.Combine("wwwroot", loai.UrlIcon.TrimStart('/'));
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                await _loaiTTHDRepository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNhieuLoaiTTHD(List<int> selectedLoaiTTHDMaLoaiTT)
        {
            if (selectedLoaiTTHDMaLoaiTT == null || selectedLoaiTTHDMaLoaiTT.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một loại thanh toán để xóa.";
                return RedirectToAction("Index");
            }

            foreach (var id in selectedLoaiTTHDMaLoaiTT)
            {
                var loai = await _loaiTTHDRepository.GetByIdAsync(id);
                if (loai != null)
                {
                    if (!string.IsNullOrEmpty(loai.UrlIcon))
                    {
                        var path = Path.Combine("wwwroot", loai.UrlIcon.TrimStart('/'));
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    }
                    await _loaiTTHDRepository.DeleteAsync(id);
                }
            }

            TempData["Message"] = $"Đã xóa {selectedLoaiTTHDMaLoaiTT.Count} loại thanh toán hợp đồng.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool status, string chonTrangThai)
        {
            var loai = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loai == null)
            {
                return Json(new { success = false, message = "Loại thanh toán không tồn tại." });
            }
            loai.TTHienThi = status;
            await _loaiTTHDRepository.UpdateAsync(loai);
            return Json(new { success = true });
        }

        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedLoaiTTHDMaLoaiTT, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedLoaiTTHDMaLoaiTT))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một loại thanh toán." });
            }

            var ids = selectedLoaiTTHDMaLoaiTT.Split(',').Select(int.Parse).ToList();
            var updated = new List<object>();

            foreach (var id in ids)
            {
                var loai = await _loaiTTHDRepository.GetByIdAsync(id);
                if (loai != null)
                {
                    var cu = loai.TTHienThi;
                    loai.TTHienThi = newTrangThai;
                    await _loaiTTHDRepository.UpdateAsync(loai);
                    updated.Add(new { maLoaiTT = id, tenLoaiTT = loai.TenLoaiTT, cu = cu, moi = newTrangThai });
                }
            }

            return Json(new { success = true, message = $"Đã cập nhật {ids.Count} loại thanh toán.", updatedList = updated });
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var savePath = Path.Combine("wwwroot/images/loaitthd", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
            return "/images/loaitthd/" + fileName;
        }
    }
}
