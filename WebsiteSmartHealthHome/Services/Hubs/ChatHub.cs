using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyChat;
using WebsiteSmartHealthHome.Repositories.QLChat;
using WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
namespace WebsiteSmartHealthHome.Services.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IKhachHangRepository _khachHangRepo;
        private readonly ITinNhanRepository _tinNhanRepo;
        private readonly IFileChatRepository _fileChatRepository;
        private readonly ICT_LapChatRepository _ctLapChatRepository;
      private readonly UserManager<ThongTinNguoiDung> _userManager; // Quản lý user
        private readonly ApplicationDbContext _context;
        public ChatHub(IKhachHangRepository khachHangRepo, 
            ITinNhanRepository tinNhanRepo, 
            IFileChatRepository fileChatRepository,
            ICT_LapChatRepository cT_LapChatRepository,
             UserManager<ThongTinNguoiDung> userManager,
             ApplicationDbContext context)
        {
            _khachHangRepo = khachHangRepo;
            _tinNhanRepo = tinNhanRepo;
            _fileChatRepository = fileChatRepository;
            _ctLapChatRepository = cT_LapChatRepository;
            _userManager = userManager;
            _context = context;
        }
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            var identityUser = await _userManager.GetUserAsync(user);
            var kh = await _khachHangRepo.GetByUserIdAsync(identityUser.Id);
            if (kh != null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{kh.MaKH}");
            }
            await base.OnConnectedAsync();
        }
        public async Task GuiTinNhanDaCoFile(int maLapChat, int maTin)
        {
            // Lấy tin mới (file sẽ được thêm từ HTTP)
            var tinMoi = await _tinNhanRepo.LayTinNhanMoiNhatAsync(maLapChat);
            var danhSachFile = await _fileChatRepository.LayFileTheoTinNhanAsync(tinMoi.MaTin);
            // PHÂN LOẠI 3 MẢNG RIÊNG
            var dsAnh = danhSachFile.Where(f => f.LoaiFile == "jpg" || f.LoaiFile == "jpeg" || f.LoaiFile == "png" || f.LoaiFile == "gif" || f.LoaiFile == "webp").ToList();
            var dsVideo = danhSachFile.Where(f => f.LoaiFile == "mp4" || f.LoaiFile == "webm" || f.LoaiFile == "ogg").ToList();
            var dsFile = danhSachFile.Where(f => !dsAnh.Contains(f) && !dsVideo.Contains(f)).ToList();
            var tinMoiJson = new
            {
                maTin = tinMoi.MaTin,
                maKH = tinMoi.MaKH,
                noiDung = tinMoi.NoiDung,
                ngayGui = tinMoi.NgayGui,
                tenKH = tinMoi.CT_LapChat?.Ten ?? tinMoi.CT_LapChat?.KhachHang?.TenKH,
                avatarUrl = tinMoi.CT_LapChat?.KhachHang?.AvatarUrl ?? "/images/avatars/default.jpg",
                maLapChat = tinMoi.MaLapChat,
                // DÙNG 3 BIẾN ĐÃ KHAI BÁO
                danhSachAnh = dsAnh.Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan }),
                danhSachVideo = dsVideo.Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan }),
                danhSachFile = dsFile.Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan })
            };
            await Clients.Group($"LapChat_{maLapChat}").SendAsync("NhanTinNhan", tinMoiJson);

            // 2. Gửi cập nhật sidebar cho TẤT CẢ thành viên (kể cả offline)
            var thanhVien = await _ctLapChatRepository.LayThanhVienCuaLapChatAsync(maLapChat);
            var thanhVienOnline = thanhVien.Where(tv => tv.KhachHang.User.TrangThaiHoatDong == true).ToList();
            await Clients.Groups(thanhVienOnline.Select(tv => $"User_{tv.MaKH}")).SendAsync("CapNhatDanhSachTroChuyen");
        }
        public async Task TaiFile(int maFile, int maLapChat)
        {
            var user = Context.User;
            var identityUser = await _userManager.GetUserAsync(user);
            var kh = await _khachHangRepo.GetByUserIdAsync(identityUser.Id);
            if (kh != null)
            {
                // Ghi lịch sử tải (gọi qua HTTP hoặc service)
                // Hoặc gọi trực tiếp repo nếu inject
            }



        }

        public async Task ThamGiaNhom(int maLapChat)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"LapChat_{maLapChat}");
        }
        public async Task RoiNhom(int maLapChat)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"LapChat_{maLapChat}");
        }
    }
}