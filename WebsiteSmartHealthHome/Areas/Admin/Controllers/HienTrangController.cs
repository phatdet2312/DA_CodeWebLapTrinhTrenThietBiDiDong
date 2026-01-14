//Areas/Admin/Controller/HienTrangController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyHienTrang;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HienTrangController : Controller
    {
        private readonly IHienTrangRepository _hienTrangRepository;
        // Tạm comment: private readonly ICT_NoiThatRepository _ctNoiThatRepository; // Sẽ inject ICT_NoiThatRepository sau
        public HienTrangController(IHienTrangRepository hienTrangRepository
            // Tạm comment: , ICT_NoiThatRepository ctNoiThatRepository
            )
        {
            _hienTrangRepository = hienTrangRepository;
            // Tạm comment: _ctNoiThatRepository = ctNoiThatRepository;
        }
        // Hiển thị danh sách hiện trạng và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi")
        {
            var hienTrangs = (await _hienTrangRepository.GetAllAsync()).ToList();
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    hienTrangs = hienTrangs.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    hienTrangs = hienTrangs.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Tìm kiếm
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<HienTrang>();
                var diemSo = new List<int>();
                foreach (var hienTrang in hienTrangs)
                {
                    int diem = TinhSoTuKhop(hienTrang, tuKhoaArray);
                    if (diem > 0)
                    {
                        ketQuaTimKiem.Add(hienTrang);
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
                            var tempHienTrang = ketQuaTimKiem[i];
                            ketQuaTimKiem[i] = ketQuaTimKiem[j];
                            ketQuaTimKiem[j] = tempHienTrang;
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
                    ViewBag.KetQuaTimKiem = "Không tìm thấy hiện trạng liên quan.";
                    return View(hienTrangs.Take(3).ToList());
                }
            }
            return View(hienTrangs);
        }
        // Tính số từ khớp cho tìm kiếm
        private int TinhSoTuKhop(HienTrang hienTrang, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenHienTrang = (" " + (hienTrang.TenHienTrang?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenHienTrang.Contains(tuKhoa))
                    soTuKhop += 2;
            }
            return soTuKhop;
        }
        // Gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            var hienTrangs = (await _hienTrangRepository.GetAllAsync()).ToList();
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    hienTrangs = hienTrangs.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    hienTrangs = hienTrangs.Where(c => c.TTHienThi).ToList();
                    break;
            }
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();
            foreach (var hienTrang in hienTrangs)
            {
                int diem = TinhSoKyTuKhop(hienTrang, tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new { maHienTrang = hienTrang.MaHienTrang, tenHienTrang = hienTrang.TenHienTrang });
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
        private int TinhSoKyTuKhop(HienTrang hienTrang, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenHienTrang = hienTrang.TenHienTrang?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (tenHienTrang.Contains(tu))
                    soKyTuKhop += tu.Length * 2;
            }
            return soKyTuKhop;
        }
        //  Kiểm tra hiện trạng có chi tiết nội thất liên quan không

        [HttpPost]
        public async Task<IActionResult> CheckHienTrangInCTNoiThat(List<int> selectedHienTrangMaHienTrang)
        {
           // var allCTNoiThats = await _ctNoiThatRepository.GetAllAsync();
            var result = new List<object>();
            foreach (var maHienTrang in selectedHienTrangMaHienTrang)
            {
                var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
             //   bool hasCTNoiThat = allCTNoiThats.Any(p => p.MaHienTrang == maHienTrang);
                result.Add(new { maHienTrang = hienTrang.MaHienTrang, tenHienTrang = hienTrang.TenHienTrang/*, hasCTNoiThat */});
            }
            return Json(result);
        }
        
        // Xử lý xóa hoặc ẩn nhiều hiện trạng
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultiple(List<int> selectedHienTrangMaHienTrang, bool isDelete = false)
        {
            if (selectedHienTrangMaHienTrang == null || selectedHienTrangMaHienTrang.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một hiện trạng để xử lý.";
                return RedirectToAction("Index");
            }
            // Tạm comment: var allCTNoiThats = await _ctNoiThatRepository.GetAllAsync();
            var hienTrangToDelete = new List<int>();
            var hienTrangToHide = new List<int>();
            foreach (var maHienTrang in selectedHienTrangMaHienTrang)
            {
                // Tạm comment: bool hasCTNoiThat = allCTNoiThats.Any(p => p.MaHienTrang == maHienTrang);
                bool hasCTNoiThat = false; // Tạm set false để tránh lỗi, uncomment và thay sau
                if (hasCTNoiThat)
                    hienTrangToHide.Add(maHienTrang);
                else
                    hienTrangToDelete.Add(maHienTrang);
            }
            if (isDelete)
            {
                foreach (var id in hienTrangToDelete)
                    await _hienTrangRepository.DeleteAsync(id);
                foreach (var id in hienTrangToHide)
                {
                    var hienTrang = await _hienTrangRepository.GetByIdAsync(id);
                    if (hienTrang != null)
                    {
                        hienTrang.TTHienThi = false;
                        await _hienTrangRepository.UpdateAsync(hienTrang);
                    }
                }
                if (hienTrangToDelete.Count > 0)
                    TempData["Message"] = $"Đã xóa {hienTrangToDelete.Count} hiện trạng không có chi tiết nội thất.";
                if (hienTrangToHide.Count > 0)
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {hienTrangToHide.Count} hiện trạng có chi tiết nội thất.";
            }
            else
            {
                foreach (var id in selectedHienTrangMaHienTrang)
                {
                    var hienTrang = await _hienTrangRepository.GetByIdAsync(id);
                    if (hienTrang != null)
                    {
                        hienTrang.TTHienThi = false;
                        await _hienTrangRepository.UpdateAsync(hienTrang);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedHienTrangMaHienTrang.Count} hiện trạng.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int maHienTrang, bool status)
        {
            var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
            if (hienTrang == null)
                return Json(new { success = false, message = "Hiện trạng không tồn tại." });
            hienTrang.TTHienThi = status;
            await _hienTrangRepository.UpdateAsync(hienTrang);
            return Json(new { success = true });
        }
        // Cập nhật trạng thái hiển thị hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedHienTrangMaHienTrang, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedHienTrangMaHienTrang))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một hiện trạng để cập nhật." });
            }
            var danhSachMaHienTrang = new List<int>();
            var mangId = selectedHienTrangMaHienTrang.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maHienTrang))
                {
                    danhSachMaHienTrang.Add(maHienTrang);
                }
            }
            if (danhSachMaHienTrang.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách hiện trạng không hợp lệ." });
            }
            var updatedHienTrang = new List<object>();
            for (int i = 0; i < danhSachMaHienTrang.Count; i++)
            {
                var hienTrang = await _hienTrangRepository.GetByIdAsync(danhSachMaHienTrang[i]);
                if (hienTrang != null)
                {
                    var trangThaiCu = hienTrang.TTHienThi;
                    hienTrang.TTHienThi = newTrangThai;
                    await _hienTrangRepository.UpdateAsync(hienTrang);
                    updatedHienTrang.Add(new
                    {
                        maHienTrang = hienTrang.MaHienTrang,
                        tenHienTrang = hienTrang.TenHienTrang,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái hiển thị cho {danhSachMaHienTrang.Count} hiện trạng.",
                updatedHienTrang = updatedHienTrang
            });
        }
        // Hiển thị chi tiết hiện trạng
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Display(int maHienTrang)
        {
            var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
            if (hienTrang == null)
                return NotFound();
            return View(hienTrang);
        }
        // Hiển thị form thêm hiện trạng
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }
        // Xử lý thêm hiện trạng
        [HttpPost]
        public async Task<IActionResult> Add(HienTrang hienTrang)
        {
            if (ModelState.IsValid)
            {
                await _hienTrangRepository.AddAsync(hienTrang);
                return RedirectToAction(nameof(Index));
            }
            return View(hienTrang);
        }
        // Hiển thị form sửa hiện trạng
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int maHienTrang)
        {
            var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
            if (hienTrang == null)
                return NotFound();
            return View(hienTrang);
        }
        // Xử lý sửa hiện trạng
        [HttpPost]
        public async Task<IActionResult> Update(int maHienTrang, HienTrang hienTrang)
        {
            if (maHienTrang != hienTrang.MaHienTrang)
                return NotFound();
            if (ModelState.IsValid)
            {
                await _hienTrangRepository.UpdateAsync(hienTrang);
                return RedirectToAction(nameof(Index));
            }
            return View(hienTrang);
        }
        // Hiển thị form xác nhận xóa hiện trạng
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int maHienTrang)
        {
            var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
            if (hienTrang == null)
                return NotFound();
            return View(hienTrang);
        }
        // Xử lý xóa hiện trạng
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int maHienTrang)
        {
            var hienTrang = await _hienTrangRepository.GetByIdAsync(maHienTrang);
            if (hienTrang != null)
                await _hienTrangRepository.DeleteAsync(maHienTrang);
            return RedirectToAction(nameof(Index));
        }
        // Tạm comment: Xem chi tiết chi tiết nội thất theo hiện trạng
        /*
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XemChiTietCTNoiThatTheoHienTrang(List<int> selectedHienTrangMaHienTrang)
        {
            if (selectedHienTrangMaHienTrang == null || selectedHienTrangMaHienTrang.Count == 0)
            {
                return RedirectToAction("Index");
            }
            var allCTNoiThat = (await _ctNoiThatRepository.GetAllAsync()).ToArray();
            string tuKhoaTimKiem = "";
            bool dauTien = true;
            for (int i = 0; i < allCTNoiThat.Length; i++)
            {
                for (int j = 0; j < selectedHienTrangMaHienTrang.Count; j++)
                {
                    if (allCTNoiThat[i].MaHienTrang == selectedHienTrangMaHienTrang[j])
                    {
                        if (!dauTien)
                        {
                            tuKhoaTimKiem = tuKhoaTimKiem + ",";
                        }
                        tuKhoaTimKiem = tuKhoaTimKiem + allCTNoiThat[i].MaCTNT.ToString();
                        dauTien = false;
                        break;
                    }
                }
            }
            if (tuKhoaTimKiem == "")
            {
                return RedirectToAction("Index", "CT_NoiThat", new { tuKhoaTimKiem = "", chonTrangThai = "tatCa", chonDanhMuc = "" });
            }
            return RedirectToAction("Index", "CT_NoiThat", new
            {
                tuKhoaTimKiem = tuKhoaTimKiem + ",",
                chonTrangThai = "tatCa",
                chonDanhMuc = ""
            });
        }
        */
    }
}
