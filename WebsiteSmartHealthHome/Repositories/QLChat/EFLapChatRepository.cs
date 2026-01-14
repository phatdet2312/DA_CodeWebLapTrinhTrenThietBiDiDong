using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyChat;
namespace WebsiteSmartHealthHome.Repositories.QLChat
{
    public class EFLapChatRepository : ILapChatRepository
    {
        private readonly ApplicationDbContext _context;
        public EFLapChatRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<LapChat> ThemAsync(LapChat lapChat)
        {
            _context.LapChat.Add(lapChat);
            await _context.SaveChangesAsync();
            return lapChat; // Trả về với MaLapChat đã sinh
        }
        public async Task<LapChat> LayTheoMaAsync(int maLapChat)
        {
            return await _context.LapChat
                .Include(lc => lc.CT_LapChats)
                    .ThenInclude(ctlc => ctlc.KhachHang)
                    .ThenInclude(kh => kh.User)
                .FirstOrDefaultAsync(lc => lc.MaLapChat == maLapChat);
        }
        public async Task<IEnumerable<LapChat>> LayDanhSachLapChatCuaKhachHangAsync(int maKH)
        {
            return await _context.LapChat
                .Include(lc => lc.CT_LapChats)
                    .ThenInclude(ctlc => ctlc.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Where(lc => lc.TTHienThi)
                .Where(lc => lc.CT_LapChats.Any(ctlc => ctlc.MaKH == maKH))
                .OrderByDescending(lc => lc.CT_LapChats
                    .Where(ctlc => ctlc.MaKH == maKH)
                    .Select(ctlc => ctlc.NgayThemThanhVien)
                    .FirstOrDefault())
                .ToListAsync();
        }

        public async Task<IEnumerable<LapChat>> LayDanhSachNhomCuaKhachHangAsync(int maKH)
        {
            return await _context.LapChat
                .Include(lc => lc.CT_LapChats)
                    .ThenInclude(ctlc => ctlc.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Where(lc => lc.TTHienThi) // Chỉ cần nhóm còn tồn tại
                .Where(lc => lc.CT_LapChats.Count() > 2) // Là nhóm
                .Where(lc => lc.CT_LapChats.Any(ctlc => ctlc.MaKH == maKH)) // Bạn có trong nhóm (dù đã xóa tin)
                .OrderByDescending(lc => lc.CT_LapChats
                    .Where(ctlc => ctlc.MaKH == maKH)
                    .Select(ctlc => ctlc.NgayThemThanhVien)
                    .FirstOrDefault())
                .ToListAsync();
        }


        public async Task CapNhatAsync(LapChat lapChat)
        {
            _context.LapChat.Update(lapChat);
            await _context.SaveChangesAsync();
        }
    }
}