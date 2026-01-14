//Areas/Admin/Controller/TangController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using Humanizer;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Protocol.Core.Types;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using System.Xml.Linq;
using System;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TangController : Controller
    {
        private readonly ITangRepository _tangRepository;
        private readonly IToaNhaRepository _toaNhaRepository;
        // Tạm comment: private readonly ICanHoRepository _canHoRepository; // Sẽ inject ICanHoRepository sau
        private readonly ApplicationDbContext _context; // Thêm để truy cập trực tiếp vào DbContext nếu cần
        public TangController(ITangRepository tangRepository,
                IToaNhaRepository toaNhaRepository
                // Tạm comment: , ICanHoRepository canHoRepository
                , ApplicationDbContext context)
        {
            _tangRepository = tangRepository;
            _toaNhaRepository = toaNhaRepository;
            // Tạm comment: _canHoRepository = canHoRepository;
            _context = context;
        }
        private async Task ganToaNhaVaoViewBag()
        {
            var toaNhas = (await _toaNhaRepository.GetAllAsync()).Where(c => c.TTHienThi).ToList();
            ViewBag.toaNhas = toaNhas;
        }
        /*------------------------------------------------------------------------------------------------------------------*/
        // Hiển thị danh sách tầng và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string chonToaNha = "")
        {
            // Lấy tất cả tầng từ database và chuyển thành List để dùng chỉ số
            var tangs = (await _tangRepository.GetAllAsync()).ToList();

            // Lấy tòa nhà toaNha hiển thị
            await ganToaNhaVaoViewBag();
            // Lưu từ khóa tìm kiếm để hiển thị lại trên giao diện
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["chonToaNha"] = chonToaNha;
            // Lọc theo trạng thái
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    tangs = tangs.Where(t => !t.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    tangs = tangs.Where(t => t.TTHienThi).ToList();
                    break;
            }
            // Lọc theo tòa nhà nếu có giá trị chonToaNha
            int maToaNha = 0; // Giá trị mặc định
            bool coTheLoc = false;
            if (chonToaNha != "" && chonToaNha != null) // Kiểm tra không rỗng và không null
            {
                // Kiểm tra xem chuỗi có phải toàn số không
                bool toanSo = true;
                for (int i = 0; i < chonToaNha.Length; i++)
                {
                    if (!char.IsDigit(chonToaNha[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo) // Nếu toàn số, chuyển thành int
                {
                    maToaNha = int.Parse(chonToaNha);
                    coTheLoc = true;
                }
            }
            if (coTheLoc) // Nếu chuyển được, lọc tầng
            {
                tangs = tangs.Where(t => t.MaToaNha == maToaNha).ToList();
            }
            // Nếu không có từ khóa, trả về toàn bộ danh sách tầng
            if (tuKhoaTimKiem == "")
            //if (string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                return View(tangs);
            }
            // Kiểm tra nếu từ khóa chứa dấu phẩy (tìm kiếm theo mã tầng)
            if (tuKhoaTimKiem.Contains(","))
            {
                var idArray = tuKhoaTimKiem.Split(',');
                var danhSachIdHopLe = new List<int>();
                // Duyệt qua từng phần tử trong mảng idArray
                for (int i = 0; i < idArray.Length; i++)
                {
                    var id = idArray[i].Trim();
                    if (int.TryParse(id, out int idTang))
                    {
                        danhSachIdHopLe.Add(idTang);
                    }
                }
                // Tạo danh sách kết quả tìm kiếm
                var ketQua_TimKiem = new List<Tang>();
                for (int i = 0; i < tangs.Count; i++)
                {
                    for (int j = 0; j < danhSachIdHopLe.Count; j++)
                    {
                        if (tangs[i].MaTang == danhSachIdHopLe[j])
                        {
                            ketQua_TimKiem.Add(tangs[i]);
                            break; // Thoát vòng lặp trong nếu đã tìm thấy
                        }
                    }
                }
                // Kiểm tra kết quả
                if (ketQua_TimKiem.Count > 0)
                {
                    return View(ketQua_TimKiem);
                }
                else
                {
                    ViewBag.ketQuaTimKiem = "Không tìm thấy tầng với mã đã nhập.";
                    var goiY = new List<Tang>();
                    for (int i = 0; i < 3 && i < tangs.Count; i++)
                    {
                        goiY.Add(tangs[i]);
                    }
                    return View(goiY);
                }
            }
            // Chia từ khóa thành mảng các từ, chuyển thành chữ thường
            var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Tạo danh sách để lưu tầng khớp
            var ketQuaTimKiem = new List<Tang>();
            // Tạo danh sách để lưu điểm số tương ứng
            var diemSo = new List<int>();
            // Duyệt qua từng tầng trong danh sách
            for (int i = 0; i < tangs.Count; i++)
            {
                // Tính điểm khớp cho tầng hiện tại
                int diem = TinhSoTuKhop(tangs[i], tuKhoaArray);
                // Nếu điểm lớn hơn 0, tức là có từ khóa khớp
                if (diem > 0)
                {
                    // Thêm tầng vào danh sách kết quả
                    ketQuaTimKiem.Add(tangs[i]);
                    // Thêm điểm vào danh sách điểm số
                    diemSo.Add(diem);
                }
            }
            // Sắp xếp kết quả theo điểm giảm dần (bubble sort)
            for (int i = 0; i < ketQuaTimKiem.Count - 1; i++)
            {
                // So sánh từng cặp phần tử
                for (int j = i + 1; j < ketQuaTimKiem.Count; j++)
                {
                    // Nếu điểm trước nhỏ hơn điểm sau
                    if (diemSo[i] < diemSo[j])
                    {
                        // Hoán đổi tầng
                        var tempTang = ketQuaTimKiem[i];
                        ketQuaTimKiem[i] = ketQuaTimKiem[j];
                        ketQuaTimKiem[j] = tempTang;
                        // Hoán đổi điểm tương ứng
                        var tempDiem = diemSo[i];
                        diemSo[i] = diemSo[j];
                        diemSo[j] = tempDiem;
                    }
                }
            }
            // Nếu có kết quả tìm kiếm
            if (ketQuaTimKiem.Count > 0)
            {
                // Trả về danh sách tầng đã sắp xếp
                return View(ketQuaTimKiem);
            }
            else
            {
                // Nếu không tìm thấy, hiển thị thông báo
                ViewBag.KetQuaTimKiem = "Không có tầng liên quan.";
                // Tạo danh sách gợi ý 3 tầng đầu tiên
                var goiY = new List<Tang>();
                // Lấy tối đa 3 tầng
                for (int i = 0; i < 3 && i < tangs.Count; i++)
                {
                    goiY.Add(tangs[i]);
                }
                // Trả về danh sách gợi ý
                return View(goiY);
            }

        }
        // Action SearchSuggestions: Trả về gợi ý thu nhỏ khi gõ ký tự
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            // Lấy tất cả tầng từ database và chuyển thành List để dùng chỉ số
            var tangs = (await _tangRepository.GetAllAsync()).ToList();
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    tangs = tangs.Where(t => !t.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    tangs = tangs.Where(t => t.TTHienThi).ToList();
                    break;
            }
            // Chuyển từ khóa thành chữ thường
            string tuKhoa = term.ToLower();
            // Tạo danh sách để lưu gợi ý
            var goiY = new List<object>();
            // Tạo danh sách để lưu điểm số
            var diemSo = new List<int>();
            // Kiểm tra nếu từ khóa chứa dấu phẩy (tìm kiếm theo mã tầng)
            if (tuKhoa.Contains(","))
            {
                var idArray = tuKhoa.Split(',');
                var danhSachIdHopLe = new List<int>();
                // Duyệt qua từng phần tử trong mảng idArray
                for (int i = 0; i < idArray.Length; i++)
                {
                    var id = idArray[i].Trim();
                    if (int.TryParse(id, out int idTang))
                    {
                        danhSachIdHopLe.Add(idTang);
                    }
                }
                // Tạo danh sách gợi ý
                int dem = 0;
                for (int i = 0; i < tangs.Count && dem < 3; i++)
                {
                    for (int j = 0; j < danhSachIdHopLe.Count; j++)
                    {
                        if (tangs[i].MaTang == danhSachIdHopLe[j])
                        {
                            goiY.Add(new
                            {
                                maTang = tangs[i].MaTang,
                                tenTang = tangs[i].TenTang,
                                tenToaNha = tangs[i].ToaNha.TenToaNha
                            });
                            dem++;
                            break; // Thoát vòng lặp trong nếu đã thêm
                        }
                    }
                }
                // Trả về kết quả dưới dạng Json
                return Json(goiY);
            }
            // Duyệt qua từng tầng
            for (int i = 0; i < tangs.Count; i++)
            {
                // Tính điểm khớp cho tầng hiện tại
                int diem = TinhSoKyTuKhop(tangs[i], tuKhoa);
                // Nếu điểm lớn hơn 0, tức là có từ khóa khớp
                if (diem > 0)
                {
                    // Thêm thông tin tầng vào danh sách gợi ý
                    goiY.Add(new
                    {
                        maTang = tangs[i].MaTang,
                        tenTang = tangs[i].TenTang,
                        tenToaNha = tangs[i].ToaNha.TenToaNha
                    });
                    // Thêm điểm vào danh sách điểm số
                    diemSo.Add(diem);
                }
            }
            // Sắp xếp gợi ý theo điểm giảm dần (bubble sort)
            for (int i = 0; i < goiY.Count - 1; i++)
            {
                for (int j = i + 1; j < goiY.Count; j++)
                {
                    // Nếu điểm trước nhỏ hơn điểm sau
                    if (diemSo[i] < diemSo[j])
                    {
                        // Hoán đổi gợi ý
                        var tempGoiY = goiY[i];
                        goiY[i] = goiY[j];
                        goiY[j] = tempGoiY;
                        // Hoán đổi điểm tương ứng
                        var tempDiem = diemSo[i];
                        diemSo[i] = diemSo[j];
                        diemSo[j] = tempDiem;
                    }
                }
            }
            // Tạo danh sách kết quả với tối đa 3 gợi ý
            var ketQua = new List<object>();
            // Lấy tối đa 3 phần tử từ danh sách đã sắp xếp
            for (int i = 0; i < 3 && i < goiY.Count; i++)
            {
                ketQua.Add(goiY[i]);
            }
            // Trả về danh sách gợi ý dưới dạng Json
            return Json(ketQua);
        }
        // Hàm tính số từ khớp (dùng cho tìm kiếm chính khi nhấn Enter)
        private int TinhSoTuKhop(Tang tang, string[] tuKhoaArray)
        {
            // Khởi tạo biến đếm số từ khớp
            int soTuKhop = 0;
            // Thêm khoảng trắng vào tên để tránh lỗi khi so khớp từ
            var tenTang = (" " + (tang.TenTang?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Duyệt qua từng từ khóa trong mảng từ khóa
            foreach (var tuKhoa in tuKhoaArray)
            {
                // Nếu từ khóa nằm trong tên tầng
                if (tenTang.Contains(tuKhoa))
                    soTuKhop += 2; // Tên khớp, cộng 2 điểm
            }
            // Trả về tổng điểm
            return soTuKhop;
        }
        // Hàm tính số ký tự khớp (dùng cho gợi ý thu nhỏ)
        private int TinhSoKyTuKhop(Tang tang, string tuKhoa)
        {
            // Khởi tạo biến đếm số ký tự khớp
            int soKyTuKhop = 0;
            // Lấy tên tầng, chuyển thành chữ thường, nếu null thì dùng chuỗi rỗng
            var tenTang = tang.TenTang?.ToLower() ?? "";
            // Chia từ khóa thành các từ riêng lẻ
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Duyệt qua từng từ trong từ khóa
            foreach (var tu in tuKhoaArray)
            {
                // Nếu từ nằm trong tên tầng
                if (tenTang.Contains(tu))
                    soKyTuKhop += tu.Length * 2; // Tên khớp, cộng điểm gấp đôi độ dài từ
            }
            // Trả về tổng điểm
            return soKyTuKhop;
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        private async Task ganToaNhaChoViewBag()
        {
            var toaNhas = await _toaNhaRepository.GetDisplayedAsync();
            ViewBag.toaNhas = new SelectList(toaNhas, "MaToaNha", "TenToaNha");
        }
        // Hiển thị form thêm tầng mới
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Add()
        {
            await ganToaNhaChoViewBag();
            return View();
        }

        //Xử lý thêm tầng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Tang tang)
        {
            ModelState.Remove("ToaNha"); // Bỏ validation navigation ToaNha vì chỉ lấy 2
                                         // thông số nên ModelState.IsValid luôn null

            try
            {
                if (ModelState.IsValid)
                {
                    await _tangRepository.AddAsync(tang);
                    TempData["Message"] = "Thêm tầng thành công!";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = $"Lỗi thêm: (Kiểm tra MaToaNha = {tang.MaToaNha})";
                await ganToaNhaChoViewBag();
                return View(tang);

            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi thêm: {ex.Message} (Kiểm tra MaToaNha = {tang.MaToaNha})";
                await ganToaNhaChoViewBag();
                return View(tang);
            }
            
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        // Hiển thị thông tin chi tiết tầng
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Display(int id)
        {
            var tang = await _tangRepository.GetByIdAsync(id);
            if (tang == null)
            {
                return NotFound();
            }
            return View(tang);
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        // Hiển thị form cập nhật tầng
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Update(int id)
        {
            var tang = await _tangRepository.GetByIdAsync(id);
            if (tang == null)
            {
                return NotFound();
            }
            var toaNhas = await _toaNhaRepository.GetAllAsync();
            ViewBag.toaNhas = new SelectList(toaNhas, "MaToaNha", "TenToaNha",
           tang.MaToaNha);
            return View(tang);
        }

        // Xử lý cập nhật tầng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Tang tang)
        {
            ModelState.Remove("ToaNha"); // Bỏ validation navigation ToaNha vì chỉ lấy 2
                                         // thông số nên ModelState.IsValid luôn null
            if (id != tang.MaTang)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {

                var existinTang = await _tangRepository.GetByIdAsync(id);
                if (existinTang == null)
                {
                    return NotFound();
                }
                // Cập nhật thông tin tầng
                existinTang.TenTang = tang.TenTang;
                existinTang.MaToaNha = tang.MaToaNha;

                await _tangRepository.UpdateAsync(existinTang);
                return RedirectToAction(nameof(Index));
            }
            // Nếu ModelState không hợp lệ, truyền lại dữ liệu
            var toaNhas = await _toaNhaRepository.GetAllAsync();
            ViewBag.toaNhas = new SelectList(toaNhas, "MaToaNha", "TenToaNha");
            return View(tang);
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        //ẩn danh sách tầng
        private async Task HideTangsAsync(List<int> tangMaTang)
        {
            foreach (var maTang in tangMaTang)
            {
                var tang = await _tangRepository.GetByIdAsync(maTang);
                if (tang != null)
                {
                    tang.TTHienThi = false;
                    await _tangRepository.UpdateAsync(tang);
                }
            }
        }
        // Hiển thị form xác nhận xóa tầng
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var tang = await _tangRepository.GetByIdAsync(id);
            if (tang == null)
            {
                return NotFound();
            }
            return View(tang);
        }
        // Xử lý xóa tầng
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _tangRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        // Tạm comment: [HttpPost]
        // Tạm comment: public async Task<IActionResult> CheckTangInCanHo(List<int> selectedTangMaTang)
        // Tạm comment: {
        // Tạm comment:     Console.WriteLine("Selected IDs received: " + string.Join(", ", selectedTangMaTang));
        // Tạm comment:     var allCanHos = await _canHoRepository.GetAllAsync();
        // Tạm comment:     var result = new List<object>();
        // Tạm comment:     for (int i = 0; i < selectedTangMaTang.Count; i++)
        // Tạm comment:     {
        // Tạm comment:         int maTang = selectedTangMaTang[i];
        // Tạm comment:         var tang = await _tangRepository.GetByIdAsync(maTang);
        // Tạm comment:         bool hasCanHo = false;
        // Tạm comment:         for (int j = 0; j < allCanHos.Count(); j++)
        // Tạm comment:         {
        // Tạm comment:             if (allCanHos.ElementAt(j).MaTang == maTang)
        // Tạm comment:             {
        // Tạm comment:                 hasCanHo = true;
        // Tạm comment:                 break;
        // Tạm comment:             }
        // Tạm comment:         }
        // Tạm comment:         result.Add(new { maTang = tang.MaTang, tenTang = tang.TenTang, hasCanHo = hasCanHo });
        // Tạm comment:     }
        // Tạm comment:     Console.WriteLine("Result count: " + result.Count);
        // Tạm comment:     for (int i = 0; i < result.Count; i++)
        // Tạm comment:     {
        // Tạm comment:         var item = (dynamic)result[i];
        // Tạm comment:         Console.WriteLine($"Result[{i}]: maTang: {item.maTang}, tenTang: {item.tenTang}, HasCanHo: {item.hasCanHo}");
        // Tạm comment:     }
        // Tạm comment:     return Json(result);
        // Tạm comment: }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNhieuTang(List<int> selectedTangMaTang, bool isDelete = false)
        {
            if (selectedTangMaTang == null || selectedTangMaTang.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một tầng để xử lý.";
                return RedirectToAction("Index");
            }
            // Tạm comment: var allCanHos = await _canHoRepository.GetAllAsync();
            var tangToDelete = new List<int>();
            var tangToHide = new List<int>();
            // Chia tầng thành 2 danh sách
            for (int i = 0; i < selectedTangMaTang.Count; i++)
            {
                int tangMaTang = selectedTangMaTang[i];
                // Tạm comment: bool hasCanHo = false;
                // Tạm comment: for (int j = 0; j < allCanHos.Count(); j++)
                // Tạm comment: {
                // Tạm comment:     if (allCanHos.ElementAt(j).MaTang == tangMaTang)
                // Tạm comment:     {
                // Tạm comment:         hasCanHo = true;
                // Tạm comment:         break;
                // Tạm comment:     }
                // Tạm comment: }
                bool hasCanHo = false; // Tạm set false để tránh lỗi, uncomment và thay sau
                if (hasCanHo)
                {
                    tangToHide.Add(tangMaTang);
                }
                else
                {
                    tangToDelete.Add(tangMaTang);
                }
            }
            // Xử lý theo nút được nhấn
            if (isDelete) // Nút "Xóa"
            {
                // Xóa các tầng không có căn hộ
                for (int i = 0; i < tangToDelete.Count; i++)
                {
                    await _tangRepository.DeleteAsync(tangToDelete[i]);
                }
                // Ẩn các tầng có căn hộ
                for (int i = 0; i < tangToHide.Count; i++)
                {
                    var tang = await _tangRepository.GetByIdAsync(tangToHide[i]);
                    if (tang != null)
                    {
                        tang.TTHienThi = false;
                        await _tangRepository.UpdateAsync(tang);
                    }
                }
                if (tangToDelete.Count > 0)
                {
                    TempData["Message"] = $"Đã xóa {tangToDelete.Count} tầng không có căn hộ.";
                }
                if (tangToHide.Count > 0)
                {
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {tangToHide.Count} tầng có căn hộ.";
                }
            }
            else // Nút "Ẩn"
            {
                // Chỉ ẩn tất cả tầng được chọn
                for (int i = 0; i < selectedTangMaTang.Count; i++)
                {
                    var tang = await _tangRepository.GetByIdAsync(selectedTangMaTang[i]);
                    if (tang != null)
                    {
                        tang.TTHienThi = false;
                        await _tangRepository.UpdateAsync(tang);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedTangMaTang.Count} tầng.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool status, string chonTrangThai)
        {
            var tang = await _tangRepository.GetByIdAsync(id);
            if (tang == null)
            {
                return Json(new { success = false, message = "Tầng không tồn tại." });
            }
            tang.TTHienThi = status;
            await _tangRepository.UpdateAsync(tang);
            return Json(new { success = true });
        }
        //--------------------------------------------------------------------------------------------------------------------
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> LayToaNhaHienThi()
        {
            // Lấy tất cả tòa nhà từ database
            var tatCaToaNha = (await _toaNhaRepository.GetAllAsync()).ToList();
            var danhSachToaNha = new List<object>();
            // Duyệt qua từng tòa nhà để lọc những tòa nhà hiển thị
            for (int i = 0; i < tatCaToaNha.Count; i++)
            {
                if (tatCaToaNha[i].TTHienThi) // Chỉ lấy tòa nhà có TrangThaiHienThi = true
                {
                    danhSachToaNha.Add(new
                    {
                        maToaNha = tatCaToaNha[i].MaToaNha,
                        tenToaNha = tatCaToaNha[i].TenToaNha
                    });
                }
            }
            return Json(danhSachToaNha);
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatToaNha(string selectedTangMaTang, int newToaNhaMaToaNha)
        {
            if (string.IsNullOrEmpty(selectedTangMaTang))//Kiểm tra dữ liệu đầu vào có rỗng không
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một tầng để cập nhật." });
            }
            // Chuyển chuỗi ID thành danh sách số nguyên
            var danhSachMaTangTang = new List<int>();
            var mangId = selectedTangMaTang.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maTang))
                {
                    danhSachMaTangTang.Add(maTang);
                }
            }
            if (danhSachMaTangTang.Count == 0) //kiểm tra xem danh sách này có chứa bất kỳ ID nào hợp lệ hay không.
            {
                return Json(new { success = false, message = "Danh sách tầng không hợp lệ." });
            }
            // Kiểm tra tòa nhà mới có tồn tại và đang hiển thị không (tránh tòa nhà bị xoá trong quá trình đổi)
            var toaNhaMoi = await _toaNhaRepository.GetByIdAsync(newToaNhaMaToaNha);
            if (toaNhaMoi == null || !toaNhaMoi.TTHienThi)
            {
                return Json(new { success = false, message = "Tòa nhà được chọn không hợp lệ hoặc không hiển thị." });
            }
            // Cập nhật tòa nhà cho từng tầng
            var updateTang = new List<object>();
            for (int i = 0; i < danhSachMaTangTang.Count; i++)
            {
                var tang = await _tangRepository.GetByIdAsync(danhSachMaTangTang[i]);
                if (tang != null)
                {
                    var toaNhaCu = await _toaNhaRepository.GetByIdAsync(tang.MaToaNha);
                    tang.MaToaNha = newToaNhaMaToaNha;
                    await _tangRepository.UpdateAsync(tang);
                    updateTang.Add(new
                    {
                        maTang = tang.MaTang,
                        tenTang = tang.TenTang,
                        toaNhaCu = toaNhaCu?.TenToaNha ?? "Không có",
                        toaNhaMoi = toaNhaMoi.TenToaNha
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật tòa nhà cho {danhSachMaTangTang.Count} tầng.",
                updatedTang = updateTang
            });
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedTangMaTang, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedTangMaTang))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một tầng để cập nhật." });
            }
            var danhSachMaTang = new List<int>();
            var mangId = selectedTangMaTang.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maTang))
                {
                    danhSachMaTang.Add(maTang);
                }
            }
            if (danhSachMaTang.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách tầng không hợp lệ." });
            }
            var updateTang = new List<object>();
            for (int i = 0; i < danhSachMaTang.Count; i++)
            {
                var tang = await _tangRepository.GetByIdAsync(danhSachMaTang[i]);
                if (tang != null)
                {
                    var trangThaiCu = tang.TTHienThi;
                    tang.TTHienThi = newTrangThai;
                    await _tangRepository.UpdateAsync(tang);
                    updateTang.Add(new
                    {
                        maTang = tang.MaTang,
                        tenTang = tang.TenTang,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái cho {danhSachMaTang.Count} tầng.",
                updatedTang = updateTang
            });
        }
    }
}
