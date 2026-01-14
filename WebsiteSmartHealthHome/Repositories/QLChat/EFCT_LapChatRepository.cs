using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyChat;
namespace WebsiteSmartHealthHome.Repositories.QLChat
{
    public class EFCT_LapChatRepository : ICT_LapChatRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCT_LapChatRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task ThemThanhVienAsync(CT_LapChat ctLapChat)
        {
            _context.CT_LapChat.Add(ctLapChat);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<CT_LapChat>> LayThanhVienCuaLapChatAsync(int maLapChat)
        {
            return await _context.CT_LapChat
                .Include(ctlc => ctlc.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Where(ctlc => ctlc.MaLapChat == maLapChat)
                .ToListAsync();
        }

        public async Task CapNhatAsync(CT_LapChat ctLapChat)
        {

            _context.CT_LapChat.Update(ctLapChat);
            await _context.SaveChangesAsync();
        }



        public async Task XoaThanhVienAsync(int maLapChat, int maKH)
        {
            var ct = await _context.CT_LapChat
                .FirstOrDefaultAsync(x => x.MaLapChat == maLapChat && x.MaKH == maKH);

            if (ct != null)
            {
                _context.CT_LapChat.Remove(ct); // ← XOÁ HOÀN TOÀN
                await _context.SaveChangesAsync();
            }
        }

    }
}