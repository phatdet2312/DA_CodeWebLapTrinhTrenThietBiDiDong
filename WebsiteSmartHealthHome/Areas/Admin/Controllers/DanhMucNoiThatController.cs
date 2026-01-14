//Areas/Admin/Controller/DanhMucNoiThatController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.QuanLyNoiThat;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhMucNoiThatController : Controller
    {
        private readonly IDanhMucNoiThatRepository _danhmucNoiThatRepository;
        // Tạm comment: private readonly ISanPhamRepository _noiThatRepository; // Sẽ inject INoiThatRepository sau
        public DanhMucNoiThatController(IDanhMucNoiThatRepository danhmucNoiThatRepository
            // Tạm comment: , ISanPhamRepository noiThatRepository
            )
        {
            _danhmucNoiThatRepository = danhmucNoiThatRepository;
            // Tạm comment: _noiThatRepository = noiThatRepository;
        }
        // Hiển thị danh sách danh mục nội thất và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string chonDeXuat = "tatCaDeXuat")
        {
            var danhmucNoiThats = (await _danhmucNoiThatRepository.GetAllAsync()).ToList();
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["chonDeXuat"] = chonDeXuat;
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    danhmucNoiThats = danhmucNoiThats.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    danhmucNoiThats = danhmucNoiThats.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Lọc theo trạng thái đề xuất
            switch (chonDeXuat)
            {
                case "tatCaDeXuat":
                    break;
                case "tatDeXuat":
                    danhmucNoiThats = danhmucNoiThats.Where(c => !c.TTDeXuat).ToList();
                    break;
                case "batDeXuat":
                    danhmucNoiThats = danhmucNoiThats.Where(c => c.TTDeXuat).ToList();
                    break;
            }
            // Tìm kiếm
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<DanhMucNoiThat>();
                var diemSo = new List<int>();
                foreach (var danhmucNoiThat in danhmucNoiThats)
                {
                    int diem = TinhSoTuKhop(danhmucNoiThat, tuKhoaArray);
                    if (diem > 0)
                    {
                        ketQuaTimKiem.Add(danhmucNoiThat);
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
                            var tempDanhMuc = ketQuaTimKiem[i];
                            ketQuaTimKiem[i] = ketQuaTimKiem[j];
                            ketQuaTimKiem[j] = tempDanhMuc;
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
                    ViewBag.KetQuaTimKiem = "Không tìm thấy danh mục nội thất liên quan.";
                    return View(danhmucNoiThats.Take(3).ToList());
                }
            }
            return View(danhmucNoiThats);
        }
        // Tính số từ khớp cho tìm kiếm
        private int TinhSoTuKhop(DanhMucNoiThat danhmucNoiThat, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenDanhMuc = (" " + (danhmucNoiThat.TenDMNT?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenDanhMuc.Contains(tuKhoa))
                    soTuKhop += 2;
            }
            return soTuKhop;
        }
        // Gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "", string chonDeXuat = "")
        {
            var danhmucNoiThats = (await _danhmucNoiThatRepository.GetAllAsync()).ToList();
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    danhmucNoiThats = danhmucNoiThats.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    danhmucNoiThats = danhmucNoiThats.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Lọc theo trạng thái đề xuất
            switch (chonDeXuat)
            {
                case "tatCaDeXuat":
                    break;
                case "tatDeXuat":
                    danhmucNoiThats = danhmucNoiThats.Where(c => !c.TTDeXuat).ToList();
                    break;
                case "batDeXuat":
                    danhmucNoiThats = danhmucNoiThats.Where(c => c.TTDeXuat).ToList();
                    break;
            }
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();
            foreach (var danhmucNoiThat in danhmucNoiThats)
            {
                int diem = TinhSoKyTuKhop(danhmucNoiThat, tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new { maDMNT = danhmucNoiThat.MaDMNT, tenDMNT = danhmucNoiThat.TenDMNT });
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
        private int TinhSoKyTuKhop(DanhMucNoiThat danhmucNoiThat, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenDanhMuc = danhmucNoiThat.TenDMNT?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (tenDanhMuc.Contains(tu))
                    soKyTuKhop += tu.Length * 2;
            }
            return soKyTuKhop;
        }
        // Tạm comment: Kiểm tra danh mục nội thất có nội thất liên quan không
        
        [HttpPost]
        public async Task<IActionResult> CheckDanhMucInNoiThat(List<int> selectedDanhMucMaDMNT)
        {
           // var allNoiThats = await _noiThatRepository.GetAllAsync();
            var result = new List<object>();
            foreach (var maDMNT in selectedDanhMucMaDMNT)
            {
                var danhmucNoiThat = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
               // bool hasNoiThat = allNoiThats.Any(p => p.MaDMNT == maDMNT);
                result.Add(new { maDMNT = danhmucNoiThat.MaDMNT, tenDMNT = danhmucNoiThat.TenDMNT/*, hasNoiThat */});
            }
            return Json(result);
        }
        
        // Xử lý xóa hoặc ẩn nhiều danh mục nội thất
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultiple(List<int> selectedDanhMucMaDMNT, bool isDelete = false)
        {
            if (selectedDanhMucMaDMNT == null || selectedDanhMucMaDMNT.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một danh mục nội thất để xử lý.";
                return RedirectToAction("Index");
            }
            // Tạm comment: var allNoiThats = await _noiThatRepository.GetAllAsync();
            var danhmucToDelete = new List<int>();
            var danhmucToHide = new List<int>();
            foreach (var maDMNT in selectedDanhMucMaDMNT)
            {
                // Tạm comment: bool hasNoiThat = allNoiThats.Any(p => p.MaDMNT == maDMNT);
                bool hasNoiThat = false; // Tạm set false để tránh lỗi, uncomment và thay sau
                if (hasNoiThat)
                    danhmucToHide.Add(maDMNT);
                else
                    danhmucToDelete.Add(maDMNT);
            }
            if (isDelete)
            {
                foreach (var id in danhmucToDelete)
                    await _danhmucNoiThatRepository.DeleteAsync(id);
                foreach (var id in danhmucToHide)
                {
                    var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(id);
                    if (danhmuc != null)
                    {
                        danhmuc.TTHienThi = false;
                        await _danhmucNoiThatRepository.UpdateAsync(danhmuc);
                    }
                }
                if (danhmucToDelete.Count > 0)
                    TempData["Message"] = $"Đã xóa {danhmucToDelete.Count} danh mục nội thất không có nội thất.";
                if (danhmucToHide.Count > 0)
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {danhmucToHide.Count} danh mục nội thất có nội thất.";
            }
            else
            {
                foreach (var id in selectedDanhMucMaDMNT)
                {
                    var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(id);
                    if (danhmuc != null)
                    {
                        danhmuc.TTHienThi = false;
                        await _danhmucNoiThatRepository.UpdateAsync(danhmuc);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedDanhMucMaDMNT.Count} danh mục nội thất.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int maDMNT, bool status)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc == null)
                return Json(new { success = false, message = "Danh mục nội thất không tồn tại." });
            danhmuc.TTHienThi = status;
            await _danhmucNoiThatRepository.UpdateAsync(danhmuc);
            return Json(new { success = true });
        }
        // Thay đổi trạng thái đề xuất
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDeXuat(int maDMNT, bool status)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc == null)
                return Json(new { success = false, message = "Danh mục nội thất không tồn tại." });
            danhmuc.TTDeXuat = status;
            await _danhmucNoiThatRepository.UpdateAsync(danhmuc);
            return Json(new { success = true });
        }
        // Cập nhật trạng thái hiển thị hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedDanhMucMaDMNT, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedDanhMucMaDMNT))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một danh mục nội thất để cập nhật." });
            }
            var danhSachMaDMNT = new List<int>();
            var mangId = selectedDanhMucMaDMNT.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maDMNT))
                {
                    danhSachMaDMNT.Add(maDMNT);
                }
            }
            if (danhSachMaDMNT.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách danh mục nội thất không hợp lệ." });
            }
            var updatedDanhMuc = new List<object>();
            for (int i = 0; i < danhSachMaDMNT.Count; i++)
            {
                var danhMuc = await _danhmucNoiThatRepository.GetByIdAsync(danhSachMaDMNT[i]);
                if (danhMuc != null)
                {
                    var trangThaiCu = danhMuc.TTHienThi;
                    danhMuc.TTHienThi = newTrangThai;
                    await _danhmucNoiThatRepository.UpdateAsync(danhMuc);
                    updatedDanhMuc.Add(new
                    {
                        maDMNT = danhMuc.MaDMNT,
                        tenDMNT = danhMuc.TenDMNT,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái hiển thị cho {danhSachMaDMNT.Count} danh mục nội thất.",
                updatedDanhMuc = updatedDanhMuc
            });
        }
        // Cập nhật trạng thái đề xuất hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThaiDeXuat(string selectedDanhMucMaDMNT, bool newTrangThaiDeXuat)
        {
            if (string.IsNullOrEmpty(selectedDanhMucMaDMNT))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một danh mục nội thất để cập nhật." });
            }
            var danhSachMaDMNT = new List<int>();
            var mangId = selectedDanhMucMaDMNT.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maDMNT))
                {
                    danhSachMaDMNT.Add(maDMNT);
                }
            }
            if (danhSachMaDMNT.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách danh mục nội thất không hợp lệ." });
            }
            var updatedDanhMuc = new List<object>();
            for (int i = 0; i < danhSachMaDMNT.Count; i++)
            {
                var danhMuc = await _danhmucNoiThatRepository.GetByIdAsync(danhSachMaDMNT[i]);
                if (danhMuc != null)
                {
                    var trangThaiDeXuatCu = danhMuc.TTDeXuat;
                    danhMuc.TTDeXuat = newTrangThaiDeXuat;
                    await _danhmucNoiThatRepository.UpdateAsync(danhMuc);
                    updatedDanhMuc.Add(new
                    {
                        maDMNT = danhMuc.MaDMNT,
                        tenDMNT = danhMuc.TenDMNT,
                        trangThaiDeXuatCu = trangThaiDeXuatCu ? "Bật" : "Tắt",
                        trangThaiDeXuatMoi = newTrangThaiDeXuat ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái đề xuất cho {danhSachMaDMNT.Count} danh mục nội thất.",
                updatedDanhMuc = updatedDanhMuc
            });
        }
        // Hiển thị chi tiết danh mục nội thất
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Display(int maDMNT)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc == null)
                return NotFound();
            return View(danhmuc);
        }
        // Hiển thị form thêm danh mục nội thất
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }
        // Xử lý thêm danh mục nội thất
        [HttpPost]
        public async Task<IActionResult> Add(DanhMucNoiThat danhmucNoiThat)
        {
            if (ModelState.IsValid)
            {
                await _danhmucNoiThatRepository.AddAsync(danhmucNoiThat);
                return RedirectToAction(nameof(Index));
            }
            return View(danhmucNoiThat);
        }
        // Hiển thị form sửa danh mục nội thất
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int maDMNT)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc == null)
                return NotFound();
            return View(danhmuc);
        }
        // Xử lý sửa danh mục nội thất
        [HttpPost]
        public async Task<IActionResult> Update(int maDMNT, DanhMucNoiThat danhmucNoiThat)
        {
            if (maDMNT != danhmucNoiThat.MaDMNT)
                return NotFound();
            if (ModelState.IsValid)
            {
                await _danhmucNoiThatRepository.UpdateAsync(danhmucNoiThat);
                return RedirectToAction(nameof(Index));
            }
            return View(danhmucNoiThat);
        }
        // Hiển thị form xác nhận xóa danh mục nội thất
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int maDMNT)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc == null)
                return NotFound();
            return View(danhmuc);
        }
        // Xử lý xóa danh mục nội thất
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int maDMNT)
        {
            var danhmuc = await _danhmucNoiThatRepository.GetByIdAsync(maDMNT);
            if (danhmuc != null)
                await _danhmucNoiThatRepository.DeleteAsync(maDMNT);
            return RedirectToAction(nameof(Index));
        }
        // Tạm comment: Xem chi tiết nội thất theo danh mục nội thất
        /*
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XemChiTietNoiThatTheoDanhMuc(List<int> selectedDanhMucMaDMNT)
        {
            if (selectedDanhMucMaDMNT == null || selectedDanhMucMaDMNT.Count == 0)
            {
                return RedirectToAction("Index");
            }
            var allNoiThat = (await _noiThatRepository.GetAllAsync()).ToArray();
            string tuKhoaTimKiem = "";
            bool dauTien = true;
            for (int i = 0; i < allNoiThat.Length; i++)
            {
                for (int j = 0; j < selectedDanhMucMaDMNT.Count; j++)
                {
                    if (allNoiThat[i].MaDMNT == selectedDanhMucMaDMNT[j])
                    {
                        if (!dauTien)
                        {
                            tuKhoaTimKiem = tuKhoaTimKiem + ",";
                        }
                        tuKhoaTimKiem = tuKhoaTimKiem + allNoiThat[i].MaNT.ToString();
                        dauTien = false;
                        break;
                    }
                }
            }
            if (tuKhoaTimKiem == "")
            {
                return RedirectToAction("Index", "NoiThat", new { tuKhoaTimKiem = "", chonTrangThai = "tatCa", chonDanhMuc = "" });
            }
            return RedirectToAction("Index", "NoiThat", new
            {
                tuKhoaTimKiem = tuKhoaTimKiem + ",",
                chonTrangThai = "tatCa",
                chonDanhMuc = ""
            });
        }
        */
    }
}
