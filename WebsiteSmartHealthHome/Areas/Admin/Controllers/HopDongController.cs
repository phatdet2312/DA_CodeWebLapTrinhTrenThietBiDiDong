//Areas/Admin/Controller/HopDongController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HopDongController : Controller
    {
        private readonly IHopDongRepository _hopDongRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly ILoaiHopDongRepository _loaiHopDongRepository;
        private readonly IVaiTroHDRepository _vaiTroHDRepository;
        private readonly IDSA_HopDongRepository _dsaHopDongRepository;
        private readonly ApplicationDbContext _context;

        public HopDongController(
            IHopDongRepository hopDongRepository,
            IKhachHangRepository khachHangRepository,
            ICanHoRepository canHoRepository,
            ILoaiHopDongRepository loaiHopDongRepository,
            IVaiTroHDRepository vaiTroHDRepository,
            IDSA_HopDongRepository dsaHopDongRepository,
            ApplicationDbContext context)
        {
            _hopDongRepository = hopDongRepository;
            _khachHangRepository = khachHangRepository;
            _canHoRepository = canHoRepository;
            _loaiHopDongRepository = loaiHopDongRepository;
            _vaiTroHDRepository = vaiTroHDRepository;
            _dsaHopDongRepository = dsaHopDongRepository;
            _context = context;
        }

        // Hiển thị danh sách hợp đồng và xử lý tìm kiếm
        // Hiển thị danh sách hợp đồng và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Index(int? maCanHo, string tuKhoaTimKiem = "", string chonTrangThai = "tatCa",
                                               string chonLoaiHD = "", string chonVaiTroHD = "",
                                               string sapXepNgayLap = "macDinh", string sapXepNgayXuLy = "macDinh")
        {
            // Lấy tất cả hợp đồng từ database và chuyển thành List để dùng chỉ số
            var hopDongs = (await _hopDongRepository.GetAllAsync()).ToList();
            // Nếu có maCanHo → chỉ lấy hợp đồng của căn hộ đó
            if (maCanHo.HasValue)
            {
                hopDongs = hopDongs.Where(hd => hd.MaCanHo == maCanHo.Value).ToList();
                

            }
                // Lấy dữ liệu cho bộ lọc
                ViewBag.LoaiHopDongs = await _loaiHopDongRepository.GetAllAsync();
            ViewBag.VaiTroHDs = await _vaiTroHDRepository.GetAllAsync();

            // Lưu từ khóa tìm kiếm và các bộ lọc để hiển thị lại trên giao diện
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["chonLoaiHD"] = chonLoaiHD;
            ViewData["chonVaiTroHD"] = chonVaiTroHD;
            ViewData["sapXepNgayLap"] = sapXepNgayLap;
            ViewData["sapXepNgayXuLy"] = sapXepNgayXuLy;

            // Lọc theo trạng thái
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    hopDongs = hopDongs.Where(hd => hd.TrạngThaiHD == false).ToList();
                    break;
                case "batHienThi":
                default:
                    hopDongs = hopDongs.Where(hd => hd.TrạngThaiHD == true).ToList();
                    break;
            }

            // Lọc theo loại hợp đồng nếu có giá trị chonLoaiHD
            int maLoaiHD = 0;
            bool coTheLocLoaiHD = false;
            if (chonLoaiHD != "" && chonLoaiHD != null)
            {
                bool toanSo = true;
                for (int i = 0; i < chonLoaiHD.Length; i++)
                {
                    if (!char.IsDigit(chonLoaiHD[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo)
                {
                    maLoaiHD = int.Parse(chonLoaiHD);
                    coTheLocLoaiHD = true;
                }
            }
            if (coTheLocLoaiHD)
            {
                hopDongs = hopDongs.Where(hd => hd.MaLoaiHD == maLoaiHD).ToList();
            }

            // Lọc theo vai trò hợp đồng nếu có giá trị chonVaiTroHD
            int maVaiTroHD = 0;
            bool coTheLocVaiTroHD = false;
            if (chonVaiTroHD != "" && chonVaiTroHD != null)
            {
                bool toanSo = true;
                for (int i = 0; i < chonVaiTroHD.Length; i++)
                {
                    if (!char.IsDigit(chonVaiTroHD[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo)
                {
                    maVaiTroHD = int.Parse(chonVaiTroHD);
                    coTheLocVaiTroHD = true;
                }
            }
            if (coTheLocVaiTroHD)
            {
                hopDongs = hopDongs.Where(hd => hd.MaVaiTroHD == maVaiTroHD).ToList();
            }

            // Sắp xếp theo ngày lập
            switch (sapXepNgayLap)
            {
                case "moiNhat":
                    hopDongs = hopDongs.OrderByDescending(hd => hd.NgayLap).ToList();
                    break;
                case "cuNhat":
                    hopDongs = hopDongs.OrderBy(hd => hd.NgayLap).ToList();
                    break;
                case "macDinh":
                default:
                    break;
            }

            // Sắp xếp theo ngày xử lý dự kiến
            switch (sapXepNgayXuLy)
            {
                case "somNhat":
                    hopDongs = hopDongs.OrderBy(hd => hd.NgayXuLyDuKien).ToList();
                    break;
                case "treNhat":
                    hopDongs = hopDongs.OrderByDescending(hd => hd.NgayXuLyDuKien).ToList();
                    break;
                case "macDinh":
                default:
                    break;
            }

            // Tìm kiếm
            if (tuKhoaTimKiem == "")
            {
                return View(hopDongs);
            }

            if (tuKhoaTimKiem.Contains(","))
            {
                var idArray = tuKhoaTimKiem.Split(',');
                var danhSachIdHopLe = new List<int>();
                for (int i = 0; i < idArray.Length; i++)
                {
                    var id = idArray[i].Trim();
                    if (int.TryParse(id, out int idHopDong))
                    {
                        danhSachIdHopLe.Add(idHopDong);
                    }
                }
                var ketQua_TimKiem = new List<HopDong>();
                for (int i = 0; i < hopDongs.Count; i++)
                {
                    for (int j = 0; j < danhSachIdHopLe.Count; j++)
                    {
                        if (hopDongs[i].MaHopDong == danhSachIdHopLe[j])
                        {
                            ketQua_TimKiem.Add(hopDongs[i]);
                            break;
                        }
                    }
                }
                if (ketQua_TimKiem.Count > 0)
                {
                    return View(ketQua_TimKiem);
                }
                else
                {
                    ViewBag.KetQuaTimKiem = "Không tìm thấy hợp đồng với mã đã nhập.";
                    var goiY = new List<HopDong>();
                    for (int i = 0; i < 3 && i < hopDongs.Count; i++)
                    {
                        goiY.Add(hopDongs[i]);
                    }
                    return View(goiY);
                }
            }

            var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ketQuaTimKiem = new List<HopDong>();
            var diemSo = new List<int>();

            for (int i = 0; i < hopDongs.Count; i++)
            {
                int diem = TinhSoTuKhop(hopDongs[i], tuKhoaArray);
                if (diem > 0)
                {
                    ketQuaTimKiem.Add(hopDongs[i]);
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
                ViewBag.KetQuaTimKiem = "Không có hợp đồng liên quan.";
                var goiY = new List<HopDong>();
                for (int i = 0; i < 3 && i < hopDongs.Count; i++)
                {
                    goiY.Add(hopDongs[i]);
                }
                return View(goiY);
            }
        }

        // Hàm tính số từ khớp
        private int TinhSoTuKhop(HopDong hopDong, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenKH = (" " + (hopDong.KhachHang?.TenKH?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var tenCH = (" " + (hopDong.CanHo?.TenCanHo?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenKH.Contains(tuKhoa) || tenCH.Contains(tuKhoa))
                    soTuKhop += 1;
            }
            return soTuKhop;
        }

        // Action gợi ý tìm kiếm
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            var hopDongs = (await _hopDongRepository.GetAllAsync()).ToList();

            switch (chonTrangThai)
            {
                case "tatCa": break;
                case "tatHienThi": hopDongs = hopDongs.Where(hd => hd.TrạngThaiHD == false).ToList(); break;
                case "batHienThi":
                default: hopDongs = hopDongs.Where(hd => hd.TrạngThaiHD == true).ToList(); break;
            }

            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();

            for (int i = 0; i < hopDongs.Count; i++)
            {
                int diem = TinhSoKyTuKhop(hopDongs[i], tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new
                    {
                        maHopDong = hopDongs[i].MaHopDong,
                        tenKH = hopDongs[i].KhachHang?.TenKH,
                        tenCanHo = hopDongs[i].CanHo?.TenCanHo,
                        urlAnhHD = hopDongs[i].UrlAnhHD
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

        private int TinhSoKyTuKhop(HopDong hopDong, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenKH = hopDong.KhachHang?.TenKH?.ToLower() ?? "";
            var tenCH = hopDong.CanHo?.TenCanHo?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (tenKH.Contains(tu)) soKyTuKhop += tu.Length;
                if (tenCH.Contains(tu)) soKyTuKhop += tu.Length;
            }
            return soKyTuKhop;
        }

        // Hiển thị form thêm hợp đồng mới
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Add()
        {
            ViewBag.KhachHangs = await _khachHangRepository.GetAllAsync();
            ViewBag.CanHos = await _canHoRepository.GetAllAsync();
            ViewBag.LoaiHopDongs = await _loaiHopDongRepository.GetAllAsync();
            ViewBag.VaiTroHDs = await _vaiTroHDRepository.GetAllAsync();
            return View();
        }

        // Xử lý thêm hợp đồng
        [HttpPost]
        public async Task<IActionResult> Add(HopDong hopDong, IFormFile urlAnhHD, List<IFormFile> additionalImages)
        {
            ModelState.Remove("KhachHang");
            ModelState.Remove("CanHo");
            ModelState.Remove("LoaiHopDong");
            ModelState.Remove("VaiTroHD");
            ModelState.Remove("NhanVien");

            if (urlAnhHD == null || urlAnhHD.Length == 0)
            {
                ModelState.AddModelError("urlAnhHD", "Vui lòng chọn ảnh hợp đồng.");
            }

            if (ModelState.IsValid)
            {
                if (urlAnhHD != null && urlAnhHD.Length > 0)
                {
                    hopDong.UrlAnhHD = await SaveImage(urlAnhHD, "anhhopdong");
                }

                hopDong.DSA_HopDongS = new List<DSA_HopDong>();
                await _hopDongRepository.AddAsync(hopDong);

                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var img in additionalImages.Where(f => f != null && f.Length > 0))
                    {
                        var path = await SaveImage(img, "dsanhhopdong");
                        var dsa = new DSA_HopDong { UrlAnh = path, MaHopDong = hopDong.MaHopDong };
                        await _dsaHopDongRepository.AddAsync(dsa);
                        hopDong.DSA_HopDongS.Add(dsa);
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.KhachHangs = await _khachHangRepository.GetAllAsync();
            ViewBag.CanHos = await _canHoRepository.GetAllAsync();
            ViewBag.LoaiHopDongs = await _loaiHopDongRepository.GetAllAsync();
            ViewBag.VaiTroHDs = await _vaiTroHDRepository.GetAllAsync();
            return View(hopDong);
        }

        // Hiển thị thông tin chi tiết hợp đồng
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Display(int id)
        {
            var hopDong = await _hopDongRepository.GetByIdAsync(id);
            if (hopDong == null) return NotFound();
            return View(hopDong);
        }

        // Hiển thị form cập nhật hợp đồng
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Update(int id)
        {
            var hopDong = await _hopDongRepository.GetByIdAsync(id);
            if (hopDong == null) return NotFound();

            ViewBag.KhachHangs = await _khachHangRepository.GetAllAsync();
            ViewBag.CanHos = await _canHoRepository.GetAllAsync();
            ViewBag.LoaiHopDongs = await _loaiHopDongRepository.GetAllAsync();
            ViewBag.VaiTroHDs = await _vaiTroHDRepository.GetAllAsync();

            return View(hopDong);
        }

        // Xử lý cập nhật hợp đồng
        [HttpPost]
        public async Task<IActionResult> Update(int id, HopDong hopDong, IFormFile urlAnhHD, List<IFormFile> additionalImages, List<int> DSA_HopDongToDelete)
        {
            if (id != hopDong.MaHopDong) return NotFound();

            ModelState.Remove("KhachHang");
            ModelState.Remove("CanHo");
            ModelState.Remove("LoaiHopDong");
            ModelState.Remove("VaiTroHD");
            ModelState.Remove("NhanVien");
            ModelState.Remove("HD_TTHD");
            ModelState.Remove("UrlAnhHD");
            if (ModelState.IsValid)
            {
                var existing = await _hopDongRepository.GetByIdAsync(id);

                if (urlAnhHD != null && urlAnhHD.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existing.UrlAnhHD))
                    {
                        var oldPath = Path.Combine("wwwroot", existing.UrlAnhHD.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }
                    existing.UrlAnhHD = await SaveImage(urlAnhHD, "anhhopdong");
                }

                if (DSA_HopDongToDelete != null && DSA_HopDongToDelete.Any())
                {
                    foreach (var maAnh in DSA_HopDongToDelete)
                    {
                        var anh = existing.DSA_HopDongS?.FirstOrDefault(a => a.MaAnh == maAnh);
                        if (anh != null)
                        {
                            var imgPath = Path.Combine("wwwroot", anh.UrlAnh.TrimStart('/'));
                            if (System.IO.File.Exists(imgPath)) System.IO.File.Delete(imgPath);
                            await _dsaHopDongRepository.DeleteAsync(maAnh);
                        }
                    }
                    existing.DSA_HopDongS = existing.DSA_HopDongS?.Where(a => !DSA_HopDongToDelete.Contains(a.MaAnh)).ToList();
                }

                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var img in additionalImages.Where(i => i != null && i.Length > 0))
                    {
                        var path = await SaveImage(img, "dsanhhopdong");
                        var dsa = new DSA_HopDong { UrlAnh = path, MaHopDong = existing.MaHopDong };
                        await _dsaHopDongRepository.AddAsync(dsa);
                        existing.DSA_HopDongS ??= new List<DSA_HopDong>();
                        existing.DSA_HopDongS.Add(dsa);
                    }
                }

                existing.MaKH = hopDong.MaKH;
                existing.MaCanHo = hopDong.MaCanHo;
                existing.MaLoaiHD = hopDong.MaLoaiHD;
                existing.MaVaiTroHD = hopDong.MaVaiTroHD;
                existing.GiaTriCanHo = hopDong.GiaTriCanHo;
                existing.GiaThoaThuan = hopDong.GiaThoaThuan;
                existing.MaNV = hopDong.MaNV;
                existing.NgayLap = hopDong.NgayLap;
                existing.NgayXuLyDuKien = hopDong.NgayXuLyDuKien;
                existing.NgayHieuLuc = hopDong.NgayHieuLuc;
                existing.NgayHetHan = hopDong.NgayHetHan;
                existing.DiaChiKyHopDong = hopDong.DiaChiKyHopDong;
                existing.SDTNhanLienLac = hopDong.SDTNhanLienLac;
                existing.TrạngThaiHD = hopDong.TrạngThaiHD;

                await _hopDongRepository.UpdateAsync(existing);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KhachHangs = await _khachHangRepository.GetAllAsync();
            ViewBag.CanHos = await _canHoRepository.GetAllAsync();
            ViewBag.LoaiHopDongs = await _loaiHopDongRepository.GetAllAsync();
            ViewBag.VaiTroHDs = await _vaiTroHDRepository.GetAllAsync();
            return View(hopDong);
        }

        // Hiển thị form xác nhận xóa hợp đồng
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var hopDong = await _hopDongRepository.GetByIdAsync(id);
            if (hopDong == null) return NotFound();
            return View(hopDong);
        }

        // Xử lý xóa hợp đồng
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _hopDongRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool status, string chonTrangThai)
        {
            var hopDong = await _hopDongRepository.GetByIdAsync(id);
            if (hopDong == null)
            {
                return Json(new { success = false, message = "Hợp đồng không tồn tại." });
            }
            hopDong.TrạngThaiHD = status;
            await _hopDongRepository.UpdateAsync(hopDong);
            return Json(new { success = true });
        }

        // Xóa nhiều hợp đồng
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNhieuHopDong(List<int> selectedHopDongMaHD)
        {
            if (selectedHopDongMaHD == null || selectedHopDongMaHD.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một hợp đồng để xóa.";
                return RedirectToAction("Index");
            }

            foreach (var maHD in selectedHopDongMaHD)
            {
                await _hopDongRepository.DeleteAsync(maHD);
            }

            TempData["Message"] = $"Đã xóa {selectedHopDongMaHD.Count} hợp đồng.";
            return RedirectToAction("Index");
        }

        // Cập nhật trạng thái nhiều hợp đồng
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedHopDongMaHD, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedHopDongMaHD))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một hợp đồng để cập nhật." });
            }

            var danhSachMaHD = new List<int>();
            var mangId = selectedHopDongMaHD.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maHD))
                {
                    danhSachMaHD.Add(maHD);
                }
            }

            if (danhSachMaHD.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách hợp đồng không hợp lệ." });
            }

            var updateHopDong = new List<object>();
            for (int i = 0; i < danhSachMaHD.Count; i++)
            {
                var hd = await _hopDongRepository.GetByIdAsync(danhSachMaHD[i]);
                if (hd != null)
                {
                    var trangThaiCu = hd.TrạngThaiHD;
                    hd.TrạngThaiHD = newTrangThai;
                    await _hopDongRepository.UpdateAsync(hd);
                    updateHopDong.Add(new
                    {
                        maHD = hd.MaHopDong,
                        tenKH = hd.KhachHang?.TenKH,
                        trangThaiCu = trangThaiCu == true ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }

            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái cho {danhSachMaHD.Count} hợp đồng.",
                updatedHopDong = updateHopDong
            });
        }

        private async Task<string> SaveImage(IFormFile image, string folderName)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var savePath = Path.Combine("wwwroot/images", folderName, fileName);
            var relativePath = $"/images/{folderName}/{fileName}";

            var directory = Path.GetDirectoryName(savePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return relativePath;
        }
    }
}
