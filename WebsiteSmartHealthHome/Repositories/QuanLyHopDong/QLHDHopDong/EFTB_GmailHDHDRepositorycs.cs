using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFTB_GmailHDHDRepository : ITB_GmailHDHDRepository
    {
        private readonly ApplicationDbContext _context;
        public EFTB_GmailHDHDRepository(ApplicationDbContext context) => _context = context;

        public async Task ThemThongBaoAsync(TB_GmailHDHD thongBao)
        {
            _context.TB_GmailHDHD.Add(thongBao);
            await _context.SaveChangesAsync();
        }
    }
}
