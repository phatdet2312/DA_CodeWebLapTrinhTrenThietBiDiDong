//Areas/Admin/Controller/TTTTvaMucTTController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyTTTTvaMucTT;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TTTTvaMucTTController : Controller
    {
        private readonly ITTTTvaMucTTRepository _ttttvaMucTTRepository;
        // Tạm comment: private readonly ICanHoRepository _canHoRepository; // Sẽ inject ICanHoRepository sau
        // Tạm comment: private readonly ILoaiTTRepository _loaiTTRepository; // Sẽ inject ILoaiTTRepository sau
        public TTTTvaMucTTController(ITTTTvaMucTTRepository ttttvaMucTTRepository
            // Tạm comment: , ICanHoRepository canHoRepository
            // Tạm comment: , ILoaiTTRepository loaiTTRepository
            )
        {
            _ttttvaMucTTRepository = ttttvaMucTTRepository;
            // Tạm comment: _canHoRepository = canHoRepository;
            // Tạm comment: _loaiTTRepository = loaiTTRepository;
        }
        // Hiển thị danh sách thanh toán tối thiểu và mức thanh toán và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi")
        {
            var ttttvaMucTTs = (await _ttttvaMucTTRepository.GetAllAsync()).ToList();
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    ttttvaMucTTs = ttttvaMucTTs.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    ttttvaMucTTs = ttttvaMucTTs.Where(c => c.TTHienThi).ToList();
                    break;
            }
            // Tìm kiếm
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<TTTTvaMucTT>();
                var diemSo = new List<int>();
                foreach (var ttttvaMucTT in ttttvaMucTTs)
                {
                    int diem = TinhSoTuKhop(ttttvaMucTT, tuKhoaArray);
                    if (diem > 0)
                    {
                        ketQuaTimKiem.Add(ttttvaMucTT);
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
                            var tempTtttvaMucTT = ketQuaTimKiem[i];
                            ketQuaTimKiem[i] = ketQuaTimKiem[j];
                            ketQuaTimKiem[j] = tempTtttvaMucTT;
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
                    ViewBag.KetQuaTimKiem = "Không tìm thấy thanh toán tối thiểu và mức thanh toán liên quan.";
                    return View(ttttvaMucTTs.Take(3).ToList());
                }
            }
            return View(ttttvaMucTTs);
        }
        // Tính số từ khớp cho tìm kiếm
        private int TinhSoTuKhop(TTTTvaMucTT ttttvaMucTT, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var ten = (" " + (ttttvaMucTT.Ten?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tuKhoa in tuKhoaArray)
            {
                if (ten.Contains(tuKhoa))
                    soTuKhop += 2;
            }
            return soTuKhop;
        }
        // Gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            var ttttvaMucTTs = (await _ttttvaMucTTRepository.GetAllAsync()).ToList();
            // Lọc theo trạng thái hiển thị
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    ttttvaMucTTs = ttttvaMucTTs.Where(c => !c.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    ttttvaMucTTs = ttttvaMucTTs.Where(c => c.TTHienThi).ToList();
                    break;
            }
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();
            foreach (var ttttvaMucTT in ttttvaMucTTs)
            {
                int diem = TinhSoKyTuKhop(ttttvaMucTT, tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new { maMucTT = ttttvaMucTT.MaMucTT, ten = ttttvaMucTT.Ten });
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
        private int TinhSoKyTuKhop(TTTTvaMucTT ttttvaMucTT, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var ten = ttttvaMucTT.Ten?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (ten.Contains(tu))
                    soKyTuKhop += tu.Length * 2;
            }
            return soKyTuKhop;
        }
        //  Kiểm tra thanh toán tối thiểu và mức thanh toán có căn hộ liên quan không
        
        [HttpPost]
        public async Task<IActionResult> CheckTTTTvaMucTTInCanHo(List<int> selectedTTTTvaMucTTMaMucTT)
        {
            //var allCanHos = await _canHoRepository.GetAllAsync();
            var result = new List<object>();
            foreach (var maMucTT in selectedTTTTvaMucTTMaMucTT)
            {
                var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
               // bool hasCanHo = allCanHos.Any(p => p.MaMucTT == maMucTT);
                result.Add(new { maMucTT = ttttvaMucTT.MaMucTT, ten = ttttvaMucTT.Ten/*, hasCanHo*/ });
            }
            return Json(result);
        }
        

        // Xử lý xóa hoặc ẩn nhiều thanh toán tối thiểu và mức thanh toán
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultiple(List<int> selectedTTTTvaMucTTMaMucTT, bool isDelete = false)
        {
            if (selectedTTTTvaMucTTMaMucTT == null || selectedTTTTvaMucTTMaMucTT.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một thanh toán tối thiểu và mức thanh toán để xử lý.";
                return RedirectToAction("Index");
            }
            // Tạm comment: var allCanHos = await _canHoRepository.GetAllAsync();
            var ttttvaMucTTToDelete = new List<int>();
            var ttttvaMucTTToHide = new List<int>();
            foreach (var maMucTT in selectedTTTTvaMucTTMaMucTT)
            {
                // Tạm comment: bool hasCanHo = allCanHos.Any(p => p.MaMucTT == maMucTT);
                bool hasCanHo = false; // Tạm set false để tránh lỗi, uncomment và thay sau
                if (hasCanHo)
                    ttttvaMucTTToHide.Add(maMucTT);
                else
                    ttttvaMucTTToDelete.Add(maMucTT);
            }
            if (isDelete)
            {
                foreach (var id in ttttvaMucTTToDelete)
                    await _ttttvaMucTTRepository.DeleteAsync(id);
                foreach (var id in ttttvaMucTTToHide)
                {
                    var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(id);
                    if (ttttvaMucTT != null)
                    {
                        ttttvaMucTT.TTHienThi = false;
                        await _ttttvaMucTTRepository.UpdateAsync(ttttvaMucTT);
                    }
                }
                if (ttttvaMucTTToDelete.Count > 0)
                    TempData["Message"] = $"Đã xóa {ttttvaMucTTToDelete.Count} thanh toán tối thiểu và mức thanh toán không có căn hộ.";
                if (ttttvaMucTTToHide.Count > 0)
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {ttttvaMucTTToHide.Count} thanh toán tối thiểu và mức thanh toán có căn hộ.";
            }
            else
            {
                foreach (var id in selectedTTTTvaMucTTMaMucTT)
                {
                    var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(id);
                    if (ttttvaMucTT != null)
                    {
                        ttttvaMucTT.TTHienThi = false;
                        await _ttttvaMucTTRepository.UpdateAsync(ttttvaMucTT);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedTTTTvaMucTTMaMucTT.Count} thanh toán tối thiểu và mức thanh toán.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int maMucTT, bool status)
        {
            var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
            if (ttttvaMucTT == null)
                return Json(new { success = false, message = "Thanh toán tối thiểu và mức thanh toán không tồn tại." });
            ttttvaMucTT.TTHienThi = status;
            await _ttttvaMucTTRepository.UpdateAsync(ttttvaMucTT);
            return Json(new { success = true });
        }
        // Cập nhật trạng thái hiển thị hàng loạt
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedTTTTvaMucTTMaMucTT, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedTTTTvaMucTTMaMucTT))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một thanh toán tối thiểu và mức thanh toán để cập nhật." });
            }
            var danhSachMaMucTT = new List<int>();
            var mangId = selectedTTTTvaMucTTMaMucTT.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maMucTT))
                {
                    danhSachMaMucTT.Add(maMucTT);
                }
            }
            if (danhSachMaMucTT.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách thanh toán tối thiểu và mức thanh toán không hợp lệ." });
            }
            var updatedTTTTvaMucTT = new List<object>();
            for (int i = 0; i < danhSachMaMucTT.Count; i++)
            {
                var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(danhSachMaMucTT[i]);
                if (ttttvaMucTT != null)
                {
                    var trangThaiCu = ttttvaMucTT.TTHienThi;
                    ttttvaMucTT.TTHienThi = newTrangThai;
                    await _ttttvaMucTTRepository.UpdateAsync(ttttvaMucTT);
                    updatedTTTTvaMucTT.Add(new
                    {
                        maMucTT = ttttvaMucTT.MaMucTT,
                        ten = ttttvaMucTT.Ten,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái hiển thị cho {danhSachMaMucTT.Count} thanh toán tối thiểu và mức thanh toán.",
                updatedTTTTvaMucTT = updatedTTTTvaMucTT
            });
        }
        // Hiển thị chi tiết thanh toán tối thiểu và mức thanh toán
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Display(int maMucTT)
        {
            var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
            if (ttttvaMucTT == null)
                return NotFound();
            return View(ttttvaMucTT);
        }
        // Hiển thị form thêm thanh toán tối thiểu và mức thanh toán
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Add()
        {
            return View();
        }
        // Xử lý thêm thanh toán tối thiểu và mức thanh toán
        [HttpPost]
        public async Task<IActionResult> Add(TTTTvaMucTT ttttvaMucTT)
        {
            if (ModelState.IsValid)
            {
                await _ttttvaMucTTRepository.AddAsync(ttttvaMucTT);
                return RedirectToAction(nameof(Index));
            }
            return View(ttttvaMucTT);
        }
        // Hiển thị form sửa thanh toán tối thiểu và mức thanh toán
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int maMucTT)
        {
            var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
            if (ttttvaMucTT == null)
                return NotFound();
            return View(ttttvaMucTT);
        }
        // Xử lý sửa thanh toán tối thiểu và mức thanh toán
        [HttpPost]
        public async Task<IActionResult> Update(int maMucTT, TTTTvaMucTT ttttvaMucTT)
        {
            if (maMucTT != ttttvaMucTT.MaMucTT)
                return NotFound();
            if (ModelState.IsValid)
            {
                await _ttttvaMucTTRepository.UpdateAsync(ttttvaMucTT);
                return RedirectToAction(nameof(Index));
            }
            return View(ttttvaMucTT);
        }
        // Hiển thị form xác nhận xóa thanh toán tối thiểu và mức thanh toán
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int maMucTT)
        {
            var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
            if (ttttvaMucTT == null)
                return NotFound();
            return View(ttttvaMucTT);
        }
        // Xử lý xóa thanh toán tối thiểu và mức thanh toán
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int maMucTT)
        {
            var ttttvaMucTT = await _ttttvaMucTTRepository.GetByIdAsync(maMucTT);
            if (ttttvaMucTT != null)
                await _ttttvaMucTTRepository.DeleteAsync(maMucTT);
            return RedirectToAction(nameof(Index));
        }
        // Tạm comment: Xem chi tiết căn hộ theo thanh toán tối thiểu và mức thanh toán
        /*
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XemChiTietCanHoTheoTTTTvaMucTT(List<int> selectedTTTTvaMucTTMaMucTT)
        {
            if (selectedTTTTvaMucTTMaMucTT == null || selectedTTTTvaMucTTMaMucTT.Count == 0)
            {
                return RedirectToAction("Index");
            }
            var allCanHo = (await _canHoRepository.GetAllAsync()).ToArray();
            string tuKhoaTimKiem = "";
            bool dauTien = true;
            for (int i = 0; i < allCanHo.Length; i++)
            {
                for (int j = 0; j < selectedTTTTvaMucTTMaMucTT.Count; j++)
                {
                    if (allCanHo[i].MaMucTT == selectedTTTTvaMucTTMaMucTT[j])
                    {
                        if (!dauTien)
                        {
                            tuKhoaTimKiem = tuKhoaTimKiem + ",";
                        }
                        tuKhoaTimKiem = tuKhoaTimKiem + allCanHo[i].MaCH.ToString();
                        dauTien = false;
                        break;
                    }
                }
            }
            if (tuKhoaTimKiem == "")
            {
                return RedirectToAction("Index", "CanHo", new { tuKhoaTimKiem = "", chonTrangThai = "tatCa", chonDanhMuc = "" });
            }
            return RedirectToAction("Index", "CanHo", new
            {
                tuKhoaTimKiem = tuKhoaTimKiem + ",",
                chonTrangThai = "tatCa",
                chonDanhMuc = ""
            });
        }
        */
    }
}
