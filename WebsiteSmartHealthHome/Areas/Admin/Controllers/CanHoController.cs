//Areas/Admin/Controller/CanHoController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHienTrang;
using WebsiteSmartHealthHome.Repositories.QuanLyTTTTvaMucTT;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CanHoController : Controller
    {
        private readonly IToaNhaRepository _toaNhaRepository;

        private readonly ICanHoRepository _canhoRepository;
        private readonly ITangRepository _tangRepository; // Giả sử có
        private readonly IHienTrangRepository _hienTrangRepository; // Giả sử có
        private readonly ITTTTvaMucTTRepository _ttttvaMucTTRepository; // Giả sử có
        private readonly IDSACanHoRepository _dsAnhRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly IPhongRepository _phongRepository;
        private readonly IDSAPhongRepository _dsaPhongRepository;
        private readonly ApplicationDbContext _context; // Thêm để truy cập trực tiếp vào DbContext
        public CanHoController(IToaNhaRepository toaNhaRepository,
                ICanHoRepository canhoRepository,
                ITangRepository tangRepository,
                IHienTrangRepository hienTrangRepository,
                ITTTTvaMucTTRepository ttttvaMucTTRepository,
                IDSACanHoRepository dsAnhRepository,
                IHopDongRepository hopDongRepository,
                IPhongRepository phongRepository,
    IDSAPhongRepository dsaPhongRepository,
                ApplicationDbContext context)
        {
            _toaNhaRepository = toaNhaRepository;
            _hopDongRepository = hopDongRepository;
            _canhoRepository = canhoRepository;
            _tangRepository = tangRepository;
            _hienTrangRepository = hienTrangRepository;
            _ttttvaMucTTRepository = ttttvaMucTTRepository;
            _dsAnhRepository = dsAnhRepository;
            _phongRepository = phongRepository;
            _dsaPhongRepository = dsaPhongRepository;
            _context = context;
        }

        // Action mới: Lấy danh sách phòng theo MaCanHo (gọi qua AJAX)
        [HttpGet]
        public async Task<IActionResult> GetPhongsByCanHo(int maCanHo)
        {
            try
            {
                var canHo = await _canhoRepository.GetByIdAsync(maCanHo); 
                if (canHo == null || canHo.Phongs == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy căn hộ." });
                }

                var phongs = canHo.Phongs.Select(p => new
                {
                    MaPhong = p.MaPhong,
                    TenPhong = p.TenPhong,
                    TTHienThi = p.TTHienThi,
                    SoLuongAnh = p.DSA_Phongs?.Count ?? 0
                }).ToList();

                return Json(new { success = true, phongs = phongs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Action mới: Lấy danh sách ảnh theo MaPhong (gọi qua AJAX)
        [HttpGet]
        public async Task<IActionResult> GetAnhByPhong(int maPhong)
        {
            try
            {
                var phong = await _phongRepository.GetByIdAsync(maPhong);
                if (phong == null || phong.DSA_Phongs == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy phòng." });
                }

                var anhs = phong.DSA_Phongs.Select(a => new
                {
                    MaAnh = a.MaAnh,
                    UrlAnh = a.UrlAnh
                }).ToList();

                return Json(new { success = true, anhs = anhs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task ganTangVaoViewBag()
        {
            var tangs = (await _tangRepository.GetAllAsync()).Where(c => c.TTHienThi).ToList();
            ViewBag.tangs = tangs;


        }
        private async Task ganHienTrangVaoViewBag()
        {
            var hienTrangs = (await _hienTrangRepository.GetAllAsync()).Where(c => c.TTHienThi).ToList();
            ViewBag.hienTrangs = hienTrangs;
        }
        private async Task ganTTTTvaMucTTVaoViewBag()
        {
            var ttttvaMucTTs = (await _ttttvaMucTTRepository.GetAllAsync()).Where(c => c.TTHienThi).ToList();
            ViewBag.ttttvaMucTTs = ttttvaMucTTs;
        }
        /*------------------------------------------------------------------------------------------------------------------*/
        // Hiển thị danh sách căn hộ và xử lý tìm kiếm
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "", string chonTrangThai = "batHienThi", string chonDeXuat = "tatCa", string chonTang = "", string chonHienTrang = "", 
                                               string chonTTTTvaMucTT = "", string sapXepGia = "macDinh", string sapXepViTriDay = "macDinh", string sapXepThuTu = "macDinh")
        {
            // Lấy tất cả căn hộ từ database và chuyển thành List để dùng chỉ số
            var canhos = (await _canhoRepository.GetAllAsync()).ToList();
            // Lấy tầng, hiện trạng, thanh toán hiển thị
            await ganTangVaoViewBag();
            await ganHienTrangVaoViewBag();
            await ganTTTTvaMucTTVaoViewBag();
            // Lưu từ khóa tìm kiếm để hiển thị lại trên giao diện
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem;
            ViewData["chonTrangThai"] = chonTrangThai;
            ViewData["chonDeXuat"] = chonDeXuat;
            ViewData["chonTang"] = chonTang;
            ViewData["chonHienTrang"] = chonHienTrang;
            ViewData["chonTTTTvaMucTT"] = chonTTTTvaMucTT;
            ViewData["sapXepGia"] = sapXepGia;
            ViewData["sapXepViTriDay"] = sapXepViTriDay; 
            ViewData["sapXepThuTu"] = sapXepThuTu; 
            // Lọc theo trạng thái
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    canhos = canhos.Where(p => !p.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    canhos = canhos.Where(p => p.TTHienThi).ToList();
                    break;
            }

            switch (chonDeXuat)
            {
                case "batDeXuat":
                    canhos = canhos.Where(p => p.TTDeXuat).ToList();
                    break;
                case "tatDeXuat":
                    canhos = canhos.Where(p => !p.TTDeXuat).ToList();
                    break;
                case "tatCa":
                default:
                    break;
            }
            // Lọc theo tầng nếu có giá trị chonTang
            int maTang = 0; // Giá trị mặc định
            bool coTheLocTang = false;
            if (chonTang != "" && chonTang != null) // Kiểm tra không rỗng và không null
            {
                // Kiểm tra xem chuỗi có phải toàn số không
                bool toanSo = true;
                for (int i = 0; i < chonTang.Length; i++)
                {
                    if (!char.IsDigit(chonTang[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo) // Nếu toàn số, chuyển thành int
                {
                    maTang = int.Parse(chonTang);
                    coTheLocTang = true;
                }
            }
            if (coTheLocTang) // Nếu chuyển được, lọc căn hộ
            {
                canhos = canhos.Where(p => p.MaTang == maTang).ToList();
            }
            // Lọc theo hiện trạng nếu có giá trị chonHienTrang
            int maHienTrang = 0;
            bool coTheLocHienTrang = false;
            if (chonHienTrang != "" && chonHienTrang != null)
            {
                bool toanSo = true;
                for (int i = 0; i < chonHienTrang.Length; i++)
                {
                    if (!char.IsDigit(chonHienTrang[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo)
                {
                    maHienTrang = int.Parse(chonHienTrang);
                    coTheLocHienTrang = true;
                }
            }
            if (coTheLocHienTrang)
            {
                canhos = canhos.Where(p => p.MaHienTrang == maHienTrang).ToList();
            }
            // Lọc theo TTTTvaMucTT nếu có giá trị chonTTTTvaMucTT
            int maMucTT = 0;
            bool coTheLocMucTT = false;
            if (chonTTTTvaMucTT != "" && chonTTTTvaMucTT != null)
            {
                bool toanSo = true;
                for (int i = 0; i < chonTTTTvaMucTT.Length; i++)
                {
                    if (!char.IsDigit(chonTTTTvaMucTT[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo)
                {
                    maMucTT = int.Parse(chonTTTTvaMucTT);
                    coTheLocMucTT = true;
                }
            }
            if (coTheLocMucTT)
            {
                canhos = canhos.Where(p => p.MaMucTT == maMucTT).ToList();
            }
            switch (sapXepGia)
            {
                case "thapDenCao":
                    canhos = canhos.OrderBy(p => p.Gia).ToList();
                    break;
                case "caoDenThap":
                    canhos = canhos.OrderByDescending(p => p.Gia).ToList();
                    break;
                case "macDinh":
                default:
                    // Giữ nguyên thứ tự mặc định (theo DB hoặc ID)
                    break;
            }

            switch (sapXepViTriDay)
            {
                case "tangDan":
                    canhos = canhos.OrderBy(p => p.ViTriDay).ToList();
                    break;
                case "giamDan":
                    canhos = canhos.OrderByDescending(p => p.ViTriDay).ToList();
                    break;
                case "macDinh":
                default:
                    break;
            }

            // THÊM MỚI: Sắp xếp theo ThuTu
            switch (sapXepThuTu)
            {
                case "tangDan":
                    canhos = canhos.OrderBy(p => p.ThuTu).ToList();
                    break;
                case "giamDan":
                    canhos = canhos.OrderByDescending(p => p.ThuTu).ToList();
                    break;
                case "macDinh":
                default:
                    break;
            }


            // Nếu không có từ khóa, trả về toàn bộ danh sách căn hộ
            if (tuKhoaTimKiem == "")
            //if (string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                return View(canhos);
            }
            // Kiểm tra nếu từ khóa chứa dấu phẩy (tìm kiếm theo mã căn hộ)
            if (tuKhoaTimKiem.Contains(","))
            {
                var idArray = tuKhoaTimKiem.Split(',');
                var danhSachIdHopLe = new List<int>();
                // Duyệt qua từng phần tử trong mảng idArray
                for (int i = 0; i < idArray.Length; i++)
                {
                    var id = idArray[i].Trim();
                    if (int.TryParse(id, out int idCanHo))
                    {
                        danhSachIdHopLe.Add(idCanHo);
                    }
                }
                // Tạo danh sách kết quả tìm kiếm
                var ketQua_TimKiem = new List<CanHo>();
                for (int i = 0; i < canhos.Count; i++)
                {
                    for (int j = 0; j < danhSachIdHopLe.Count; j++)
                    {
                        if (canhos[i].MaCanHo == danhSachIdHopLe[j])
                        {
                            ketQua_TimKiem.Add(canhos[i]);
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
                    ViewBag.ketQuaTimKiem = "Không tìm thấy căn hộ với mã đã nhập.";
                    var goiY = new List<CanHo>();
                    for (int i = 0; i < 3 && i < canhos.Count; i++)
                    {
                        goiY.Add(canhos[i]);
                    }
                    return View(goiY);
                }
            }
            // Chia từ khóa thành mảng các từ, chuyển thành chữ thường
            var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Tạo danh sách để lưu căn hộ khớp
            var ketQuaTimKiem = new List<CanHo>();
            // Tạo danh sách để lưu điểm số tương ứng
            var diemSo = new List<int>();
            // Duyệt qua từng căn hộ trong danh sách
            for (int i = 0; i < canhos.Count; i++)
            {
                // Tính điểm khớp cho căn hộ hiện tại
                int diem = TinhSoTuKhop(canhos[i], tuKhoaArray);
                // Nếu điểm lớn hơn 0, tức là có từ khóa khớp
                if (diem > 0)
                {
                    // Thêm căn hộ vào danh sách kết quả
                    ketQuaTimKiem.Add(canhos[i]);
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
                        // Hoán đổi căn hộ
                        var tempProduct = ketQuaTimKiem[i];
                        ketQuaTimKiem[i] = ketQuaTimKiem[j];
                        ketQuaTimKiem[j] = tempProduct;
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
                // Trả về danh sách căn hộ đã sắp xếp
                return View(ketQuaTimKiem);
            }
            else
            {
                // Nếu không tìm thấy, hiển thị thông báo
                ViewBag.KetQuaTimKiem = "Không có căn hộ liên quan.";
                // Tạo danh sách gợi ý 3 căn hộ đầu tiên
                var goiY = new List<CanHo>();
                // Lấy tối đa 3 căn hộ
                for (int i = 0; i < 3 && i < canhos.Count; i++)
                {
                    goiY.Add(canhos[i]);
                }
                // Trả về danh sách gợi ý
                return View(goiY);
            }
        }
        // Action SearchSuggestions: Trả về gợi ý thu nhỏ khi gõ ký tự
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonTrangThai = "")
        {
            // Lấy tất cả căn hộ từ database và chuyển thành List để dùng chỉ số
            var canhos = (await _canhoRepository.GetAllAsync()).ToList();
            switch (chonTrangThai)
            {
                case "tatCa":
                    break;
                case "tatHienThi":
                    canhos = canhos.Where(p => !p.TTHienThi).ToList();
                    break;
                case "batHienThi":
                default:
                    canhos = canhos.Where(p => p.TTHienThi).ToList();
                    break;
            }
            // Chuyển từ khóa thành chữ thường
            string tuKhoa = term.ToLower();
            // Tạo danh sách để lưu gợi ý
            var goiY = new List<object>();
            // Tạo danh sách để lưu điểm số
            var diemSo = new List<int>();
            // Kiểm tra nếu từ khóa chứa dấu phẩy (tìm kiếm theo mã căn hộ)
            if (tuKhoa.Contains(","))
            {
                var idArray = tuKhoa.Split(',');
                var danhSachIdHopLe = new List<int>();
                // Duyệt qua từng phần tử trong mảng idArray
                for (int i = 0; i < idArray.Length; i++)
                {
                    var id = idArray[i].Trim();
                    if (int.TryParse(id, out int idCanHo))
                    {
                        danhSachIdHopLe.Add(idCanHo);
                    }
                }
                // Tạo danh sách gợi ý
                int dem = 0;
                for (int i = 0; i < canhos.Count && dem < 3; i++)
                {
                    for (int j = 0; j < danhSachIdHopLe.Count; j++)
                    {
                        if (canhos[i].MaCanHo == danhSachIdHopLe[j])
                        {
                            goiY.Add(new
                            {
                                maCanHo = canhos[i].MaCanHo,
                                tenCanHo = canhos[i].TenCanHo,
                                urlAnh = canhos[i].UrlAnh,
                                gia = canhos[i].Gia
                            });
                            dem++;
                            break; // Thoát vòng lặp trong nếu đã thêm
                        }
                    }
                }
                // Trả về kết quả dưới dạng Json
                return Json(goiY);
            }
            // Duyệt qua từng căn hộ
            for (int i = 0; i < canhos.Count; i++)
            {
                // Tính điểm khớp cho căn hộ hiện tại
                int diem = TinhSoKyTuKhop(canhos[i], tuKhoa);
                // Nếu điểm lớn hơn 0, tức là có từ khóa khớp
                if (diem > 0)
                {
                    // Thêm thông tin căn hộ vào danh sách gợi ý
                    goiY.Add(new
                    {
                        maCanHo = canhos[i].MaCanHo,
                        tenCanHo = canhos[i].TenCanHo,
                        urlAnh = canhos[i].UrlAnh,
                        gia = canhos[i].Gia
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
        private int TinhSoTuKhop(CanHo canHo, string[] tuKhoaArray)
        {
            // Khởi tạo biến đếm số từ khớp
            int soTuKhop = 0;
            // Thêm khoảng trắng vào tên để tránh lỗi khi so khớp từ
            var tenCanHo = (" " + (canHo.TenCanHo?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Thêm khoảng trắng vào mô tả để tránh lỗi khi so khớp từ
            var moTaCanHo = (" " + (canHo.MoTa?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Duyệt qua từng từ khóa trong mảng từ khóa
            foreach (var tuKhoa in tuKhoaArray)
            {
                // Nếu từ khóa nằm trong tên căn hộ
                if (tenCanHo.Contains(tuKhoa))
                    soTuKhop += 2; // Tên khớp, cộng 2 điểm
                // Nếu từ khóa nằm trong mô tả căn hộ
                else if (moTaCanHo.Contains(tuKhoa))
                    soTuKhop += 1; // Mô tả khớp, cộng 1 điểm
            }
            // Trả về tổng điểm
            return soTuKhop;
        }
        // Hàm tính số ký tự khớp (dùng cho gợi ý thu nhỏ)
        private int TinhSoKyTuKhop(CanHo canHo, string tuKhoa)
        {
            // Khởi tạo biến đếm số ký tự khớp
            int soKyTuKhop = 0;
            // Lấy tên căn hộ, chuyển thành chữ thường, nếu null thì dùng chuỗi rỗng
            var tenCanHo = canHo.TenCanHo?.ToLower() ?? "";
            // Lấy mô tả căn hộ, chuyển thành chữ thường, nếu null thì dùng chuỗi rỗng
            var moTaCanHo = canHo.MoTa?.ToLower() ?? "";
            // Chia từ khóa thành các từ riêng lẻ
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // Duyệt qua từng từ trong từ khóa
            foreach (var tu in tuKhoaArray)
            {
                // Nếu từ nằm trong tên căn hộ
                if (tenCanHo.Contains(tu))
                    soKyTuKhop += tu.Length * 2; // Tên khớp, cộng điểm gấp đôi độ dài từ
                // Nếu từ nằm trong mô tả căn hộ
                else if (moTaCanHo.Contains(tu))
                    soKyTuKhop += tu.Length; // Mô tả khớp, cộng điểm bằng độ dài từ
            }
            // Trả về tổng điểm
            return soKyTuKhop;
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        private async Task ganTangChoViewBag(int? selectedMaTang = null)
        {
            var tangs = await _tangRepository.GetAllAsync();  // Giả sử có Include ToaNha như tôi đề xuất trước
            var tangList = tangs.Select(t => new SelectListItem  // Dùng SelectListItem để tùy chỉnh Text
            {
                Value = t.MaTang.ToString(),
                Text = $"{t.TenTang} - {t.ToaNha?.TenToaNha ?? "Chưa có tòa nhà"}"  // Text tùy chỉnh: Tầng + Tòa
            }).ToList();
            ViewBag.tangs = new SelectList(tangList, "Value", "Text", selectedMaTang?.ToString());  // Có selected nếu có param
        }
        private async Task ganHienTrangChoViewBag(int? selectedMaHienTrang = null)
        {
            var hienTrangs = await _hienTrangRepository.GetAllAsync();
            var hienTrangList = hienTrangs.Select(ht => new SelectListItem
            {
                Value = ht.MaHienTrang.ToString(),
                Text = $"{ht.TenHienTrang} ({ht.MucDo}%)"  // Text tùy chỉnh: Tên + Mức độ
            }).ToList();
            ViewBag.hienTrangs = new SelectList(hienTrangList, "Value", "Text", selectedMaHienTrang?.ToString());

        }
        private async Task ganTTTTvaMucTTChoViewBag(int? selectedMaMucTT = null)
        {
            var ttttvaMucTTs = await _ttttvaMucTTRepository.GetAllAsync();
            var ttttvaMucTTList = ttttvaMucTTs.Select(tt => new SelectListItem
            {
                Value = tt.MaMucTT.ToString(),
                Text = $"{tt.Ten} - {tt.MucDo}%"  // Giữ nguyên tùy chỉnh
            }).ToList();
            ViewBag.ttttvaMucTTs = new SelectList(ttttvaMucTTList, "Value", "Text", selectedMaMucTT?.ToString());
        }
        // Hiển thị form thêm căn hộ mới
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Add()
        {
            await ganTangChoViewBag();
            await ganHienTrangChoViewBag();
            await ganTTTTvaMucTTChoViewBag();
            return View();
        }
        //Xử lý thêm căn hộ
        [HttpPost]
        public async Task<IActionResult> Add(CanHo canho, IFormFile urlAnh, List<IFormFile> additionalImages, int? maHienTrang, int? maMucTT, 
            double? dai, double? rong, double? cao, int viTriDay, int thuTu,
    // Nhận danh sách phòng
            List<string> tenPhongList,
            List<List<IFormFile>> anhPhongFilesList)
        {
           
            ModelState.Remove("Tang");

            if (ModelState.IsValid)
            {
                canho.MaHienTrang = maHienTrang;
                canho.MaMucTT = maMucTT;
                canho.Dai = dai;
                canho.Rong = rong;
                canho.Cao = cao;
                canho.ViTriDay = viTriDay; 
                canho.ThuTu = thuTu; 
                // Xử lý ảnh đại diện
                if (urlAnh != null && urlAnh.Length > 0)
                {
                    canho.UrlAnh = await SaveImage(urlAnh, "anhchinhcanho");
                }
                // Khởi tạo danh sách Images nếu chưa có
                canho.DSA_CanHos = new List<DSA_CanHo>();
                // Thêm căn hộ trước để có Id
                await _canhoRepository.AddAsync(canho);
                // Xử lý danh sách ảnh bổ sung
                if (additionalImages != null && additionalImages.Count > 0)
                {
                    foreach (var dsAnh in additionalImages)
                    {
                        if (dsAnh != null && dsAnh.Length > 0)
                        {
                            var imagePath = await SaveImage(dsAnh, "dsanhcanho");
                            var dsAnhs = new DSA_CanHo
                            {
                                UrlAnh = imagePath,
                                MaCanHo = canho.MaCanHo
                            };
                            await _dsAnhRepository.AddAsync(dsAnhs);
                            canho.DSA_CanHos.Add(dsAnhs);
                        }
                    }
                }

                // Xử lý danh sách phòng
                if (tenPhongList != null && tenPhongList.Any())
                {
                    for (int i = 0; i < tenPhongList.Count; i++)
                    {
                        var tenPhong = tenPhongList[i]?.Trim();
                        if (string.IsNullOrEmpty(tenPhong)) continue;

                        var phong = new Phong
                        {
                            TenPhong = tenPhong,
                            MaCanHo = canho.MaCanHo,
                            TTHienThi = true,
                            TTDeXuat = false
                        };

                        await _phongRepository.AddAsync(phong); // Lưu phòng → có MaPhong

                        // Lưu ảnh phòng
                        var anhPhongFiles = i < anhPhongFilesList?.Count ? anhPhongFilesList[i] : null;
                        if (anhPhongFiles != null && anhPhongFiles.Any())
                        {
                            phong.DSA_Phongs = new List<DSA_Phong>();
                            foreach (var file in anhPhongFiles)
                            {
                                if (file != null && file.Length > 0)
                                {
                                    var imagePath = await SaveImage(file, "dsanhphong");
                                    var dsaPhong = new DSA_Phong
                                    {
                                        UrlAnh = imagePath,
                                        MaPhong = phong.MaPhong
                                    };
                                    await _dsaPhongRepository.AddAsync(dsaPhong);
                                    phong.DSA_Phongs.Add(dsaPhong);
                                }
                            }
                        }
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            // Nếu ModelState không hợp lệ, hiển thị form với dữ liệu đã nhập
            await ganTangChoViewBag();
            await ganHienTrangChoViewBag();
            await ganTTTTvaMucTTChoViewBag();
            return View(canho);
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        // Viết thêm hàm SaveImage (tham khảo bài 02)
        private async Task<string> SaveImage(IFormFile image, string folderName)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var savePath = Path.Combine("wwwroot/images", folderName, fileName); // Sử dụng folderName để chỉ định thư mục
            var relativePath = $"/images/{folderName}/{fileName}"; // Đường dẫn tương đối
            // Tạo thư mục nếu chưa tồn tại
            var directory = Path.GetDirectoryName(savePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return relativePath; // Trả về đường dẫn tương đối
        }
        //Nhớ tạo folder images trong wwwroot
        // Hiển thị thông tin chi tiết căn hộ
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Display(int id)
        {
            var canho = await _canhoRepository.GetByIdAsync(id);
            if (canho == null)
            {
                return NotFound();
            }
            return View(canho);
        }
        //--------------------------------------------------------------------------------------------------------------------------------------
        // Hiển thị form cập nhật căn hộ
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> Update(int id)
        {
            var canho = await _canhoRepository.GetByIdAsync(id);
            if (canho == null)
            {
                return NotFound();
            }
            await ganTangChoViewBag(canho.MaTang);           // Gọi với selected
            await ganHienTrangChoViewBag(canho.MaHienTrang); // Gọi với selected
            await ganTTTTvaMucTTChoViewBag(canho.MaMucTT);
            return View(canho);
        }

        // Xử lý cập nhật căn hộ
        [HttpPost]
        public async Task<IActionResult> Update(int id, CanHo canho, IFormFile urlAnh, List<IFormFile> additionalImages, List<int> DSA_CanHoToDelete,
            int? maHienTrang, int? maMucTT, double? dai, double? rong, double? cao, int viTriDay, int thuTu,
            List<int> phongToDelete, List<int?> maPhongList, List<string> tenPhongList, List<List<IFormFile>> anhPhongFilesList, List<List<int>> dsaPhongToDeleteList)
        {
            ModelState.Remove("Tang");
            ModelState.Remove("UrlAnh"); // Loại bỏ xác thực ModelState cho ImageUrl
            if (id != canho.MaCanHo)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var existinCanHo = await _canhoRepository.GetByIdAsync(id);
                if (existinCanHo == null)
                {
                    return NotFound();
                }
                Console.WriteLine($"Update started for CanHo ID: {id}. Total rooms submitted: {tenPhongList?.Count ?? 0}. Total maPhongList: {maPhongList?.Count ?? 0}. Total anhPhongFilesList: {anhPhongFilesList?.Count ?? 0}");

                canho.MaHienTrang = maHienTrang;
                canho.MaMucTT = maMucTT;
                canho.Dai = dai;
                canho.Rong = rong;
                canho.Cao = cao;
                canho.ViTriDay = viTriDay;
                canho.ThuTu = thuTu; 
                // Xử lý ảnh đại diện (ImageUrl) - Chỉ cập nhật nếu có file mới
                if (urlAnh != null && urlAnh.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existinCanHo.UrlAnh))
                    {
                        var oldPath = Path.Combine("wwwroot", existinCanHo.UrlAnh.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    existinCanHo.UrlAnh = await SaveImage(urlAnh, "anhchinhcanho");
                }
                else
                {
                    existinCanHo.UrlAnh = existinCanHo.UrlAnh; // Giữ nguyên
                }
                // Xử lý xóa ảnh từ DSA_CanHoToDelete
                if (DSA_CanHoToDelete != null && DSA_CanHoToDelete.Any()) // Giữ nguyên logic
                {
                    foreach (var maAnh in DSA_CanHoToDelete) // maAnh giờ là int
                    {
                        var dsAnhToDelete = existinCanHo.DSA_CanHos?.FirstOrDefault(img => img.MaAnh == maAnh);
                        if (dsAnhToDelete != null)
                        {
                            var imagePath = Path.Combine("wwwroot", dsAnhToDelete.UrlAnh.TrimStart('/'));
                            if (System.IO.File.Exists(imagePath))
                            {
                                System.IO.File.Delete(imagePath);
                            }
                            await _dsAnhRepository.DeleteAsync(maAnh); // Gọi DeleteAsync với int
                        }
                    }
                    // Cập nhật lại danh sách DSA_CanHos sau khi xóa
                    existinCanHo.DSA_CanHos = existinCanHo.DSA_CanHos?.Where(img => !DSA_CanHoToDelete.Contains(img.MaAnh)).ToList() ?? new List<DSA_CanHo>();
                }
                // Xử lý thêm mới ảnh từ additionalImages
                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var dsAnh in additionalImages)
                    {
                        if (dsAnh != null && dsAnh.Length > 0)
                        {
                            var imagePath = await SaveImage(dsAnh, "dsanhcanho");
                            if (imagePath != null)
                            {
                                var dsAnhs = new DSA_CanHo
                                {
                                    UrlAnh = imagePath,
                                    MaCanHo = existinCanHo.MaCanHo
                                };
                                await _dsAnhRepository.AddAsync(dsAnhs);
                                existinCanHo.DSA_CanHos = existinCanHo.DSA_CanHos ?? new List<DSA_CanHo>();
                                existinCanHo.DSA_CanHos.Add(dsAnhs);
                            }
                        }
                    }
                }

                // Xử lý phòng (Phong và DSA_Phong)
                // Xóa phòng cần xóa
                if (phongToDelete != null && phongToDelete.Any())
                {
                    Console.WriteLine($"Deleting {phongToDelete.Count} rooms.");
                    foreach (var maPhong in phongToDelete)
                    {
                        var phongToDeleteObj = existinCanHo.Phongs?.FirstOrDefault(p => p.MaPhong == maPhong);
                        if (phongToDeleteObj != null)
                        {
                            // Xóa ảnh phòng (nếu có) - Copy list trước để tránh modify during enumeration
                            if (phongToDeleteObj.DSA_Phongs != null && phongToDeleteObj.DSA_Phongs.Any())
                            {
                                var dsaPhongsCopy = phongToDeleteObj.DSA_Phongs.ToList(); // Copy list
                                foreach (var dsAnh in dsaPhongsCopy) // Duyệt copy
                                {
                                    var imagePath = Path.Combine("wwwroot", dsAnh.UrlAnh.TrimStart('/'));
                                    if (System.IO.File.Exists(imagePath))
                                    {
                                        System.IO.File.Delete(imagePath);
                                    }
                                    await _dsaPhongRepository.DeleteAsync(dsAnh.MaAnh);
                                }
                                phongToDeleteObj.DSA_Phongs.Clear(); // Clear collection sau xóa
                            }
                            // Xóa phòng
                            await _phongRepository.DeleteAsync(maPhong);
                        }
                    }
                    // Cập nhật lại danh sách Phongs sau khi xóa
                    existinCanHo.Phongs = existinCanHo.Phongs?.Where(p => !phongToDelete.Contains(p.MaPhong)).ToList() ?? new List<Phong>();
                }

                // Xử lý cập nhật/thêm phòng
                if (tenPhongList != null && tenPhongList.Any())
                {
                    for (int i = 0; i < tenPhongList.Count; i++)
                    {
                        var tenPhong = tenPhongList[i]?.Trim();
                        if (string.IsNullOrEmpty(tenPhong)) continue;

                        var isNew = !(maPhongList != null && i < maPhongList.Count && maPhongList[i].HasValue);
                        var filesCount = anhPhongFilesList != null && i < anhPhongFilesList.Count ? anhPhongFilesList[i]?.Count ?? 0 : 0;
                        var deleteAnhCount = dsaPhongToDeleteList != null && i < dsaPhongToDeleteList.Count ? dsaPhongToDeleteList[i]?.Count ?? 0 : 0;
                        Console.WriteLine($"Processing room index {i}: Ten={tenPhong}, IsNew={isNew}, MaPhong={(maPhongList != null && i < maPhongList.Count ? maPhongList[i] : "null")}, FilesCount={filesCount}, DeleteAnhCount={deleteAnhCount}");

                        Phong phong;
                        if (!isNew)
                        {
                            // Phòng cũ: Cập nhật
                            phong = existinCanHo.Phongs?.FirstOrDefault(p => p.MaPhong == maPhongList[i].Value);
                            if (phong == null) continue;

                            phong.TenPhong = tenPhong;

                            // Xóa ảnh phòng cần xóa
                            var dsaToDelete = i < dsaPhongToDeleteList?.Count ? dsaPhongToDeleteList[i] : null;
                            if (dsaToDelete != null && dsaToDelete.Any())
                            {
                                Console.WriteLine($"Deleting {dsaToDelete.Count} images for existing Phong {phong.MaPhong}");
                                var dsaPhongsCopy = phong.DSA_Phongs?.ToList() ?? new List<DSA_Phong>(); // Copy để an toàn
                                foreach (var maAnh in dsaToDelete)
                                {
                                    var dsAnhToDelete = dsaPhongsCopy.FirstOrDefault(img => img.MaAnh == maAnh);
                                    if (dsAnhToDelete != null)
                                    {
                                        var imagePath = Path.Combine("wwwroot", dsAnhToDelete.UrlAnh.TrimStart('/'));
                                        if (System.IO.File.Exists(imagePath))
                                        {
                                            System.IO.File.Delete(imagePath);
                                        }
                                        await _dsaPhongRepository.DeleteAsync(maAnh);
                                    }
                                }
                                phong.DSA_Phongs = phong.DSA_Phongs?.Where(img => !dsaToDelete.Contains(img.MaAnh)).ToList() ?? new List<DSA_Phong>();
                            }

                            // Thêm ảnh mới cho phòng
                            var anhFiles = i < anhPhongFilesList?.Count ? anhPhongFilesList[i] : null;
                            if (anhFiles != null && anhFiles.Any())
                            {
                                phong.DSA_Phongs = phong.DSA_Phongs ?? new List<DSA_Phong>();
                                foreach (var file in anhFiles)
                                {
                                    if (file != null && file.Length > 0)
                                    {
                                        var imagePath = await SaveImage(file, "dsanhphong");
                                        var dsaPhong = new DSA_Phong
                                        {
                                            UrlAnh = imagePath,
                                            MaPhong = phong.MaPhong
                                        };
                                        Console.WriteLine($"Adding new DSA_Phong for existing Phong {phong.MaPhong}, Path={imagePath}");
                                        await _dsaPhongRepository.AddAsync(dsaPhong);
                                        phong.DSA_Phongs.Add(dsaPhong);
                                    }
                                }
                            }

                            await _phongRepository.UpdateAsync(phong);
                        }
                        else
                        {
                            // Phòng mới: Thêm
                            phong = new Phong
                            {
                                TenPhong = tenPhong,
                                MaCanHo = existinCanHo.MaCanHo,
                                TTHienThi = true,
                                TTDeXuat = false
                            };
                            await _phongRepository.AddAsync(phong);
                            Console.WriteLine($"Added new Phong with MaPhong={phong.MaPhong}");

                            // Thêm ảnh cho phòng mới
                            var anhFiles = i < anhPhongFilesList?.Count ? anhPhongFilesList[i] : null;
                            if (anhFiles != null && anhFiles.Any())
                            {
                                phong.DSA_Phongs = new List<DSA_Phong>();
                                foreach (var file in anhFiles)
                                {
                                    if (file != null && file.Length > 0)
                                    {
                                        var imagePath = await SaveImage(file, "dsanhphong");
                                        var dsaPhong = new DSA_Phong
                                        {
                                            UrlAnh = imagePath,
                                            MaPhong = phong.MaPhong
                                        };
                                        Console.WriteLine($"Adding new DSA_Phong for new Phong {phong.MaPhong}, Path={imagePath}");
                                        await _dsaPhongRepository.AddAsync(dsaPhong);
                                        phong.DSA_Phongs.Add(dsaPhong);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine($"No files for new room index {i}");
                            }

                            existinCanHo.Phongs = existinCanHo.Phongs ?? new List<Phong>();
                            existinCanHo.Phongs.Add(phong);
                        }
                    }
                }

                // Cập nhật thông tin căn hộ
                existinCanHo.TenCanHo = canho.TenCanHo;
                existinCanHo.Gia = canho.Gia;
                existinCanHo.MoTa = canho.MoTa;
                existinCanHo.MaTang = canho.MaTang;
                existinCanHo.ViTriDay = viTriDay; // THÊM MỚI
                existinCanHo.ThuTu = thuTu;
                existinCanHo.MaHienTrang = canho.MaHienTrang;
                existinCanHo.MaMucTT = canho.MaMucTT;
                existinCanHo.Dai = canho.Dai;
                existinCanHo.Rong = canho.Rong;
                existinCanHo.Cao = canho.Cao;
                existinCanHo.TTHienThi = canho.TTHienThi;
                existinCanHo.TTDeXuat = canho.TTDeXuat;
                existinCanHo.TamNhin = canho.TamNhin;
                await _canhoRepository.UpdateAsync(existinCanHo);
                Console.WriteLine("Update completed.");
                return RedirectToAction(nameof(Index));
            }
            // Nếu ModelState không hợp lệ, truyền lại dữ liệu
            await ganTangChoViewBag(canho.MaTang); // Gọi với selected
            await ganHienTrangChoViewBag(canho.MaHienTrang); // Gọi với selected
            await ganTTTTvaMucTTChoViewBag(canho.MaMucTT);
            return View(canho);
        }
        

     
        //--------------------------------------------------------------------------------------------------------------------------------------
        //ẩn danh sách căn hộ
        private async Task HideCanHosAsync(List<int> canhoMaCanHo)
        {
            foreach (var maCanHo in canhoMaCanHo)
            {
                var canho = await _canhoRepository.GetByIdAsync(maCanHo);
                if (canho != null)
                {
                    canho.TTHienThi = false;
                    await _canhoRepository.UpdateAsync(canho);
                }
            }
        }
        // Hiển thị form xác nhận xóa căn hộ
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var canho = await _canhoRepository.GetByIdAsync(id);
            if (canho == null)
            {
                return NotFound();
            }
            return View(canho);
        }
        // Xử lý xóa căn hộ
        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _canhoRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> CheckCanHoInHopDong(List<int> selectedCanHoMaCanHo)
        {
            Console.WriteLine("Selected IDs received: " + string.Join(", ", selectedCanHoMaCanHo));
            var allHopDongs = await _hopDongRepository.GetAllAsync();
            var result = new List<object>();
            for (int i = 0; i < selectedCanHoMaCanHo.Count; i++)
            {
                int maCanHo = selectedCanHoMaCanHo[i];
                var canho = await _canhoRepository.GetByIdAsync(maCanHo);
                bool hasHopDong = false;
                for (int j = 0; j < allHopDongs.Count(); j++)
                {
                    if (allHopDongs.ElementAt(j).MaCanHo == maCanHo)
                    {
                        hasHopDong = true;
                        break;
                    }
                }
                result.Add(new { maCanHo = canho.MaCanHo, tenCanHo = canho.TenCanHo, hasHopDong = hasHopDong });
            }
            Console.WriteLine("Result count: " + result.Count);
            for (int i = 0; i < result.Count; i++)
            {
                var item = (dynamic)result[i];
                Console.WriteLine($"Result[{i}]: maCanHo: {item.maCanHo}, tenCanHo: {item.tenCanHo}, HasHopDong: {item.hasHopDong}");
            }
            return Json(result);
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNhieuCanHo(List<int> selectedCanHoMaCanHo, bool isDelete = false)
        {
            if (selectedCanHoMaCanHo == null || selectedCanHoMaCanHo.Count == 0)
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một căn hộ để xử lý.";
                return RedirectToAction("Index");
            }
            var allHopDongs = await _hopDongRepository.GetAllAsync();
            var canhoToDelete = new List<int>();
            var canhoToHide = new List<int>();
            // Chia căn hộ thành 2 danh sách
            for (int i = 0; i < selectedCanHoMaCanHo.Count; i++)
            {
                int canhoMaCanHo = selectedCanHoMaCanHo[i];
                bool hasHopDong = false;
                for (int j = 0; j < allHopDongs.Count(); j++)
                {
                    if (allHopDongs.ElementAt(j).MaCanHo == canhoMaCanHo)
                    {
                        hasHopDong = true;
                        break;
                    }
                }
                if (hasHopDong)
                {
                    canhoToHide.Add(canhoMaCanHo);
                }
                else
                {
                    canhoToDelete.Add(canhoMaCanHo);
                }
            }
            // Xử lý theo nút được nhấn
            if (isDelete) // Nút "Xóa"
            {
                // Xóa các căn hộ không có hợp đồng
                for (int i = 0; i < canhoToDelete.Count; i++)
                {
                    await _canhoRepository.DeleteAsync(canhoToDelete[i]);
                }
                // Ẩn các căn hộ có hợp đồng
                for (int i = 0; i < canhoToHide.Count; i++)
                {
                    var canho = await _canhoRepository.GetByIdAsync(canhoToHide[i]);
                    if (canho != null)
                    {
                        canho.TTHienThi = false;
                        await _canhoRepository.UpdateAsync(canho);
                    }
                }
                if (canhoToDelete.Count > 0)
                {
                    TempData["Message"] = $"Đã xóa {canhoToDelete.Count} căn hộ không có hợp đồng.";
                }
                if (canhoToHide.Count > 0)
                {
                    TempData["Message"] = (TempData["Message"] ?? "") + $" Đã ẩn {canhoToHide.Count} căn hộ có hợp đồng.";
                }
            }
            else // Nút "Ẩn"
            {
                // Chỉ ẩn tất cả căn hộ được chọn
                for (int i = 0; i < selectedCanHoMaCanHo.Count; i++)
                {
                    var canho = await _canhoRepository.GetByIdAsync(selectedCanHoMaCanHo[i]);
                    if (canho != null)
                    {
                        canho.TTHienThi = false;
                        await _canhoRepository.UpdateAsync(canho);
                    }
                }
                TempData["Message"] = $"Đã ẩn {selectedCanHoMaCanHo.Count} căn hộ.";
            }
            return RedirectToAction("Index");
        }
        // Thay đổi trạng thái hiển thị
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool status, string chonTrangThai)
        {
            var canho = await _canhoRepository.GetByIdAsync(id);
            if (canho == null)
            {
                return Json(new { success = false, message = "Căn hộ không tồn tại." });
            }
            canho.TTHienThi = status;
            await _canhoRepository.UpdateAsync(canho);
            return Json(new { success = true });
        }
        //--------------------------------------------------------------------------------------------------------------------
        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> LayTangHienThi()
        {
            // Lấy tất cả tầng từ database
            var tatCaTang = (await _tangRepository.GetAllAsync()).ToList();
            var danhSachTang = new List<object>();
            // Duyệt qua từng tầng để lọc những tầng hiển thị
            for (int i = 0; i < tatCaTang.Count; i++)
            {
                if (tatCaTang[i].TTHienThi) // Chỉ lấy tầng có TrangThaiHienThi = true
                {
                    danhSachTang.Add(new
                    {
                        maTang = tatCaTang[i].MaTang,
                        tenTang = tatCaTang[i].TenTang
                    });
                }
            }
            return Json(danhSachTang);
        }


        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTang(string selectedCanHoMaCanHo, int newTangMaTang)
        {
            if (string.IsNullOrEmpty(selectedCanHoMaCanHo))//Kiểm tra dữ liệu đầu vào có rỗng không
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ để cập nhật." });
            }
            // Chuyển chuỗi ID thành danh sách số nguyên
            var danhSachMaCanHo = new List<int>();
            var mangId = selectedCanHoMaCanHo.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maCanHo))
                {
                    danhSachMaCanHo.Add(maCanHo);
                }
            }
            if (danhSachMaCanHo.Count == 0) //kiểm tra xem danh sách này có chứa bất kỳ ID nào hợp lệ hay không.
            {
                return Json(new { success = false, message = "Danh sách căn hộ không hợp lệ." });
            }
            // Kiểm tra tầng mới có tồn tại và đang hiển thị không (tránh tầng bị xoá trong quá trình đổi)
            var tangMoi = await _tangRepository.GetByIdAsync(newTangMaTang);
            if (tangMoi == null || !tangMoi.TTHienThi)
            {
                return Json(new { success = false, message = "Tầng được chọn không hợp lệ hoặc không hiển thị." });
            }
            // Cập nhật tầng cho từng căn hộ
            var updateCanHo = new List<object>();
            for (int i = 0; i < danhSachMaCanHo.Count; i++)
            {
                var canHo = await _canhoRepository.GetByIdAsync(danhSachMaCanHo[i]);
                if (canHo != null)
                {
                    var tangCu = await _tangRepository.GetByIdAsync(canHo.MaTang);
                    canHo.MaTang = newTangMaTang;
                    await _canhoRepository.UpdateAsync(canHo);
                    updateCanHo.Add(new
                    {
                        maCanHo = canHo.MaCanHo,
                        tenCanHo = canHo.TenCanHo,
                        tangCu = tangCu?.TenTang ?? "Không có",
                        tangMoi = tangMoi.TenTang
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật tầng cho {danhSachMaCanHo.Count} căn hộ.",
                updatedCanHo = updateCanHo
            });
        }


        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> LayHienTrangHienThi()
        {
            var tatCaHienTrang = (await _hienTrangRepository.GetAllAsync()).ToList();
            var danhSachHienTrang = new List<object>();
            for (int i = 0; i < tatCaHienTrang.Count; i++)
            {
                if (tatCaHienTrang[i].TTHienThi)
                {
                    danhSachHienTrang.Add(new
                    {
                        maHienTrang = tatCaHienTrang[i].MaHienTrang,
                        tenHienTrang = tatCaHienTrang[i].TenHienTrang
                    });
                }
            }
            return Json(danhSachHienTrang);
        }


        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHienTrang(string selectedCanHoMaCanHo, int? newHienTrangMaHienTrang)
        {
            if (string.IsNullOrEmpty(selectedCanHoMaCanHo))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ để cập nhật." });
            }
            var danhSachMaCanHo = new List<int>();
            var mangId = selectedCanHoMaCanHo.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maCanHo))
                {
                    danhSachMaCanHo.Add(maCanHo);
                }
            }
            if (danhSachMaCanHo.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách căn hộ không hợp lệ." });
            }
            // Kiểm tra hiện trạng mới có tồn tại và đang hiển thị không
            var hienTrangMoi = newHienTrangMaHienTrang.HasValue ? await _hienTrangRepository.GetByIdAsync(newHienTrangMaHienTrang.Value) : null;
            if (newHienTrangMaHienTrang.HasValue && (hienTrangMoi == null || !hienTrangMoi.TTHienThi))
            {
                return Json(new { success = false, message = "Hiện trạng được chọn không hợp lệ hoặc không hiển thị." });
            }
            var updateCanHo = new List<object>();
            for (int i = 0; i < danhSachMaCanHo.Count; i++)
            {
                var canHo = await _canhoRepository.GetByIdAsync(danhSachMaCanHo[i]);
                if (canHo != null)
                {
                    var hienTrangCu = await _hienTrangRepository.GetByIdAsync(canHo.MaHienTrang ?? 0);
                    canHo.MaHienTrang = newHienTrangMaHienTrang;
                    await _canhoRepository.UpdateAsync(canHo);
                    updateCanHo.Add(new
                    {
                        maCanHo = canHo.MaCanHo,
                        tenCanHo = canHo.TenCanHo,
                        hienTrangCu = hienTrangCu?.TenHienTrang ?? "Không có",
                        hienTrangMoi = newHienTrangMaHienTrang.HasValue ? hienTrangMoi.TenHienTrang : "Không có"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật hiện trạng cho {danhSachMaCanHo.Count} căn hộ.",
                updatedCanHo = updateCanHo
            });
        }


        [Authorize(Roles = SD.Role_Admin)]
        [HttpGet]
        public async Task<IActionResult> LayTTTTvaMucTTHienThi()
        {
            var tatCaTTTTvaMucTT = (await _ttttvaMucTTRepository.GetAllAsync()).ToList();
            var danhSachTTTTvaMucTT = new List<object>();
            for (int i = 0; i < tatCaTTTTvaMucTT.Count; i++)
            {
                if (tatCaTTTTvaMucTT[i].TTHienThi)
                {
                    danhSachTTTTvaMucTT.Add(new
                    {
                        maMucTT = tatCaTTTTvaMucTT[i].MaMucTT,
                        tenMucTT = tatCaTTTTvaMucTT[i].Ten + " - " + tatCaTTTTvaMucTT[i].MucDo + "%"
                    });
                }
            }
            return Json(danhSachTTTTvaMucTT);
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTTTTvaMucTT(string selectedCanHoMaCanHo, int? newMucTTMaMucTT)
        {
            if (string.IsNullOrEmpty(selectedCanHoMaCanHo))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ để cập nhật." });
            }
            var danhSachMaCanHo = new List<int>();
            var mangId = selectedCanHoMaCanHo.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maCanHo))
                {
                    danhSachMaCanHo.Add(maCanHo);
                }
            }
            if (danhSachMaCanHo.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách căn hộ không hợp lệ." });
            }
            // Kiểm tra TTTTvaMucTT mới có tồn tại và đang hiển thị không
            var ttttvaMucTTMoi = newMucTTMaMucTT.HasValue ? await _ttttvaMucTTRepository.GetByIdAsync(newMucTTMaMucTT.Value) : null;
            if (newMucTTMaMucTT.HasValue && (ttttvaMucTTMoi == null || !ttttvaMucTTMoi.TTHienThi))
            {
                return Json(new { success = false, message = "Thanh toán tối thiểu và mức thanh toán được chọn không hợp lệ hoặc không hiển thị." });
            }
            var updateCanHo = new List<object>();
            for (int i = 0; i < danhSachMaCanHo.Count; i++)
            {
                var canHo = await _canhoRepository.GetByIdAsync(danhSachMaCanHo[i]);
                if (canHo != null)
                {
                    var ttttvaMucTTCu = await _ttttvaMucTTRepository.GetByIdAsync(canHo.MaMucTT ?? 0);
                    canHo.MaMucTT = newMucTTMaMucTT;
                    await _canhoRepository.UpdateAsync(canHo);
                    updateCanHo.Add(new
                    {
                        maCanHo = canHo.MaCanHo,
                        tenCanHo = canHo.TenCanHo,
                        ttttvaMucTTCu = ttttvaMucTTCu != null ? ttttvaMucTTCu.Ten + " - " + ttttvaMucTTCu.MucDo + "%" : "Không có",
                        ttttvaMucTTMoi = newMucTTMaMucTT.HasValue ? ttttvaMucTTMoi.Ten + " - " + ttttvaMucTTMoi.MucDo + "%" : "Không có"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật thanh toán tối thiểu và mức thanh toán cho {danhSachMaCanHo.Count} căn hộ.",
                updatedCanHo = updateCanHo
            });
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(string selectedCanHoMaCanHo, bool newTrangThai)
        {
            if (string.IsNullOrEmpty(selectedCanHoMaCanHo))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ để cập nhật." });
            }
            var danhSachMaCanHo = new List<int>();
            var mangId = selectedCanHoMaCanHo.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maCanHo))
                {
                    danhSachMaCanHo.Add(maCanHo);
                }
            }
            if (danhSachMaCanHo.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách căn hộ không hợp lệ." });
            }
            var updateCanHo = new List<object>();
            for (int i = 0; i < danhSachMaCanHo.Count; i++)
            {
                var canHo = await _canhoRepository.GetByIdAsync(danhSachMaCanHo[i]);
                if (canHo != null)
                {
                    var trangThaiCu = canHo.TTHienThi;
                    canHo.TTHienThi = newTrangThai;
                    await _canhoRepository.UpdateAsync(canHo);
                    updateCanHo.Add(new
                    {
                        maCanHo = canHo.MaCanHo,
                        tenCanHo = canHo.TenCanHo,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newTrangThai ? "Bật" : "Tắt"
                    });
                }
            }
            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái cho {danhSachMaCanHo.Count} căn hộ.",
                updatedCanHo = updateCanHo
            });
        }

        // === TTDeXuat: Thay đổi 1 căn hộ ===
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDeXuatStatus(int id, bool status, string chonDeXuat)
        {
            var canho = await _canhoRepository.GetByIdAsync(id);
            if (canho == null)
            {
                return Json(new { success = false, message = "Căn hộ không tồn tại." });
            }
            canho.TTDeXuat = status;
            await _canhoRepository.UpdateAsync(canho);
            return Json(new { success = true });
        }

        // === TTDeXuat: Cập nhật nhiều căn hộ ===
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatDeXuat(string selectedCanHoMaCanHo, bool newDeXuat)
        {
            if (string.IsNullOrEmpty(selectedCanHoMaCanHo))
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ để cập nhật." });
            }

            var danhSachMaCanHo = new List<int>();
            var mangId = selectedCanHoMaCanHo.Split(',');
            for (int i = 0; i < mangId.Length; i++)
            {
                if (int.TryParse(mangId[i].Trim(), out int maCanHo))
                {
                    danhSachMaCanHo.Add(maCanHo);
                }
            }

            if (danhSachMaCanHo.Count == 0)
            {
                return Json(new { success = false, message = "Danh sách căn hộ không hợp lệ." });
            }

            var updateCanHo = new List<object>();
            for (int i = 0; i < danhSachMaCanHo.Count; i++)
            {
                var canHo = await _canhoRepository.GetByIdAsync(danhSachMaCanHo[i]);
                if (canHo != null)
                {
                    var trangThaiCu = canHo.TTDeXuat;
                    canHo.TTDeXuat = newDeXuat;
                    await _canhoRepository.UpdateAsync(canHo);
                    updateCanHo.Add(new
                    {
                        maCanHo = canHo.MaCanHo,
                        tenCanHo = canHo.TenCanHo,
                        trangThaiCu = trangThaiCu ? "Bật" : "Tắt",
                        trangThaiMoi = newDeXuat ? "Bật" : "Tắt"
                    });
                }
            }

            return Json(new
            {
                success = true,
                message = $"Đã cập nhật trạng thái đề xuất cho {danhSachMaCanHo.Count} căn hộ.",
                updatedCanHo = updateCanHo
            });
        }

    }
}