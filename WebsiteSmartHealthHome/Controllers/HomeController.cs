
/*Controller/HomeControllter.cs*/
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models;
using WebsiteSmartHealthHome.Models.NguoiDung;

using WebsiteSmartHealthHome.Services.AITuVan;
using WebsiteSmartHealthHome.Models.QuanLyBanner;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Models.QuanLyLienHe;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using WebsiteSmartHealthHome.Repositories.QLBanner;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;

namespace WebsiteSmartHealthHome.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly INguoiDungRepository _nguoiDungRepository;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IBannerQuangCaoRepository _bannerQuangCaoRepository;
        private readonly IDichVuRepository _dichVuRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly ICT_DichVuRepository _cTDichVuRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly IHD_HopDongRepository _hD_HopDongRepository;
        private readonly ILS_TTHDHDRepository _lS_TTHDHDRepository;
        private readonly ICT_ThanhToanRepository _cT_ThanhToanRepository;
        private readonly ILoaiTTHDRepository _loaiTTHDRepository;
        private readonly ICanHoRepository _canHoRepository;

        private readonly IEmailService _emailService;


        public HomeController(

            INguoiDungRepository nguoiDungRepository,
            UserManager<ThongTinNguoiDung> userManager,
            ApplicationDbContext context,
            IBannerQuangCaoRepository bannerQuangCaoRepository,
            IDichVuRepository dichVuRepository,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            IHD_DichVuRepository hdDichVuRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            ITrangThaiRepository trangThaiRepository,
            ICT_DichVuRepository cTDichVuRepository,
            IHD_HopDongRepository hD_HopDongRepository,
            ILS_TTHDHDRepository lS_TTHDHDRepository,
            ICT_ThanhToanRepository cT_ThanhToanRepository,
            ILoaiTTHDRepository loaiTTHDRepository,
            ICanHoRepository canHoRepository,
            IEmailService emailService)
        {
            _nguoiDungRepository = nguoiDungRepository;
            _dichVuRepository = dichVuRepository;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _cTDichVuRepository = cTDichVuRepository;
            _trangThaiRepository = trangThaiRepository;
            _hD_HopDongRepository = hD_HopDongRepository;
            _lS_TTHDHDRepository = lS_TTHDHDRepository;
            _loaiTTHDRepository = loaiTTHDRepository;
            _cT_ThanhToanRepository = cT_ThanhToanRepository;
            _canHoRepository = canHoRepository;
            _userManager = userManager;
            _context = context;
            _bannerQuangCaoRepository = bannerQuangCaoRepository;
            _emailService = emailService;
        }

        // Thêm các phương thức LienHe
        [HttpGet]
        public async Task<IActionResult> LienHe()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            return View(new LienHeViewModel());
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LienHe(LienHeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Vui lòng kiểm tra lại thông tin nhập." });
            }

            try
            {
                // Tạo nội dung email
                var emailContent = $@"<h2>Thông Tin Liên Hệ Từ Khách Hàng</h2>
                            <p><strong>Họ và Tên:</strong> {model.HoTen}</p>
                            <p><strong>Email:</strong> {model.Email}</p>
                            <p><strong>Số Điện Thoại:</strong> {model.SoDienThoai}</p>
                            <p><strong>Nội Dung:</strong> {model.NoiDung}</p>";

                // Gửi email đến admin
                await _emailService.GuiEmailAsync(
                    emailNguoiNhan: "phatdet2312@gmail.com",
                    tieuDe: "Tin Nhắn Liên Hệ Từ Website TechTrend",
                    noiDungHtml: emailContent
                );

                // Gửi email xác nhận đến khách hàng
                var confirmContent = $@"<h2>Cảm ơn bạn đã liên hệ với TechTrend!</h2>
                              <p>Xin chào {model.HoTen},</p>
                              <p>Chúng tôi đã nhận được tin nhắn của bạn và sẽ phản hồi trong thời gian sớm nhất.</p>
                              <p><strong>Thông tin bạn đã gửi:</strong></p>
                              <p><strong>Họ và Tên:</strong> {model.HoTen}</p>
                              <p><strong>Email:</strong> {model.Email}</p>
                              <p><strong>Số Điện Thoại:</strong> {model.SoDienThoai}</p>
                              <p><strong>Nội Dung:</strong> {model.NoiDung}</p>
                              <p>Trân trọng,<br>Đội ngũ TechTrend</p>";

                await _emailService.GuiEmailAsync(
                    emailNguoiNhan: model.Email,
                    tieuDe: "Xác Nhận Liên Hệ - TechTrend",
                    noiDungHtml: confirmContent
                );

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gửi email liên hệ.");
                return Json(new { success = false, message = "Có lỗi xảy ra khi gửi tin nhắn. Vui lòng thử lại." });
            }
        }


        public IActionResult BaoLoi()
        {
            return View();


        }




        // Hàm bất đồng bộ, không trả về giá trị (Task), chỉ lấy số lượng giỏ hàng
        private async Task LaySoLuongGioHang()
        {
            int soLuong = 0; //  số lượng mặc định là 0
            if (User.Identity.IsAuthenticated) // Kiểm tra đăng nhập chưa, nếu chưa SL=0
            {
                var user = await _userManager.GetUserAsync(User); // Lấy thông tin người dùng đang đăng nhập từ Identity, await đợi kết quả từ database
                if (user != null) // Kiểm tra xem lấy thông tin người dùng, nếu không soLuong = 0
                {
                    var khachHang = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.UserId == user.Id); // Tìm khách hàng trong bảng KhachHangs dựa trên Id của user, await đợi kết quả
                    if (khachHang != null) // Kiểm tra thấy khách hàng không, nếu không thì dừng, soLuong = 0
                    {
                        //var gioHang = await _context.GioHang.FirstOrDefaultAsync(g => g.MaKH == khachHang.MaKH); // Tìm giỏ hàng trong bảng GioHangs dựa trên MaKH của khách hàng, await đợi kết quả
                        //if (gioHang != null) // Kiểm tra có giỏ hàng không, nếu không thì dừng,soLuong = 0
                        //{
                        //soLuong = await _context.CTGioHang // Tính tổng số lượng từ bảng CTGioHangs
                        // .Where(ct => ct.MaGH == gioHang.MaGH) // Lọc các dòng có MaGH khớp với giỏ hàng của khách
                        // .SumAsync(ct => ct.SoLuongThem); // Cộng tất cả SoLuongThem trong các dòng lọc được, await đợi kết quả
                        // }
                    }
                }
            }
            ViewBag.SoLuongGioHang = soLuong; // Gán giá trị soLuong vào ViewBag 
        }


        private async Task DatHoTenVaoViewBag()
        {
            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var hoTen = await _nguoiDungRepository.GetHoTenByEmailAsync(email);
                ViewBag.HoTen = string.IsNullOrEmpty(hoTen) ? User.Identity.Name : hoTen;
                // Lấy AvatarUrl từ KhachHang
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var khachHang = await _context.KhachHang
                        .FirstOrDefaultAsync(kh => kh.UserId == user.Id);
                    if (khachHang != null)
                    {
                        ViewBag.AvatarUrl = khachHang.AvatarUrl;
                    }
                }
            }
            await LaySoLuongGioHang(); // Gọi để lấy số lượng
        }


        [HttpGet]
        // Trang chủ: Hiển thị nội dung giới thiệu và 4 sản phẩm đề xuất
        public async Task<IActionResult> Index()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
          

            // Xáo trộn danh sách sản phẩm đề xuất
            var random = new Random();
            // sanPhamsDeXuat = sanPhamsDeXuat.OrderBy(x => random.Next()).ToList();

            // Lấy danh sách ảnh quảng cáo từ cơ sở dữ liệu
            var bannerQuangCaos = await _bannerQuangCaoRepository.GetAllAsync();

            // Xáo trộn danh sách ảnh quảng cáo
            bannerQuangCaos = bannerQuangCaos.OrderBy(x => random.Next()).ToList();

            // Tạo ViewModel cho banner
            var bannerViewModel = new HomeBannerViewModel
            {
                // SanPhamsDeXuat = sanPhamsDeXuat.ToList(),
                BannerQuangCao = bannerQuangCaos.ToList()
            };

            // Truyền ViewModel vào ViewBag
            ViewBag.BannerViewModel = bannerViewModel;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LayCanHoNoiBatJson()
        {
            var canHoNoiBat = await _canHoRepository.GetAllAsync();
            var layCanHoHop = canHoNoiBat
                .Where(ch => ch.TTHienThi && ch.TTDeXuat)
                .OrderBy(ch => ch.ThuTu)
                .Take(8)
                .ToList();

            var result = layCanHoHop.Select(ch => new
            {
                ch.MaCanHo,
                ch.TenCanHo,
                ch.UrlAnh,
                GiaBan = ch.Gia ?? 0,
                GiaThue = ch.GiaThue ?? 0,
                Dai = ch.Dai,
                Rong = ch.Rong,
                cao = ch.Cao,
                SoPhong = ch.Phongs?.Count ?? 0,
                View = ch.TamNhin ?? "Không xác định",
                ToaNha = ch.Tang?.ToaNha?.TenToaNha ?? "Chưa xác định",
                Tang = ch.Tang?.TenTang ?? "Chưa xác định",
                IsHot = ch.TTDeXuat && (ch.Gia < 10_000_000_000), // dưới 10 tỷ → HOT
                IsNew = ch.HienTrang?.TenHienTrang?.Contains("Mới") == true
            }).ToList();

            return Json(new { success = true, data = result });
        }



        /*___________________________________________ Xử lý hiển thị index____________________________________________________*/



        /*___________________________________________ Xử lý thanh tìm kiếm____________________________________________________*/


        // Action SearchSuggestions: Trả về gợi ý thu nhỏ khi gõ ký tự
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term, string chonDanhMuc = "", int? chonKho = null, string sapXepGia = "macDinh")
        {
            // Lấy tất cả sản phẩm từ database và chuyển thành List
            //var sanphams = (await _sanphamRepository.GetAllAsync()).ToList();

            // Chỉ lấy sản phẩm có TTHienThi = true
            // sanphams = sanphams.Where(p => p.TTHienThi).ToList();

            // Lọc theo danh mục
            int maDM = 0;
            bool coTheLocDanhMuc = false;
            if (!string.IsNullOrEmpty(chonDanhMuc))
            {
                bool toanSo = true;
                for (int i = 0; i < chonDanhMuc.Length; i++)
                {
                    if (!char.IsDigit(chonDanhMuc[i]))
                    {
                        toanSo = false;
                        break;
                    }
                }
                if (toanSo)
                {
                    maDM = int.Parse(chonDanhMuc);
                    coTheLocDanhMuc = true;
                }
            }
            if (coTheLocDanhMuc)
            {
                // sanphams = sanphams.Where(p => p.MaDM == maDM).ToList();
            }

            // Lọc theo kho
            if (chonKho.HasValue)
            {
                //var sanPhamTheoKho = await _sanphamRepository.GetByMaKhoAsync(chonKho.Value);
                // sanphams = sanphams.Where(p => sanPhamTheoKho.Any(sp => sp.MaSP == p.MaSP)).ToList();
            }

            // Sắp xếp theo giá
            if (sapXepGia == "thapDenCao")
            {
                //sanphams = sanphams.OrderBy(p => p.Gia).ToList();
            }
            else if (sapXepGia == "caoDenThap")
            {
                // sanphams = sanphams.OrderByDescending(p => p.Gia).ToList();
            }

            // Chuyển từ khóa thành chữ thường
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();

            // Duyệt qua từng sản phẩm
            /*
            for (int i = 0; i < sanphams.Count; i++)
            {
                int diem = TinhSoKyTuKhop(sanphams[i], tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new
                    {
                        maSP = sanphams[i].MaSP,
                        tenSP = sanphams[i].TenSP,
                        urlAnh = sanphams[i].UrlAnh,
                        gia = sanphams[i].Gia
                    });
                    diemSo.Add(diem);
                }
            }
            */

            // Sắp xếp gợi ý theo điểm giảm dần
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

            // Lấy tối đa 3 gợi ý
            var ketQua = new List<object>();
            for (int i = 0; i < 3 && i < goiY.Count; i++)
            {
                ketQua.Add(goiY[i]);
            }

            return Json(ketQua);
        }

        // Hàm tính số từ khớp (dùng cho tìm kiếm chính khi nhấn Enter)


        /*
        // Hàm tính số ký tự khớp (dùng cho gợi ý thu nhỏ)
        private int TinhSoKyTuKhop(SanPham sanPham, string tuKhoa)
        {
            // Khởi tạo biến đếm số ký tự khớp
            int soKyTuKhop = 0;
            // Lấy tên sản phẩm, chuyển thành chữ thường, nếu null thì dùng chuỗi rỗng
            var tenSanPham = sanPham.TenSP?.ToLower() ?? "";
            // Lấy mô tả sản phẩm, chuyển thành chữ thường, nếu null thì dùng chuỗi rỗng
            var moTaSanPham = sanPham.MoTa?.ToLower() ?? "";
            // Chia từ khóa thành các từ riêng lẻ
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Duyệt qua từng từ trong từ khóa
            foreach (var tu in tuKhoaArray)
            {
                // Nếu từ nằm trong tên sản phẩm
                if (tenSanPham.Contains(tu))
                    soKyTuKhop += tu.Length * 2; // Tên khớp, cộng điểm gấp đôi độ dài từ
                // Nếu từ nằm trong mô tả sản phẩm
                else if (moTaSanPham.Contains(tu))
                    soKyTuKhop += tu.Length; // Mô tả khớp, cộng điểm bằng độ dài từ
            }
            // Trả về tổng điểm
            return soKyTuKhop;
        }
        private int TinhSoTuKhop(SanPham sanPham, string[] mangTuKhoa)
        {
            int soTuKhop = 0;
            var tenSanPham = (" " + (sanPham.TenSP?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var moTaSanPham = (" " + (sanPham.MoTa?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tuKhoa in mangTuKhoa)
            {
                if (tenSanPham.Contains(tuKhoa))
                    soTuKhop += 2;
                else if (moTaSanPham.Contains(tuKhoa))
                    soTuKhop += 1;
            }
            return soTuKhop;
        }
        */






        /*------------------------------------------------------------------------------------------------------*/
        [HttpPost]
        public async Task<IActionResult> ChatWithGeMini(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return Json(new { success = false, message = "Vui lòng nhập câu hỏi." });
            }

            var grokService = HttpContext.RequestServices.GetService<GeminiService>();
            var response = await grokService.GetGrokResponseAsync(message);
            return Json(new { success = true, response });
        }
        /*------------------------------------------------------------------------------------------------------*/
        private async Task<string> ConvertKHxToTenKHAsync(string noiDung)
        {
            if (string.IsNullOrEmpty(noiDung) || !noiDung.StartsWith("@KH"))
                return noiDung;

            var match = System.Text.RegularExpressions.Regex.Match(noiDung, @"^@KH(\d+)\s");
            if (!match.Success)
                return noiDung;

            int maKH = int.Parse(match.Groups[1].Value);
            var khachHang = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.MaKH == maKH);
            if (khachHang == null)
                return noiDung;

            string tenKH = khachHang.TenKH ?? "Unknown";
            // Bọc tag trong span với class "user-tag"
            return $"<span class='user-tag'>@{tenKH}</span> {noiDung.Substring(match.Length).Trim()}";
        }

        private async Task<string> ConvertTenKHToKHxAsync(string noiDung)
        {
            if (string.IsNullOrEmpty(noiDung) || !noiDung.StartsWith("@"))
                return noiDung;

            // Trích xuất tên khách hàng sau @
            var match = System.Text.RegularExpressions.Regex.Match(noiDung, @"^@([^\s]+(?:\s+[^\s]+)*)\s");
            if (!match.Success)
                return noiDung;

            string tenKH = match.Groups[1].Value;
            var khachHang = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.TenKH == tenKH);
            if (khachHang == null)
                return noiDung;

            // Thay @TenKH bằng @KHx
            return $"@KH{khachHang.MaKH} {noiDung.Substring(match.Length).Trim()}";
        }


        public IActionResult Privacy()
        {
            LaySoLuongGioHang().GetAwaiter().GetResult(); // Gọi đồng bộ vì Privacy không async
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            LaySoLuongGioHang().GetAwaiter().GetResult(); // Gọi đồng bộ
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [HttpGet]
        public IActionResult KeepAlive()
        {
            // Không cần trả gì, chỉ cần request đến là đủ
            return Ok(); // 200 OK
        }



        public async Task<IActionResult> DichVu()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan(); // ← Dùng repo chuẩn

            if (!(ViewBag.DaCoHopDong == true))
            {
                return View("BaoLoi"); // Trang báo lỗi bạn đã có
            }

            ViewData["Title"] = "Dịch Vụ Cư Dân";
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetDichVuJson()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new List<object>());

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new List<object>());

            // Lấy hợp đồng đang có hiệu lực để biết căn hộ
            var hopDongHienTai = await _hopDongRepository.GetAllAsync();
            var hopDong = hopDongHienTai
                .Where(hd => hd.MaKH == khachHang.MaKH && hd.TrạngThaiHD == true)
                .FirstOrDefault();

            if (hopDong == null)
                return Json(new List<object>()); // Không có hợp đồng → không có dịch vụ

            var maCanHo = hopDong.MaCanHo;

            // Lấy kỳ hiện tại (ví dụ: kỳ mới nhất)
            var kyHienTai = await _context.Ky.OrderByDescending(k => k.MaKy).FirstOrDefaultAsync();
            var maKy = kyHienTai?.MaKy ?? 1;

            var dichVus = await _dichVuRepository.GetAllAsync();
            var chuaThanhToanDict = await _cTDichVuRepository.GetSoHoaDonChuaThanhToanAsync(khachHang.MaKH);

            var result = dichVus
                .Where(d => d.TTHienThi)
                .Select(d => new
                {
                    d.MaDV,
                    d.TenDV,
                    tTHienThi = d.TTHienThi,
                    d.UrlIcon,
                    soHoaDonChuaThanhToan = chuaThanhToanDict.ContainsKey(d.MaDV) ? chuaThanhToanDict[d.MaDV] : 0,
                    maCanHo = maCanHo,
                    maKy = maKy
                })
                .ToList();

            return Json(result);
        }

        private async Task KiemTraQuyenTruyCapChucNangChoCuDan()
        {
            if (!User.Identity.IsAuthenticated)
            {
                ViewBag.DaCoHopDong = false;
                return;
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                ViewBag.DaCoHopDong = false;
                return;
            }

            try
            {
                var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
                if (khachHang == null)
                {
                    ViewBag.DaCoHopDong = false;
                    return;
                }


                var tatCaHopDong = await _hopDongRepository.GetAllAsync();
                var coHopDong = tatCaHopDong.Any(hd => hd.MaKH == khachHang.MaKH && hd.TrạngThaiHD == true);

                ViewBag.DaCoHopDong = coHopDong;
            }
            catch
            {
                ViewBag.DaCoHopDong = false;
            }
        }



        [HttpGet]
        public async Task<IActionResult> HoaDonDichVu()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            if (!(ViewBag.DaCoHopDong == true))
            {
                return View("BaoLoi");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetHoaDonDichVuJson(int? maTrangThai = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);

            // LẤY DỮ LIỆU TRỰC TIẾP BẰNG AWAIT – KHÔNG CẦN .ToListAsync()
            var hoaDons = await _hdDichVuRepository.GetByMaKHAsync(khachHang.MaKH);


            if (maTrangThai.HasValue)
            {
                var hoaDonCoTrangThai = await _lsTTHDDVRepository.GetMaHDDVCoTrangThaiMoiNhatAsync(maTrangThai.Value);
                hoaDons = hoaDons.Where(hd => hoaDonCoTrangThai.Contains(hd.MaHDDV));
            }

            var result = hoaDons.Select(hd => new
            {
                maHDDV = hd.MaHDDV,
                ngayThanhToan = hd.NgayThanhToan,
                tenPTTT = hd.PTTT?.TenPT,
                tongTien = hd.CT_HDDVs?.Sum(ct => ct.SL * ct.DonGia),
                soMuc = hd.CT_HDDVs?.Count ?? 0,
                tenCanHo = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.TenCanHo ?? "?",
                tenTang = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.Tang?.TenTang ?? "?",
                tenToa = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.Tang?.ToaNha?.TenToaNha ?? "?",

                chiTiet = hd.CT_HDDVs?.Select(ct => new
                {
                    tenDV = ct.CT_DichVu?.DichVu?.TenDV ?? "Không xác định",
                    tenKy = ct.CT_DichVu?.ky?.TenKy ?? "Không xác định",
                    ct.SL,
                    ct.DonGia
                }),

                lichSu = hd.LS_TTHDDVs?
                    .OrderByDescending(ls => ls.ThoiGianThayDoi)
                    .Select(ls => new
                    {
                        tenTrangThai = ls.TrangThai?.TenTT,
                        ls.ThoiGianThayDoi,
                        ls.GhiChu
                    })
                    .ToList()
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachTrangThaiHoaDon()
        {
            var trangThaiList = await _trangThaiRepository.GetAllAsync();
            var result = trangThaiList.Select(tt => new
            {
                maTT = tt.MaTT,
                tenTT = tt.TenTT
            }).OrderBy(x => x.tenTT);

            return Json(result);
        }



        [HttpGet]
        public async Task<IActionResult> HoaDonHopDong()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            if (!(ViewBag.DaCoHopDong == true))
            {
                return View("BaoLoi");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetHoaDonHopDongJson(int? maTrangThai = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);

            var hoaDons = await _hD_HopDongRepository.GetByMaKHAsync(khachHang.MaKH); // Lấy theo khách hàng hiện tại

            if (maTrangThai.HasValue)
            {
                var hoaDonCoTrangThai = await _lS_TTHDHDRepository.GetMaHDHDCoTrangThaiMoiNhatAsync(maTrangThai.Value);
                hoaDons = hoaDons.Where(hd => hoaDonCoTrangThai.Contains(hd.MaHDHD));
            }

            var result = hoaDons.Select(hd => new
            {
                maHDHD = hd.MaHDHD,
                ngayThanhToan = hd.NgayThanhToan,
                tenPTTT = hd.PTTT?.TenPT,
                tongTien = hd.CT_HDHDs?.Sum(ct => ct.SL * ct.DonGia),
                soMuc = hd.CT_HDHDs?.Count ?? 0,
                tenCanHo = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.TenCanHo ?? "?",
                tenTang = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.Tang?.TenTang ?? "?",
                tenToa = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.Tang?.ToaNha?.TenToaNha ?? "?",
                chiTiet = hd.CT_HDHDs?.Select(ct => new
                {
                    tenLoaiTT = ct.CT_ThanhToan?.LoaiTTHD?.TenLoaiTT ?? "Hợp đồng",
                    tenKyTT = ct.CT_ThanhToan?.kyTT?.TenKyTT ?? "Không xác định",
                    ct.SL,
                    ct.DonGia
                }),
                lichSu = hd.LS_TTHDHDs?
                    .OrderByDescending(ls => ls.ThoiGianThayDoi)
                    .Select(ls => new
                    {
                        tenTrangThai = ls.TrangThai?.TenTT,
                        ls.ThoiGianThayDoi,
                        ls.GhiChu
                    })
                    .ToList()
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachTrangThaiHoaDonHopDong()
        {
            var trangThaiList = await _trangThaiRepository.GetAllAsync();
            var result = trangThaiList.Select(tt => new
            {
                maTT = tt.MaTT,
                tenTT = tt.TenTT
            }).OrderBy(x => x.tenTT);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> ThanhToanHopDong()
        {
            await DatHoTenVaoViewBag();
            await KiemTraQuyenTruyCapChucNangChoCuDan();
            if (!(ViewBag.DaCoHopDong == true))
            {
                return View("BaoLoi");
            }
            ViewData["Title"] = "Hợp Đồng Cư Dân";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetThanhToanHopDongJson()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new List<object>());

            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new List<object>());

            // Lấy hợp đồng hiện tại để biết căn hộ
            var hopDong = await _hopDongRepository.GetHopDongHienTaiCuaKhachHangAsync(khachHang.MaKH);
            if (hopDong == null) return Json(new List<object>());

            var maCanHo = hopDong.MaCanHo;

            // Lấy kỳ mới nhất
            var kyHienTai = await _context.KyTT.OrderByDescending(k => k.MaKyTT).FirstOrDefaultAsync();
            var maKyTT = kyHienTai?.MaKyTT ?? 1;

            // Lấy tất cả LoaiTTHD đang hiển thị
            var loaiTTHDs = await _loaiTTHDRepository.GetAllAsync();

            // Lấy số hóa đơn chưa thanh toán
            var chuaThanhToanDict = await _cT_ThanhToanRepository.GetSoHoaDonChuaThanhToanAsync(khachHang.MaKH);

            var result = loaiTTHDs
                .Where(l => l.TTHienThi) // ← QUAN TRỌNG: phải có điều kiện này!
                .Select(l => new
                {
                    maLoaiTT = l.MaLoaiTT,
                    tenLoaiTT = l.TenLoaiTT,
                    tTHienThi = l.TTHienThi,
                    urlIcon = l.UrlIcon ?? "",
                    soHoaDonChuaThanhToan = chuaThanhToanDict.ContainsKey(l.MaLoaiTT) ? chuaThanhToanDict[l.MaLoaiTT] : 0,
                    maCanHo = maCanHo,
                    maKyTT = maKyTT
                })
                .ToList();

            return Json(result);
        }



        [HttpGet]
        public async Task<IActionResult> LayBannerThongBaoJson()
        {
            var banners = await _bannerQuangCaoRepository.GetAllAsync();
            var danhSach = banners
                .Where(b => b.TTHienThi)
                .OrderBy(b => Guid.NewGuid()) // Xáo trộn ngẫu nhiên
                .Take(5) // Lấy tối đa 5 banner
                .Select(b => new
                {
                    b.UrlAnh,
                    b.MoTa,
                    b.GhiChu,
                    b.UrlDichDen
                })
                .ToList();

            return Json(new { success = true, data = danhSach });
        }

        
    }





}