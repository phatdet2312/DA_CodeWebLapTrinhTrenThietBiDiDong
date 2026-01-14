//Areas/Admin/Controller/ToaNhaController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllersc
{
    [Area("Admin")]
    public class ToaNhaController : Controller
    {
        private readonly IToaNhaRepository _toaNhaRepository;
        private readonly ITangRepository _tangRepository; // Sẽ inject ITangRepository sau
        public ToaNhaController(IToaNhaRepository toaNhaRepository,
            ITangRepository tangRepository
            )
        {
            _toaNhaRepository = toaNhaRepository;
            _tangRepository = tangRepository;
        }
        // Hiển thị danh sách tòa nhà và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string chonDeXuat = "tatCaDeXuat")
        {
            var toaNhas = (await _toaNhaRepository.GetAllAsync()).ToList();
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["chonDeXuat"] = chonDeXuat;
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    toaNhas = toaNhas.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    toaNhas = toaNhas.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Lọc theo trạng thái đề xuất
            switch (chonDeXuat)
            {
                case "tatCaDeXuat":
                    break;
                case "tatDeXuat":
                    toaNhas = toaNhas.Where(c => !c.TTDeXuat).ToList();
                    break;
                case "batDeXuat":
                    toaNhas = toaNhas.Where(c => c.TTDeXuat).ToList();
                    break;
            }
            // Tìm kiếm
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<ToaNha>();
                var diemSo = new List<int>();
                foreach (var toaNha in toaNhas)
                {
                    int diem = TinhSoTuKhop(toaNha, tuKhoaArray);
                    if (diem > 0)
                    {
                        ketQuaTimKiem.Add(toaNha);
                        diemSo.Add(diem);
                    }
                }
                // Sắp xếp theo điểm giảm dần
                for (int i = 0; i < ketQuaTimKiem.Count - 1; i++)
                {
                    for (int j = i + 1; j < ketQuaTimKiem.Count; j++)
                    {
                        if (diemSo[i] < diemSo[j])
                        {
                            var tempToaNha = ketQuaTimKiem[i];
                            ketQuaTimKiem[i] = ketQuaTimKiem[j];
                            ketQuaTimKiem[j] = tempToaNha;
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
                    ViewBag.KetQuaTimKiem = "Không tìm thấy tòa nhà liên quan.";
                    return View(toaNhas.Take(3).ToList());
                }
            }
            return View(toaNhas);
        }
        // Tính số từ khớp cho tìm kiếm
        private int TinhSoTuKhop(ToaNha toaNha, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenToaNha = (" " + (toaNha.TenToaNha?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenToaNha.Contains(tuKhoa))
                    soTuKhop += 2;
            }
            return soTuKhop;
        }
        // Gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "", string chonDeXuat = "")
        {
            var toaNhas = (await _toaNhaRepository.GetAllAsync()).ToList();
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    toaNhas = toaNhas.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    toaNhas = toaNhas.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Lọc theo trạng thái đề xuất
            switch (chonDeXuat)
            {
                case "tatCaDeXuat":
                    break;
                case "tatDeXuat":
                    toaNhas = toaNhas.Where(c => !c.TTDeXuat).ToList();
                    break;
                case "batDeXuat":
                    toaNhas = toaNhas.Where(c => c.TTDeXuat).ToList();
                    break;
            }
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();
            foreach (var toaNha in toaNhas)
            {
                int diem = TinhSoKyTuKhop(toaNha, tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new { maToaNha = toaNha.MaToaNha, tenToaNha = toaNha.TenToaNha });
                    diemSo.Add(diem);
                }
            }
            for (int i = 0; i < goiY.Count - 1; i++)
            {
                for (int j = i + 1; j < goiY.Count; j++)
                {
                    if (diemSo[i] < diemSo[j])
                    {
                        var tempGoiY = goiY[i];
                        goiY[i] = goiY[j];
                        goiY[j] = tempGoiY;
                        var tempDiem = diemSo[i];
                        diemSo[i] = diemSo[j];
                        diemSo[j] = tempDiem;
                    }
                }
            }
            return Json(goiY.Take(3));
        }
        // Tính số ký tự khớp cho gợi ý
        private int TinhSoKyTuKhop(ToaNha toaNha, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenToaNha = toaNha.TenToaNha?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (tenToaNha.Contains(tu))
                    soKyTuKhop += tu.Length * 2;
            }
            return soKyTuKhop;
        }
        //Kiểm tra tòa nhà có tầng liên quan không
        
        [HttpPost]
        public async Task<IActionResult> CheckToaNhaInTang(List<int> selectedToaNhaMaToaNha)
        {
           var allTangs = await _tangRepository.GetAllAsync();
            var result = new List<object>();
            foreach (var maToaNha in selectedToaNhaMaToaNha)
            {
                var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
                bool hasTang = allTangs.Any(p => p.MaToaNha == maToaNha);
                result.Add(new { maToaNha = toaNha.MaToaNha, tenToaNha = toaNha.TenToaNha, hasTang });
            }
            return Json(result);
        }
        
        // Xử lý xóa hoặc ẩn nhiều tòa nhà
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultiple(List<int> selectedToaNhaMaToaNha, bool isDelete = false)
        {
            if (selectedToaNhaMaToaNha == null || selectedToaNhaMaToaNha.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một tòa nhà để xử lý.";
                return RedirectToAction("Index");
            }
            var allTangs = await _tangRepository.GetAllAsync();
            var toaNhaToDelete = new List<int>();
            var toaNhaToHide = new List<int>();
            foreach (var maToaNha in selectedToaNhaMaToaNha)
            {
                bool hasTang = allTangs.Any(p => p.MaToaNha == maToaNha);
               
                if (hasTang)
                    toaNhaToHide.Add(maToaNha);
                else
                    toaNhaToDelete.Add(maToaNha);
            }
            if (isDelete)
            {
                foreach (var id in toaNhaToDelete)
                    await _toaNhaRepository.DeleteAsync(id);
                foreach (var id in toaNhaToHide)
                {
                    var toaNha = await _toaNhaRepository.GetByIdAsync(id);
                    if (toaNha != null)
                    {
                        toaNha.TTHienThi = false;
                        await _toaNhaRepository.UpdateAsync(toaNha);
                    }
                }
                if (toaNhaToDelete.Count > 0)
                    TempData["Message"] = $"Đã xóa {toaNhaToDelete.Count} tòa nhà không có tầng.";
                if (toaNhaToHide.Count > 0)
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {toaNhaToHide.Count} tòa nhà có tầng.";
            }
            else
            {
                foreach (var id in selectedToaNhaMaToaNha)
                {
                    var toaNha = await _toaNhaRepository.GetByIdAsync(id);
                    if (toaNha != null)
                    {
                        toaNha.TTHienThi = false;
                        await _toaNhaRepository.UpdateAsync(toaNha);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedToaNhaMaToaNha.Count} tòa nhà.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int maToaNha, bool status)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha == null)
                return Json(new { success = false, message = "Tòa nhà không tồn tại." });
            toaNha.TTHienThi = status;
            await _toaNhaRepository.UpdateAsync(toaNha);
            return Json(new { success = true });
        }
        // Thay đổi trạng thái đề xuất
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDeXuat(int maToaNha, bool status)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha == null)
                return Json(new { success = false, message = "Tòa nhà không tồn tại." });
            toaNha.TTDeXuat = status;
            await _toaNhaRepository.UpdateAsync(toaNha);
            return Json(new { success = true });
        }
        // Cập nhật trạng thái hiển thị hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedToaNhaMaToaNha, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedToaNhaMaToaNha))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một tòa nhà để cập nhật." });
            }
            var danhSachMaToaNha = new List<int>();
            var mangId = selectedToaNhaMaToaNha.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maToaNha))
                {
                    danhSachMaToaNha.Add(maToaNha);
                }
            }
            if (danhSachMaToaNha.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách tòa nhà không hợp lệ." });
            }
            var updatedToaNha = new List<object>();
            for (int i = 0; i < danhSachMaToaNha.Count; i++)
            {
                var toaNha = await _toaNhaRepository.GetByIdAsync(danhSachMaToaNha[i]);
                if (toaNha != null)
                {
                    var trangThaiCu = toaNha.TTHienThi;
                    toaNha.TTHienThi = newTrangThai;
                    await _toaNhaRepository.UpdateAsync(toaNha);
                    updatedToaNha.Add(new
                    {
                        maToaNha = toaNha.MaToaNha,
                        tenToaNha = toaNha.TenToaNha,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái hiển thị cho {danhSachMaToaNha.Count} tòa nhà.",
                updatedToaNha = updatedToaNha
            });
        }
        // Cập nhật trạng thái đề xuất hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThaiDeXuat(string selectedToaNhaMaToaNha, bool newTrangThaiDeXuat)
        {
            if (string.IsNullOrEmpty(selectedToaNhaMaToaNha))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một tòa nhà để cập nhật." });
            }
            var danhSachMaToaNha = new List<int>();
            var mangId = selectedToaNhaMaToaNha.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maToaNha))
                {
                    danhSachMaToaNha.Add(maToaNha);
                }
            }
            if (danhSachMaToaNha.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách tòa nhà không hợp lệ." });
            }
            var updatedToaNha = new List<object>();
            for (int i = 0; i < danhSachMaToaNha.Count; i++)
            {
                var toaNha = await _toaNhaRepository.GetByIdAsync(danhSachMaToaNha[i]);
                if (toaNha != null)
                {
                    var trangThaiDeXuatCu = toaNha.TTDeXuat;
                    toaNha.TTDeXuat = newTrangThaiDeXuat;
                    await _toaNhaRepository.UpdateAsync(toaNha);
                    updatedToaNha.Add(new
                    {
                        maToaNha = toaNha.MaToaNha,
                        tenToaNha = toaNha.TenToaNha,
                        trangThaiDeXuatCu = trangThaiDeXuatCu ? "Bật" : "Tắt",
                        trangThaiDeXuatMoi = newTrangThaiDeXuat ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái đề xuất cho {danhSachMaToaNha.Count} tòa nhà.",
                updatedToaNha = updatedToaNha
            });
        }
        // Hiển thị chi tiết tòa nhà
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Display(int maToaNha)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha == null)
                return NotFound();
            return View(toaNha);
        }
        // Hiển thị form thêm tòa nhà
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }
        // Xử lý thêm tòa nhà
        [HttpPost]
        public async Task<IActionResult> Add(ToaNha toaNha)
        {
            if (ModelState.IsValid)
            {
                await _toaNhaRepository.AddAsync(toaNha);
                return RedirectToAction(nameof(Index));
            }
            return View(toaNha);
        }
        // Hiển thị form sửa tòa nhà
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int maToaNha)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha == null)
                return NotFound();
            return View(toaNha);
        }
        // Xử lý sửa tòa nhà
        [HttpPost]
        public async Task<IActionResult> Update(int maToaNha, ToaNha toaNha)
        {
            if (maToaNha != toaNha.MaToaNha)
                return NotFound();
            if (ModelState.IsValid)
            {
                await _toaNhaRepository.UpdateAsync(toaNha);
                return RedirectToAction(nameof(Index));
            }
            return View(toaNha);
        }
        // Hiển thị form xác nhận xóa tòa nhà
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int maToaNha)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha == null)
                return NotFound();
            return View(toaNha);
        }
        // Xử lý xóa tòa nhà
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int maToaNha)
        {
            var toaNha = await _toaNhaRepository.GetByIdAsync(maToaNha);
            if (toaNha != null)
                await _toaNhaRepository.DeleteAsync(maToaNha);
            return RedirectToAction(nameof(Index));
        }
        //  Xem chi tiết tầng theo tòa nhà
        
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XemChiTietTangTheoToaNha(List<int> selectedToaNhaMaToaNha)
        {
            if (selectedToaNhaMaToaNha == null || selectedToaNhaMaToaNha.Count == 0)
            {
                return RedirectToAction("Index");
            }
            var allTang = (await _tangRepository.GetAllAsync()).ToArray();
            string tuKhoaTimKiem = "";
            bool dauTien = true;
            for (int i = 0; i < allTang.Length; i++)
            {
                for (int j = 0; j < selectedToaNhaMaToaNha.Count; j++)
                {
                    if (allTang[i].MaToaNha == selectedToaNhaMaToaNha[j])
                    {
                        if (!dauTien)
                        {
                            tuKhoaTimKiem = tuKhoaTimKiem + ",";
                        }
                        tuKhoaTimKiem = tuKhoaTimKiem + allTang[i].MaTang.ToString();
                        dauTien = false;
                        break;
                    }
                }
            }
            if (tuKhoaTimKiem == "")
            {
                return RedirectToAction("Index", "Tang", new { tuKhoaTimKiem = "", chonTrangThai = "tatCa", chonDanhMuc = "" });
            }
            return RedirectToAction("Index", "Tang", new
            {
                tuKhoaTimKiem = tuKhoaTimKiem + ",",
                chonTrangThai = "tatCa",
                chonDanhMuc = ""
            });
        }
        
    }
}
