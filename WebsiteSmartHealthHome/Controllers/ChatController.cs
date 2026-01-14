//Controller/ChatController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyBanBe;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBanBe;
using WebsiteSmartHealthHome.Repositories.QLChat;
using WebsiteSmartHealthHome.Models.QuanLyChat;
using WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan;
using Microsoft.AspNetCore.SignalR;
using WebsiteSmartHealthHome.Services.Hubs;
namespace WebsiteSmartHealthHome.Controllers
{
    [Authorize] // Chỉ người đăng nhập mới vào được
    public class ChatController : Controller
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager; // Quản lý user
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IKhachHangRepository _khachHangRepository; // Repo cho KhachHang
        private readonly ILapChatRepository _lapChatRepository;
        private readonly ICT_LapChatRepository _ctLapChatRepository;
        private readonly IBanBeRepository _banBeRepository; // Repo cho BanBe
        private readonly ITinNhanRepository _tinNhanRepository;
        private readonly IFileChatRepository _fileChatRepository;
        private readonly ILS_TaiFileRepository _lsTaiFileRepository;
        public ChatController(
            UserManager<ThongTinNguoiDung> userManager,
             ApplicationDbContext context,
             IHubContext<ChatHub> hubContext,
            IKhachHangRepository khachHangRepository,
            ILapChatRepository lapChatRepository,
            ICT_LapChatRepository ctLapChatRepository,
            IBanBeRepository banBeRepository,
            ITinNhanRepository tinNhanRepository,
            IFileChatRepository fileChatRepository,
            ILS_TaiFileRepository lsTaiFileRepository)
        {
            _userManager = userManager;
            _context = context;
            _hubContext = hubContext;
            _khachHangRepository = khachHangRepository;
            _lapChatRepository = lapChatRepository;
            _ctLapChatRepository = ctLapChatRepository;
            _banBeRepository = banBeRepository;
            _tinNhanRepository = tinNhanRepository;
            _fileChatRepository = fileChatRepository;
            _lsTaiFileRepository = lsTaiFileRepository;
        }
        [HttpGet]
        public async Task<IActionResult> LayDanhSachBanBeAjax(int loai = 0)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });
            int maKH = khachHang.MaKH;
            List<KhachHang> danhSach = new List<KhachHang>();
            if (loai == 0) // Tất cả bạn bè (TrangThai = true)
            {
                var banBeList = await _banBeRepository.LayDanhSachBanBeCuaKhachHangAsync(maKH);
                for (int i = 0; i < banBeList.Count(); i++)
                {
                    var banBe = banBeList.ElementAt(i);
                    if (banBe.MaKHGui == maKH)
                        danhSach.Add(banBe.KhachHangNhan);
                    else
                        danhSach.Add(banBe.KhachHangGui);
                }
            }
            if (loai == 1) // Tất cả bạn bè đang online
            {
                var banBeList = await _banBeRepository.LayDanhSachBanBeCuaKhachHangAsync(maKH);
                for (int i = 0; i < banBeList.Count(); i++)
                {
                    var banBe = banBeList.ElementAt(i);
                    KhachHang LayBBOnline = null;
                    if (banBe.MaKHGui == maKH)
                    {
                        LayBBOnline = banBe.KhachHangNhan;
                        //danhSach.Add(banBe.KhachHangNhan);
                    }
                    else
                    {
                        LayBBOnline = banBe.KhachHangGui;
                        //danhSach.Add(banBe.KhachHangGui);
                    }
                    if (LayBBOnline.User.TrangThaiHoatDong)
                    {
                        danhSach.Add(LayBBOnline);
                    }
                }
            }
            else if (loai == 2) // Yêu cầu đã gửi (MaKHGui = maKH && TrangThai = false)
            {
                var yeuCauList = await _banBeRepository.LayYeuCauDaGuiAsync(maKH);
                for (int i = 0; i < yeuCauList.Count(); i++)
                {
                    danhSach.Add(yeuCauList.ElementAt(i).KhachHangNhan);
                }
            }
            else if (loai == 3) // Yêu cầu kết bạn (MaKHNhan = maKH && TrangThai = false)
            {
                var yeuCauList = await _banBeRepository.LayYeuCauKetBanAsync(maKH);
                for (int i = 0; i < yeuCauList.Count(); i++)
                {
                    danhSach.Add(yeuCauList.ElementAt(i).KhachHangGui);
                }
            }
            var result = danhSach.Select(kh => new
            {
                maKH = kh.MaKH,
                tenKH = kh.TenKH,
                avatarUrl = kh.AvatarUrl ?? "/images/avatars/default.jpg",
                userId = kh.User.Id,
                online = kh.User.TrangThaiHoatDong,
                laBanBe = loai == 0 || loai == 1 // Chỉ bạn bè (loai 0,1) mới là bạn bè
            });
            return Json(new { success = true, data = result });
        }
        [HttpGet]
        public async Task<IActionResult> LayDanhSachTroChuyenAjax(string tab = "all")
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });
            int maKH = khachHang.MaKH;
            var danhSachLapChat = await _lapChatRepository.LayDanhSachLapChatCuaKhachHangAsync(maKH);

            

            if (tab == "all")
            {
                // TAB TẤT CẢ: LỌC THEO TRẠNG THÁI XOÁ TIN NHẮN
                danhSachLapChat = danhSachLapChat.Where(lc =>
                    lc.CT_LapChats.Any(ctlc => ctlc.MaKH == maKH && ctlc.TTHienThi)
                );
            }



            var result = new List<object>();
            for (int i = 0; i < danhSachLapChat.Count(); i++)
            {
                var lapChat = danhSachLapChat.ElementAt(i);
                var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(lapChat.MaLapChat);
                string tenHienThi = "";
                string avatarUrl = "/images/avatars/default.jpg";
                bool laNhom = thanhVien.Count() > 2;
                string userIdTheoDoi = null;
                bool hienThiTrangThai = false; // Chỉ hiện chấm khi là bạn bè
                if (laNhom)
                {
                    // Nhóm: luôn hiện trạng thái (vì tất cả thành viên đã là bạn bè)
                    tenHienThi = lapChat.Ten;
                    if (string.IsNullOrEmpty(tenHienThi))
                    {
                        var tenDauTien = new List<string>();
                        for (int j = 0; j < thanhVien.Count() && j < 3; j++)
                        {
                            var tv = thanhVien.ElementAt(j);
                            if (tv.MaKH != maKH)
                                tenDauTien.Add(tv.KhachHang.TenKH);
                        }
                        tenHienThi = "Nhóm: " + string.Join(", ", tenDauTien) + (thanhVien.Count() > 3 ? ",..." : "");
                    }
                    userIdTheoDoi = string.Join(",", thanhVien.Where(tv => tv.MaKH != maKH).Select(tv => tv.KhachHang.User.Id));
                    hienThiTrangThai = true; // Nhóm: luôn hiện
                }
                else
                {
                    // Chat 1-1: chỉ hiện nếu là bạn bè
                    var nguoiKia = thanhVien.FirstOrDefault(tv => tv.MaKH != maKH);
                    if (nguoiKia != null)
                    {
                        // Kiểm tra có phải bạn bè không
                        var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(maKH, nguoiKia.MaKH);
                        bool laBanBe = banBe != null && banBe.TrangThai;
                        tenHienThi = nguoiKia.Ten ?? nguoiKia.KhachHang.TenKH;
                        avatarUrl = nguoiKia.KhachHang.AvatarUrl ?? "/images/avatars/default.jpg";
                        if (laBanBe)
                        {
                            userIdTheoDoi = nguoiKia.KhachHang.User.Id;
                            hienThiTrangThai = true;
                        }
                    }
                }
                // === LẤY TIN NHẮN MỚI NHẤT ===
                var tinMoiNhat = await _tinNhanRepository.LayTinNhanMoiNhatAsync(lapChat.MaLapChat);
                string preview = "Chưa có tin nhắn";
                string? tenNguoiGui = "Ai đó"; // mặc định
                var ctBanThan = thanhVien.FirstOrDefault(tv => tv.MaKH == maKH);
                int soTinChuaDoc = 0;

                if (tinMoiNhat != null)
                {
                    // === LẤY TÊN NGƯỜI GỬI ===
                    var ctNguoiGui = thanhVien.FirstOrDefault(tv => tv.MaKH == tinMoiNhat.MaKH);
                    if (ctNguoiGui != null)
                    {
                        var tenGoiNho = ctNguoiGui.Ten?.Trim();
                        var tenKH = ctNguoiGui.KhachHang.TenKH?.Trim();
                        tenNguoiGui = !string.IsNullOrEmpty(tenGoiNho) && tenGoiNho != "Chưa đặt"
                            ? tenGoiNho
                            : tenKH;

                        // Nếu là chính mình → "Bạn"
                        if (tinMoiNhat.MaKH == maKH)
                            tenNguoiGui = "Bạn";
                    }

                    // === NỘI DUNG XEM TRƯỚC ===
                    if (!string.IsNullOrEmpty(tinMoiNhat.NoiDung))
                    {
                        preview = tinMoiNhat.NoiDung.Length > 40
                            ? tinMoiNhat.NoiDung.Substring(0, 37) + "..."
                            : tinMoiNhat.NoiDung;
                    }
                    else
                    {
                        var files = await _fileChatRepository.LayFileTheoTinNhanAsync(tinMoiNhat.MaTin);
                        if (files.Any())
                        {
                            var dsAnh = files.Count(f => new[] { "jpg", "jpeg", "png", "gif", "webp" }.Contains(f.LoaiFile));
                            var dsVideo = files.Count(f => new[] { "mp4", "webm", "ogg" }.Contains(f.LoaiFile));
                            var dsFile = files.Count() - dsAnh - dsVideo;

                            if (dsAnh > 0)
                                preview = dsAnh == 1 ? "Ảnh" : $"Ảnh ({dsAnh})";
                            else if (dsVideo > 0)
                                preview = dsVideo == 1 ? "Video" : $"Video ({dsVideo})";
                            else
                                preview = dsFile == 1 ? "File đính kèm" : $"File ({dsFile})";
                        }
                    }

                }

                if (ctBanThan != null && ctBanThan.NgayDocTin.HasValue)
                {
                    soTinChuaDoc = await _tinNhanRepository.DemTinNhanChuaDocAsync(
                        lapChat.MaLapChat, ctBanThan.NgayDocTin.Value);
                }
                else if (ctBanThan != null)
                {
                    // Chưa từng đọc → đếm tất cả
                    soTinChuaDoc = await _tinNhanRepository.DemTinNhanAsync(lapChat.MaLapChat);
                }


                var thoiGianMoiNhat = tinMoiNhat?.NgayGui ?? thanhVien
                    .Where(tv => tv.MaKH == maKH)
                    .Select(tv => tv.NgayThemThanhVien)
                    .FirstOrDefault();

                result.Add(new
                {
                    maLapChat = lapChat.MaLapChat,
                    tenHienThi,
                    avatarUrl,
                    laNhom,
                    thoiGian = thoiGianMoiNhat.ToString("HH:mm dd/MM"),
                    soThanhVien = thanhVien.Count(),
                    userId = userIdTheoDoi,
                    hienThiTrangThai,
                    soTinChuaDoc,
                    tenNguoiGui,
                    preview // ← TRẢ VỀ TIN MỚI NHẤT
                });
            }
            return Json(new { success = true, data = result });
        }
        // Action Index: Hiển thị trang chat, lấy danh sách bạn bè của user hiện tại
        public async Task<IActionResult> Index(string tuKhoaTimKiem = "")
        {
            // Bước 1: Lấy thông tin user hiện tại từ Identity
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(); // Không tìm thấy user, trả về lỗi
            }
            // Bước 2: Lấy MaKH của user hiện tại từ bảng KhachHang
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null)
            {
                return NotFound(); // Không tìm thấy khách hàng, trả về lỗi
            }
            int maKH = khachHang.MaKH;
            // Bước 3: Lấy danh sách bản ghi BanBe của khách hàng này (bạn bè, TrangThai = true)
            var danhSachBanBe = await _banBeRepository.LayDanhSachBanBeCuaKhachHangAsync(maKH);
            // Bước 4: Từ danh sách BanBe, lấy danh sách KhachHang bạn bè (sử dụng mảng để lưu)
            var danhSachBanBeKhachHang = new List<KhachHang>();
            for (int i = 0; i < danhSachBanBe.Count(); i++)
            {
                var banBe = danhSachBanBe.ElementAt(i);
                // Nếu user là người gửi, lấy người nhận làm bạn
                if (banBe.MaKHGui == maKH)
                {
                    danhSachBanBeKhachHang.Add(banBe.KhachHangNhan);
                }
                // Nếu user là người nhận, lấy người gửi làm bạn
                else
                {
                    danhSachBanBeKhachHang.Add(banBe.KhachHangGui);
                }
            }
            /*
            // === YÊU CẦU ĐÃ GỬI (MaKHGui = maKH && TrangThai = false) ===
            var yeuCauDaGui = await _banBeRepository.LayYeuCauDaGuiAsync(maKH);
            var danhSachYeuCauDaGui = new List<KhachHang>();
            for (int i = 0; i < yeuCauDaGui.Count(); i++)
            {
                danhSachYeuCauDaGui.Add(yeuCauDaGui.ElementAt(i).KhachHangNhan);
            }
        
            // === YÊU CẦU KẾT BẠN (MaKHNhan = maKH && TrangThai = false) ===
            var yeuCauKetBan = await _banBeRepository.LayYeuCauKetBanAsync(maKH);
            var danhSachYeuCauKetBan = new List<KhachHang>();
            for (int i = 0; i < yeuCauKetBan.Count(); i++)
            {
                danhSachYeuCauKetBan.Add(yeuCauKetBan.ElementAt(i).KhachHangGui);
            }
        
            */
            // Bước 5: Nếu có từ khóa tìm kiếm, lọc danh sách bạn bè (giống thuật toán tìm kiếm của ToaNha)
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<KhachHang>();
                var diemSo = new List<int>();
                // Duyệt qua từng bạn bè và tính điểm khớp
                for (int i = 0; i < danhSachBanBeKhachHang.Count; i++)
                {
                    int diem = TinhSoTuKhop(danhSachBanBeKhachHang[i], tuKhoaArray);
                    if (diem > 0)
                    {
                        ketQuaTimKiem.Add(danhSachBanBeKhachHang[i]);
                        diemSo.Add(diem);
                    }
                }
                // Sắp xếp theo điểm giảm dần (vòng lặp for giống ToaNha)
                for (int i = 0; i < ketQuaTimKiem.Count - 1; i++)
                {
                    for (int j = i + 1; j < ketQuaTimKiem.Count; j++)
                    {
                        if (diemSo[i] < diemSo[j])
                        {
                            var tempBan = ketQuaTimKiem[i];
                            ketQuaTimKiem[i] = ketQuaTimKiem[j];
                            ketQuaTimKiem[j] = tempBan;
                            var tempDiem = diemSo[i];
                            diemSo[i] = diemSo[j];
                            diemSo[j] = tempDiem;
                        }
                    }
                }
                // Nếu có kết quả, truyền ketQuaTimKiem; nếu không, thông báo và giữ list gốc
                if (ketQuaTimKiem.Count > 0)
                {
                    ViewBag.DanhSachBanBe = ketQuaTimKiem;
                }
                else
                {
                    ViewBag.KetQuaTimKiem = "Không tìm thấy bạn bè liên quan.";
                    ViewBag.DanhSachBanBe = danhSachBanBeKhachHang.Take(3).ToList(); // Gợi ý 3 bạn bè gần nhất
                }
            }
            else
            {
                ViewBag.DanhSachBanBe = danhSachBanBeKhachHang;
            }
            ViewData["tuKhoaTimKiem"] = tuKhoaTimKiem; // Giữ từ khóa để hiển thị trong input
            return View();
        }
        // Action SearchSuggestions: Trả về gợi ý thu nhỏ khi gõ ký tự (giống ToaNha)
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term)
        {
            // Bước 1: Lấy danh sách bạn bè của user hiện tại (tái sử dụng hàm phụ)
            var danhSachBanBeKhachHang = await LayDanhSachBanBeCuaUserHienTaiAsync();
            // Bước 2: Chuyển từ khóa thành chữ thường
            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();
            // Bước 3: Duyệt qua từng bạn bè và tính điểm khớp (giống ToaNha)
            for (int i = 0; i < danhSachBanBeKhachHang.Count; i++)
            {
                int diem = TinhSoKyTuKhop(danhSachBanBeKhachHang[i], tuKhoa);
                if (diem > 0)
                {
                    goiY.Add(new
                    {
                        maKH = danhSachBanBeKhachHang[i].MaKH,
                        tenKH = danhSachBanBeKhachHang[i].TenKH,
                        avatarUrl = danhSachBanBeKhachHang[i].AvatarUrl ?? "/images/avatars/default.jpg",
                        userId = danhSachBanBeKhachHang[i].User.Id, // Thêm userId
                        online = danhSachBanBeKhachHang[i].User.TrangThaiHoatDong, // Thêm trạng thái online
                        laBanBe = true // Chỉ gợi ý bạn bè
                    });
                    diemSo.Add(diem);
                }
            }
            // Bước 4: Sắp xếp gợi ý theo điểm giảm dần (vòng lặp for giống ToaNha)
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
            // Bước 5: Lấy tối đa 3 gợi ý và trả về JSON
            var ketQua = new List<object>();
            for (int i = 0; i < 3 && i < goiY.Count; i++)
            {
                ketQua.Add(goiY[i]);
            }
            return Json(ketQua);
        }
        // Hàm phụ: Tính số từ khớp cho tìm kiếm chính (giống ToaNha)
        private int TinhSoTuKhop(KhachHang khachHang, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var tenKH = (" " + (khachHang.TenKH?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tuKhoa in tuKhoaArray)
            {
                if (tenKH.Contains(tuKhoa))
                {
                    soTuKhop += 2; // Nhân 2 để ưu tiên khớp tên
                }
            }
            return soTuKhop;
        }
        // Hàm phụ: Tính số ký tự khớp cho gợi ý (giống ToaNha)
        private int TinhSoKyTuKhop(KhachHang khachHang, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var tenKH = khachHang.TenKH?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (var tu in tuKhoaArray)
            {
                if (tenKH.Contains(tu))
                {
                    soKyTuKhop += tu.Length * 2; // Nhân 2 để ưu tiên
                }
            }
            return soKyTuKhop;
        }
        // Hàm phụ: Lấy danh sách bạn bè
        // của user hiện tại (tái sử dụng trong Index và SearchSuggestions)//////////////////////////////////////////////////
        private async Task<List<KhachHang>> LayDanhSachBanBeCuaUserHienTaiAsync()
        {
            // Lấy user hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return new List<KhachHang>(); // Trả list rỗng nếu không tìm thấy
            }
            // Lấy MaKH
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null)
            {
                return new List<KhachHang>();
            }
            // Lấy list BanBe
            var danhSachBanBe = await _banBeRepository.LayDanhSachBanBeCuaKhachHangAsync(khachHang.MaKH);
            // Chuyển thành list KhachHang bạn bè
            var danhSachBanBeKhachHang = new List<KhachHang>();
            for (int i = 0; i < danhSachBanBe.Count(); i++)
            {
                var banBe = danhSachBanBe.ElementAt(i);
                if (banBe.MaKHGui == khachHang.MaKH)
                {
                    danhSachBanBeKhachHang.Add(banBe.KhachHangNhan);
                }
                else
                {
                    danhSachBanBeKhachHang.Add(banBe.KhachHangGui);
                }
            }
            return danhSachBanBeKhachHang;
        }
        [HttpGet]
        public async Task<IActionResult> LayTrangThaiHoatDongBanBe(DateTime? lastCheck = null)
        {
            // Lấy user hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });
            // Lấy danh sách bạn bè
            var danhSachBanBe = await _banBeRepository.LayDanhSachBanBeCuaKhachHangAsync(khachHang.MaKH);
            var danhSachBanBeId = new List<string>();
            for (int i = 0; i < danhSachBanBe.Count(); i++)
            {
                var banBe = danhSachBanBe.ElementAt(i);
                string userId = banBe.MaKHGui == khachHang.MaKH
                    ? banBe.KhachHangNhan.User.Id
                    : banBe.KhachHangGui.User.Id;
                danhSachBanBeId.Add(userId);
            }
            // Lấy user từ danh sách bạn bè
            var users = await _userManager.Users
                .Where(u => danhSachBanBeId.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.TrangThaiHoatDong,
                    u.ThoiGianOffline
                })
                .ToListAsync();
            // Nếu không có lastCheck → trả hết
            if (!lastCheck.HasValue)
            {
                var result = users.Select(u => new
                {
                    userId = u.Id,
                    online = u.TrangThaiHoatDong
                });
                return Json(new { success = true, data = result, serverTime = DateTime.Now });
            }
            // Chỉ trả những user có thay đổi
            var changed = users
                .Where(u => u.ThoiGianOffline > lastCheck.Value)
                .Select(u => new
                {
                    userId = u.Id,
                    online = u.TrangThaiHoatDong
                })
                .ToList();
            return Json(new
            {
                success = true,
                data = changed,
                serverTime = DateTime.Now,
                hasChange = changed.Any()
            });
        }
        [HttpGet]
        public async Task<IActionResult> LayTrangThaiThanhVienNhom()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });
            int maKH = khachHang.MaKH;
            var lapChats = await _lapChatRepository.LayDanhSachLapChatCuaKhachHangAsync(maKH);
            var userIds = new HashSet<string>();
            foreach (var lapChat in lapChats)
            {
                var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(lapChat.MaLapChat);
                if (thanhVien.Count() > 2) // Chỉ nhóm
                {
                    foreach (var tv in thanhVien)
                    {
                        if (tv.MaKH != maKH)
                            userIds.Add(tv.KhachHang.User.Id);
                    }
                }
            }
            if (!userIds.Any()) return Json(new { success = true, data = new List<object>() });
            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.TrangThaiHoatDong })
                .ToListAsync();
            var result = users.Select(u => new
            {
                userId = u.Id,
                online = u.TrangThaiHoatDong
            });
            return Json(new { success = true, data = result });
        }
        // Tìm bạn bằng SĐT//////////////////////////////////////////////////////////////
        [HttpGet]
        public async Task<IActionResult> TimBanBeBangSDT(string sdt)
        {
            if (string.IsNullOrEmpty(sdt))
            {
                return Json(new { success = false, message = "Vui lòng nhập số điện thoại." });
            }
            // Tìm user bằng SDT
            var userTimDuoc = await _userManager.Users
                .FirstOrDefaultAsync(u => u.SDT == sdt);
            if (userTimDuoc == null)
                return Json(new { success = false, message = "Không tìm thấy người dùng với số điện thoại này." });
            // Lấy KhachHang
            var khTimDuoc = await _khachHangRepository.GetByUserIdAsync(userTimDuoc.Id);
            if (khTimDuoc == null)
                return Json(new { success = false, message = "Người dùng chưa có hồ sơ khách hàng." });
            // Lấy user hiện tại
            var userHienTai = await _userManager.GetUserAsync(User);
            var khHienTai = await _khachHangRepository.GetByUserIdAsync(userHienTai.Id);
            //kiểm tra chặn kết bạn chính mình
            if (khTimDuoc.MaKH == khHienTai.MaKH)
            {
                return Json(new { success = false, message = "Không thể kết bạn với chính mình" });
            }
            // Kiểm tra có bản ghi BanBe không
            var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khHienTai.MaKH, khTimDuoc.MaKH);
            return Json(new
            {
                success = true,
                khachHang = new
                {
                    maKH = khTimDuoc.MaKH,
                    tenKH = khTimDuoc.TenKH,
                    avatarUrl = khTimDuoc.AvatarUrl ?? "/images/avatars/default.jpg",
                    online = userTimDuoc.TrangThaiHoatDong
                },
                laBanBe = banBe != null,
                trangThai = banBe?.TrangThai ?? false,
                laGui = banBe != null && banBe.MaKHGui == khHienTai.MaKH
            });
        }
        // Hành động: Gửi kết bạn
        [HttpPost]
        public async Task<IActionResult> HanhDongGuiKetBan(int maKHNhan)
        {
            var user = await _userManager.GetUserAsync(User);
            var khGui = await _khachHangRepository.GetByUserIdAsync(user.Id);
            // Kiểm tra có bản ghi BanBe không
            var kiemTraBanBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khGui.MaKH, maKHNhan);
            //ngăn tạo 2 bản ghi bạn bè
            if (kiemTraBanBe != null)
            {
                return Ok();
            }
            var banBe = new BanBe
            {
                MaKHGui = khGui.MaKH,
                MaKHNhan = maKHNhan,
                NgayGui = DateTime.Now,
                TrangThai = false
            };
            await _banBeRepository.ThemAsync(banBe);
            return Ok();
        }
        // Hành động: Đồng ý kết bạn
        [HttpPost]
        public async Task<IActionResult> HanhDongDongYKetBan(int maKHNhan)
        {
            var user = await _userManager.GetUserAsync(User);
            var khNhan = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khNhan.MaKH, maKHNhan);
            if (banBe != null && !banBe.TrangThai)
            {
                banBe.TrangThai = true;
                banBe.NgayDongY = DateTime.Now;
                await _banBeRepository.CapNhatAsync(banBe);
            }
            return Ok();
        }
        // Hành động: Xóa bản ghi (hủy, đã gửi, hủy kết bạn)
        [HttpPost]
        public async Task<IActionResult> HanhDongXoaBanGhi(int maKHNhan)
        {
            var user = await _userManager.GetUserAsync(User);
            var khHienTai = await _khachHangRepository.GetByUserIdAsync(user.Id);
            await _banBeRepository.XoaAsync(khHienTai.MaKH, maKHNhan);
            return Ok();
        }
        /// <summary>
        /// /////////////////////////////////////////////////////////////
        ///
        [HttpPost]
        public async Task<IActionResult> TaoNhomChat(
            string? tenNhom,
            [FromForm] int[] danhSachMaKH,
            [FromForm] bool laTaoNhom = false)//phân biệt gửi từ đâu để cho phép tạo nhóm 1-1, nhóm nhiều
        {
            if (danhSachMaKH == null || danhSachMaKH.Length == 0)
                return Json(new { thanhCong = false, thongDiep = "Vui lòng chọn ít nhất một người." });
            // PHÂN BIỆT: Nếu là tạo nhóm thật → yêu cầu >= 2 người
            if (laTaoNhom && danhSachMaKH.Length < 2)
                return Json(new { thanhCong = false, thongDiep = "Nhóm cần ít nhất 2 bạn (ngoài bạn)." });
            // Nếu là chat 1-1 → cho phép 1 người
            if (!laTaoNhom && danhSachMaKH.Length != 1)
                return Json(new { thanhCong = false, thongDiep = "Chỉ được chọn 1 người để trò chuyện riêng." });
            var user = await _userManager.GetUserAsync(User);
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null)
                return Json(new { thanhCong = false, thongDiep = "Không tìm thấy thông tin người dùng." });
            tenNhom = string.IsNullOrWhiteSpace(tenNhom) ? null : tenNhom.Trim();
            var lapChat = new LapChat
            {
                MaKH = khachHang.MaKH,
                Ten = tenNhom,
                NgayTao = DateTime.Now,
                TTHienThi = true
            };
            var nhomMoi = await _lapChatRepository.ThemAsync(lapChat);
            var ctNguoiTao = new CT_LapChat
            {
                MaLapChat = nhomMoi.MaLapChat,
                MaKH = khachHang.MaKH,
                NgayThemThanhVien = DateTime.Now,
                TTHienThi = true
            };
            await _ctLapChatRepository.ThemThanhVienAsync(ctNguoiTao);
            foreach (var maKH in danhSachMaKH)
            {
                var ctThanhVien = new CT_LapChat
                {
                    MaLapChat = nhomMoi.MaLapChat,
                    MaKH = maKH,
                    NgayThemThanhVien = DateTime.Now,
                    TTHienThi = true
                };
                await _ctLapChatRepository.ThemThanhVienAsync(ctThanhVien);
            }
            return Json(new
            {
                thanhCong = true,
                thongDiep = "Nhóm chat đã được tạo thành công!",
                maLapChat = nhomMoi.MaLapChat // ← TRẢ VỀ MA LAP CHAT MỚI
            });
        }
        [HttpGet]
        public async Task<IActionResult> LayChiTietTroChuyenAjax(int? maLapChat, bool isAo = false, int? maKHNhan = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });
            if (isAo && maKHNhan.HasValue)
            {
                // === TẠO DỮ LIỆU ẢO ===
                var khNhan = await _khachHangRepository.GetByIdAsync(maKHNhan.Value);
                if (khNhan == null) return Json(new { success = false });
                // KIỂM TRA CÓ PHẢI BẠN BÈ KHÔNG
                var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khachHang.MaKH, maKHNhan.Value);
                bool laBanBe = banBe != null && banBe.TrangThai;
                var maLapChatAo = -maKHNhan.Value; // ID âm để phân biệt
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        maLapChat = maLapChatAo,
                        tenHienThi = khNhan.TenKH,
                        avatarUrl = khNhan.AvatarUrl ?? "/images/avatars/default.jpg",
                        laNhom = false,
                        userId = khNhan.User.Id,
                        hienThiTrangThai = laBanBe,
                        online = khNhan.User.TrangThaiHoatDong
                    }
                });
            }
            // === CHAT THẬT ===
            if (!maLapChat.HasValue) return Json(new { success = false });
            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat.Value);
            if (lapChat == null) return Json(new { success = false });
            var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat.Value);
            var nguoiKia = thanhVien.FirstOrDefault(tv => tv.MaKH != khachHang.MaKH);
            string tenHienThi = "";
            string avatarUrl = "/images/avatars/default.jpg";
            bool laNhom = thanhVien.Count() > 2;
            string userIdTheoDoi = null;
            bool hienThiTrangThai = false;
            if (laNhom)
            {
                tenHienThi = lapChat.Ten;
                if (string.IsNullOrEmpty(tenHienThi))
                {
                    var tenDauTien = new List<string>();
                    for (int j = 0; j < thanhVien.Count() && j < 3; j++)
                    {
                        var tv = thanhVien.ElementAt(j);
                        if (tv.MaKH != khachHang.MaKH)
                            tenDauTien.Add(tv.KhachHang.TenKH);
                    }
                    tenHienThi = "Nhóm: " + string.Join(", ", tenDauTien) + (thanhVien.Count() > 3 ? ",..." : "");
                }
                userIdTheoDoi = string.Join(",", thanhVien.Where(tv => tv.MaKH != khachHang.MaKH).Select(tv => tv.KhachHang.User.Id));
                hienThiTrangThai = true;
            }
            else if (nguoiKia != null)
            {
                var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khachHang.MaKH, nguoiKia.MaKH);
                bool laBanBe = banBe != null && banBe.TrangThai;
                tenHienThi = nguoiKia.Ten ?? nguoiKia.KhachHang.TenKH;
                avatarUrl = nguoiKia.KhachHang.AvatarUrl ?? "/images/avatars/default.jpg";
                if (laBanBe)
                {
                    userIdTheoDoi = nguoiKia.KhachHang.User.Id;
                    hienThiTrangThai = true;
                }
            }
            return Json(new
            {
                success = true,
                data = new
                {
                    maLapChat = maLapChat.Value,
                    tenHienThi,
                    avatarUrl,
                    laNhom,
                    userId = userIdTheoDoi,
                    hienThiTrangThai,
                    online = nguoiKia?.KhachHang?.User?.TrangThaiHoatDong ?? false
                }
            });
        }
        [HttpGet]
        public async Task<IActionResult> KiemTraChat1vs1(int maKHNhan)
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { success = false });
            // Tìm trong danh sách trò chuyện
            var lapChats = await _lapChatRepository.LayDanhSachLapChatCuaKhachHangAsync(kh.MaKH);
            foreach (var lc in lapChats)
            {
                var tv = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(lc.MaLapChat);
                if (tv.Count() == 2)
                {
                    var ma1 = tv.First().MaKH;
                    var ma2 = tv.Last().MaKH;
                    if ((ma1 == kh.MaKH && ma2 == maKHNhan) || (ma1 == maKHNhan && ma2 == kh.MaKH))
                    {
                        return Json(new { success = true, maLapChat = lc.MaLapChat });
                    }
                }
            }
            return Json(new { success = false });
        }
        /// </summary>
        /// <returns></returns>
        //========================================================================================
        [HttpGet]
        public async Task<IActionResult> LayMaKHDangNhap()
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            return Json(new { success = true, maKH = kh?.MaKH });
        }
        [HttpGet]
        public async Task<IActionResult> LayTinNhanAjax(int maLapChat, int maKH, int skip = 0, int take = 10)
        {
            var user = await _userManager.GetUserAsync(User);
            var currentKH = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (currentKH == null || currentKH.MaKH != maKH)
                return Json(new { success = false, message = "Không có quyền truy cập." });

            var tinNhanList = await _tinNhanRepository.LayTinNhanTheoLapChatAsync(maLapChat, skip, take, currentKH.MaKH);
            return Json(new { success = true, data = tinNhanList });
        }


        [HttpPost]
        [RequestSizeLimit(1024 * 1024 * 1024)] // 1GB
        [RequestFormLimits(MultipartBodyLengthLimit = 1024 * 1024 * 1024)]
        public async Task<IActionResult> UploadFilesVaTaoTinNhan([FromForm] int maLapChat, [FromForm] string? noiDung, [FromForm] List<IFormFile> files)
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return BadRequest();
            noiDung = string.IsNullOrWhiteSpace(noiDung) ? null : noiDung.Trim();
            // Tạo tin nhắn trước
            var tinNhan = new TinNhan
            {
                MaLapChat = maLapChat,
                MaKH = kh.MaKH,
                NoiDung = noiDung,
                NgayGui = DateTime.Now
            };
            await _tinNhanRepository.ThemTinNhanAsync(tinNhan);
            // Xử lý file
            // Thay danhSachFile → trả về 3 mảng riêng
            var danhSachAnh = new List<FileChat>();
            var danhSachVideo = new List<FileChat>();
            var danhSachFile = new List<FileChat>();
            if (files != null && files.Count > 0)
            {
                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        var duongDan = await LuuFileChat(file);
                        var fileChat = new FileChat
                        {
                            MaTin = tinNhan.MaTin,
                            TenFile = file.FileName,
                            LoaiFile = Path.GetExtension(file.FileName).TrimStart('.').ToLower(),
                            KichThuoc = file.Length,
                            DuongDan = duongDan,
                            TrangThai = true
                        };
                        await _fileChatRepository.ThemFileAsync(fileChat);
                        // PHÂN LOẠI
                        if (file.ContentType.StartsWith("image/"))
                            danhSachAnh.Add(fileChat);
                        else if (file.ContentType.StartsWith("video/"))
                            danhSachVideo.Add(fileChat);
                        else
                            danhSachFile.Add(fileChat);
                    }
                }
            }
            // Trả về MaTin để JS gửi qua SignalR
            return Ok(new { maTin = tinNhan.MaTin });
        }
        private async Task<string> LuuFileChat(IFormFile file)
        {
            var maFile = DateTime.Now.Ticks + "_" + Path.GetFileName(file.FileName);
            var folder = Path.Combine("wwwroot", "uploads", "chat");
            Directory.CreateDirectory(folder);
            var duongDan = Path.Combine(folder, maFile);
            var duongDanWeb = $"/uploads/chat/{maFile}";
            using (var stream = new FileStream(duongDan, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return duongDanWeb;
        }

        [HttpGet]
        public async Task<IActionResult> LayThongTinChiTiet(int? maLapChat, int? maKHNhan = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });
            var khachHang = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (khachHang == null) return Json(new { success = false });

            string tenHienThi = null;//mặc định tên sẽ là null
            
           
            if (maLapChat!= null  && maKHNhan != null)//đệ quy có thêm maKHNhan mới vào đây được,
                                                      //lần 1 ko đc vào bắt buộc lấy tenkh cho chat ảo
            {
                var layTatCa = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat.Value);
                var nguoiKiaCT = layTatCa.FirstOrDefault(tv => tv.MaKH == maKHNhan);

                if (nguoiKiaCT != null && !string.IsNullOrWhiteSpace(nguoiKiaCT.Ten))
                {
                    tenHienThi = nguoiKiaCT.Ten; // ƯU TIÊN TÊN GỢI NHỚ
                }
            }

            // Trường hợp chat ảo
            if (maKHNhan.HasValue)// chat ảo vào bình thường
                                  //đệ quy lấy thông tin người kia trong nhóm
            {
                var khNhan = await _khachHangRepository.GetByIdAsync(maKHNhan.Value);
                if (khNhan == null) return Json(new { success = false });
                var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khachHang.MaKH, maKHNhan.Value);
                var laBanBe = banBe != null && banBe.TrangThai;
                if (tenHienThi == null)//
                {
                    tenHienThi = khNhan.TenKH; // không có tên gợi nhớ thì lấy tên khách hàng
                }
                

               

                var thongTin = new
                {
                    laNhom = false,
                    ten = tenHienThi,
                    maKH = khNhan.MaKH,
                    avatarUrl = khNhan.AvatarUrl ?? "/images/avatars/default.jpg",
                    sdt = laBanBe ? khNhan.DTKH : null,
                    ngaySinh = laBanBe ? khNhan.NgaySinhKH?.ToString("dd/MM/yyyy") : null,
                    banBeTu = banBe?.NgayDongY?.ToString("dd/MM/yyyy") ?? null,
                    online = khNhan.User.TrangThaiHoatDong,
                    laBanBe = laBanBe,
                    soTinNhan = await _tinNhanRepository.DemTinNhanTheoNguoiTrongLapChatAsync(maLapChat, khachHang.MaKH) +
                                await _fileChatRepository.DemFileTheoNguoiTrongLapChatAsync(maLapChat, khachHang.MaKH)
                };
                return Json(new { success = true, data = thongTin }); //đệ quy gặp tại đây ngưng
            }



            // Trường hợp nhóm
            if (!maLapChat.HasValue)
            {
                return Json(new { success = false });
            }

            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat.Value);
            if (lapChat == null)
            {
                return Json(new { success = false });
            }

            var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat.Value);
            var laNhom = thanhVien.Count() > 2;
            if (!laNhom)
            {
                var nguoiKia = thanhVien.FirstOrDefault(tv => tv.MaKH != khachHang.MaKH);
                if (nguoiKia == null)
                {
                    return Json(new { success = false });
                }
                return await LayThongTinChiTiet(maLapChat, nguoiKia.MaKH);//đệ quy cho chat 1-1
            }



            // Nhóm
            var thanhVienList = new List<object>();
            foreach (var tv in thanhVien)
            {
                //if (tv.MaKH == khachHang.MaKH) continue;
                var banBe = await _banBeRepository.KiemTraBanGhiBanBEAsync(khachHang.MaKH, tv.MaKH);
                var laBanBe = banBe != null && banBe.TrangThai;
                thanhVienList.Add(new
                {
                    maLapChat = tv.MaLapChat,
                    maKH = tv.MaKH,
                    ten = tv.KhachHang.TenKH ?? null,
                    tenGoiNho = tv.Ten,
                    avatarUrl = tv.KhachHang.AvatarUrl ?? "/images/avatars/default.jpg",
                    laBanBe,
                    daGui = banBe != null && !banBe.TrangThai && banBe.MaKHGui == khachHang.MaKH,
                    choDongY = banBe != null && !banBe.TrangThai && banBe.MaKHNhan == khachHang.MaKH,
                    ngayVaoNhom = tv.NgayThemThanhVien.ToString("dd/MM/yyyy"),
                    soTinGui = await _tinNhanRepository.DemTinNhanTheoNguoiTrongLapChatAsync(maLapChat.Value, tv.MaKH) +
                               await _fileChatRepository.DemFileTheoNguoiTrongLapChatAsync(maLapChat.Value, tv.MaKH)
                });
            }


            var thongTinNhom = new
            {
                maLapChat = lapChat.MaLapChat,
                laNhom = true,
                maKH = lapChat.MaKH,
                ten = lapChat.Ten ?? "Nhóm chat",//dùng cho nhóm nhiều thành viên
                avatarUrl = lapChat.AvatarNhom ?? "/images/avatars/group.jpg",
                ngayTao = lapChat.NgayTao.ToString("dd/MM/yyyy"),
                tongTinNhan = await _tinNhanRepository.DemTinNhanAsync(maLapChat.Value) +
                              await _fileChatRepository.DemFileTrongLapChatAsync(maLapChat.Value),
                thanhVien = thanhVienList,
                ngayVaoNhomCuaBan = thanhVien.First(tv => tv.MaKH == khachHang.MaKH).NgayThemThanhVien.ToString("dd/MM/yyyy"),
                soTinGuiCuaBan = await _tinNhanRepository.DemTinNhanTheoNguoiTrongLapChatAsync(maLapChat.Value, khachHang.MaKH) +
                                 await _fileChatRepository.DemFileTheoNguoiTrongLapChatAsync(maLapChat.Value, khachHang.MaKH)
            };
            return Json(new { success = true, data = thongTinNhom });
        }

        //=========================================================================================




        [HttpPost]
        public async Task<IActionResult> XoaTinNhanCuaToi(int maLapChat)
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng." });

            var ct = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
            var banThan = ct.FirstOrDefault(x => x.MaKH == kh.MaKH);
            if (banThan == null) return Json(new { thanhCong = false });

            banThan.NgayXoaTin = DateTime.Now;
            banThan.TTHienThi = false;
            await _ctLapChatRepository.CapNhatAsync(banThan);

            // Kiểm tra tất cả có xoá không
            //NẾU CÓ THÌ TỨC AI CŨNG XOÁ, ĐỂ TỐI ƯU CSDL KHI KHÔNG CẦN THIẾT LƯU
            var tatCaDaXoa = ct.All(x => x.NgayXoaTin != null);
            if (tatCaDaXoa)
            {
                var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
                lapChat.NgayTat = DateTime.Now;//CẬP NHẬT NGÀY BẮT ĐẦU ĐÉM THỜI GIAN XOÁ
                                               //KHÔNG TẮT TTHIENTHI Vì không phải xoá nhóm hoàn toàn
                await _lapChatRepository.CapNhatAsync(lapChat);
            }

            return Json(new { thanhCong = true, thongDiep = "Đã xoá tin nhắn!" });
        }

        [HttpPost]
        public async Task<IActionResult> XoaNhomHoanToan(int maLapChat)
        {
            // DEBUG 1: Log maLapChat nhận được
            System.Diagnostics.Debug.WriteLine($"[DEBUG] XoaNhomHoanToan - maLapChat = {maLapChat}");

            if (maLapChat <= 0)//KIỂM TRA NHÓM ẢO/NHÓM HỢP LỆ
            {
               
                return Json(new { thanhCong = false, thongDiep = "Nhóm không hợp lệ!" });
            }


            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
            if (lapChat.MaKH != kh.MaKH)//KIỂM TRA CHỦ NHÓM
            {
                return Json(new { thanhCong = false, thongDiep = "Bạn không phải chủ nhóm!" });
            }

            var ct = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
            foreach (var tv in ct)
            {
                tv.NgayXoaTin = DateTime.Now;
                tv.TTHienThi = false;
                await _ctLapChatRepository.CapNhatAsync(tv);
            }

            lapChat.NgayTat = DateTime.Now;
            lapChat.TTHienThi = false;// xoá hoàn toàn
            await _lapChatRepository.CapNhatAsync(lapChat);

            return Json(new { thanhCong = true });
        }

        [HttpPost]
        public async Task<IActionResult> ThemThanhVienVaoNhom(int maLapChat, [FromForm] int[] maKHs)
        {
            if (maLapChat <= 0)//KIỂM TRA NHÓM ẢO/NHÓM HỢP LỆ
            {

                return Json(new { thanhCong = false, thongDiep = "Nhóm không hợp lệ!" });
            }

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
            if (lapChat.MaKH != kh.MaKH)
            {
                return Json(new { thanhCong = false, thongDiep = "Bạn không phải chủ nhóm!" });
            }

            var ctHienTai = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
            var dsHienTai = ctHienTai.Select(x => x.MaKH).ToHashSet();

            int dem = 0;
            foreach (var maKH in maKHs)
            {
                if (dsHienTai.Contains(maKH)) continue;
                var ct = new CT_LapChat
                {
                    MaLapChat = maLapChat,
                    MaKH = maKH,
                    NgayThemThanhVien = DateTime.Now,
                    TTHienThi = true
                };
                await _ctLapChatRepository.ThemThanhVienAsync(ct);
                dem++;
            }

            return Json(new { thanhCong = true, thongDiep = $"Đã thêm {dem} thành viên!" });
        }

        [HttpPost]
        public async Task<IActionResult> XoaThanhVienKhoiNhom(int maLapChat, [FromForm] int[] maKHs)
        {
            if (maLapChat <= 0)//KIỂM TRA NHÓM ẢO/NHÓM HỢP LỆ
            {

                return Json(new { thanhCong = false, thongDiep = "Nhóm không hợp lệ!" });
            }

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
            if (lapChat.MaKH != kh.MaKH)
            {
                return Json(new { thanhCong = false, thongDiep = "Bạn không phải chủ nhóm!" });
            }

            int dem = 0;
            foreach (var maKH in maKHs)
            {
                if (maKH == lapChat.MaKH)
                {
                    continue; // Không xoá chủ nhóm
                }

                // SỬA: XOÁ HOÀN TOÀN THAY VÌ ẨN
                await _ctLapChatRepository.XoaThanhVienAsync(maLapChat, maKH);
                dem++;
            
            }
            return Json(new { thanhCong = true, thongDiep = $"Đã xoá {dem} thành viên!" });
        }




        [HttpGet]
        public async Task<IActionResult> KiemTraChoPhepGuiTin(int maLapChat)
        {
            // BỎ QUA kiểm tra nếu là chat ảo (maLapChat < 0)
            if (maLapChat < 0)
            {
                return Json(new { choPhep = true });
            }

            var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
            if (lapChat == null || !lapChat.TTHienThi)
            {
                return Json(new { choPhep = false });

            }

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            var ct = (await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat))
                .FirstOrDefault(x => x.MaKH == kh.MaKH);

            if (ct == null) return Json(new { choPhep = false });

            // Bật lại TTHienThi cho tất cả
            var ds = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
            foreach (var item in ds)
            {
                item.TTHienThi = true;
                await _ctLapChatRepository.CapNhatAsync(item);
            }

            return Json(new { choPhep = true });
        }





        [HttpPost]
        public async Task<IActionResult> CapNhatTenHienThi(int maLapChat, string? tenMoi, bool laNhom)
        {

            tenMoi = string.IsNullOrWhiteSpace(tenMoi) ? null : tenMoi.Trim();
            if (tenMoi != null && tenMoi.Length > 50)
                return Json(new { thanhCong = false, thongDiep = "Tên không được quá 50 ký tự!" });

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { thanhCong = false });

            string tenCu = "";
            try
            {
                if (laNhom)
                {
                    var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
                    if (lapChat == null || lapChat.MaKH != kh.MaKH)
                        return Json(new { thanhCong = false, thongDiep = "Bạn không phải chủ nhóm!" });

                    tenCu = lapChat.Ten ?? "";
                    lapChat.Ten = tenMoi;
                    await _lapChatRepository.CapNhatAsync(lapChat);
                }
                else
                {
                    // === CHAT 1-1: ĐỔI TÊN GỢI NHỚ CỦA NGƯỜI KIA ===
                    var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
                    var nguoiKia = thanhVien.FirstOrDefault(x => x.MaKH != kh.MaKH);
                    if (nguoiKia == null) return Json(new { thanhCong = false });

                    tenCu = nguoiKia.Ten ?? "";
                    nguoiKia.Ten = tenMoi;
                    await _ctLapChatRepository.CapNhatAsync(nguoiKia);

                    return Json(new { thanhCong = true, tenCu }); ;
                }

                return Json(new { thanhCong = true, tenCu });
            }
            catch (Exception ex)
            {
                return Json(new { thanhCong = false, thongDiep = "Lỗi hệ thống!" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatTenGoiNho(int maLapChat, int maKH, string? tenMoi)
        {
            tenMoi = string.IsNullOrWhiteSpace(tenMoi) ? null : tenMoi.Trim();
            if (tenMoi != null && tenMoi.Length > 50)
                return Json(new { thanhCong = false, thongDiep = "Tên không hợp lệ!" });

            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { thanhCong = false });
            try
            {
                // Kiểm tra chủ nhóm
                var lapChat = await _lapChatRepository.LayTheoMaAsync(maLapChat);
                if (lapChat == null || lapChat.MaKH != kh.MaKH)
                    return Json(new { thanhCong = false, thongDiep = "Chỉ chủ nhóm mới được đổi!" });

                // Tìm CT_LapChat của thành viên
                var ct = await _context.CT_LapChat
                    .FirstOrDefaultAsync(x => x.MaLapChat == maLapChat && x.MaKH == maKH);
                if (ct == null) return Json(new { thanhCong = false });

                var tenCu = ct.Ten ?? "";
                ct.Ten = tenMoi;
                await _ctLapChatRepository.CapNhatAsync(ct);

                return Json(new { thanhCong = true, tenCu });

            }
            catch (Exception ex)
            {
                return Json(new { thanhCong = false, thongDiep = "Lỗi hệ thống!" });
            }
        }




        [HttpPost]
        public async Task<IActionResult> TaiFileVeMay(int maFile, int maLapChat)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { thanhCong = false, thongDiep = "Không xác thực được người dùng." });

            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { thanhCong = false, thongDiep = "Không tìm thấy khách hàng." });

            // Kiểm tra file tồn tại và còn hiệu lực
            var fileChat = await _fileChatRepository.LayFileTheoMaAsync(maFile);
            if (fileChat == null || !fileChat.TrangThai)
                return Json(new { thanhCong = false, thongDiep = "File không tồn tại hoặc đã bị xóa." });

            // Kiểm tra người dùng có trong nhóm không
            var ctLapChat = await _context.CT_LapChat
                .FirstOrDefaultAsync(x => x.MaLapChat == maLapChat && x.MaKH == kh.MaKH);

            if (ctLapChat == null)
                return Json(new { thanhCong = false, thongDiep = "Bạn không có quyền tải file này." });

            // Ghi lịch sử tải
            await _lsTaiFileRepository.ThemLichSuTaiFileAsync(maFile, maLapChat, kh.MaKH);

            // Trả về đường dẫn tải
            var duongDanDayDu = Url.Content(fileChat.DuongDan);
            return Json(new
            {
                thanhCong = true,
                duongDan = duongDanDayDu,
                tenFile = fileChat.TenFile,
                loaiFile = fileChat.LoaiFile
            });
        }




        [HttpPost]
        public async Task<IActionResult> CapNhatNgayDocTin(int maLapChat)
        {
            var user = await _userManager.GetUserAsync(User);
            var kh = await _khachHangRepository.GetByUserIdAsync(user.Id);
            if (kh == null) return Json(new { success = false });

            var ct = await _context.CT_LapChat
                .FirstOrDefaultAsync(x => x.MaLapChat == maLapChat && x.MaKH == kh.MaKH);
            if (ct != null)
            {
                ct.NgayDocTin = DateTime.Now;
                await _ctLapChatRepository.CapNhatAsync(ct);
            }

            return Json(new { success = true });
        }

        //========================================================================================
        [HttpGet]
        public IActionResult KeepAlive()
        {
            // Không cần trả gì, chỉ cần request đến là đủ
            return Ok(); // 200 OK
        }
    }
}