using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyChat;
namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    // EFFileChatRepository.cs
    public class EFFileChatRepository : IFileChatRepository
    {
        private readonly ApplicationDbContext _context;
        public EFFileChatRepository(ApplicationDbContext context) => _context = context;
        public async Task<FileChat> ThemFileAsync(FileChat fileChat)
        {
            _context.FileChat.Add(fileChat);
            await _context.SaveChangesAsync();
            return fileChat;
        }
        public async Task<IEnumerable<FileChat>> LayFileTheoTinNhanAsync(int maTin)
        {
            return await _context.FileChat
                .Where(f => f.MaTin == maTin && f.TrangThai)
                .ToListAsync();
        }

        public async Task<FileChat?> LayFileTheoMaAsync(int maFile)
        {
            return await _context.FileChat
                .FirstOrDefaultAsync(f => f.MaFile == maFile && f.TrangThai);
        }


        public async Task<int> DemFileTheoNguoiTrongLapChatAsync(int? maLapChat, int maKH)
        {
            var query = _context.FileChat.Include(f => f.TinNhan).AsQueryable();
            if (maLapChat.HasValue) query = query.Where(f => f.TinNhan.MaLapChat == maLapChat.Value);
            return await query.CountAsync(f => f.TinNhan.MaKH == maKH);
        }
        public async Task<int> DemFileTrongLapChatAsync(int maLapChat)
        {
            return await _context.FileChat.CountAsync(f => f.TinNhan.MaLapChat == maLapChat);
        }
    }
}