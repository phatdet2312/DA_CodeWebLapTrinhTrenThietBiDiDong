using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFTBGmailHDDVRepository : ITBGmailHDDVRepository
    {
        private readonly ApplicationDbContext _context;
        public EFTBGmailHDDVRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ThemThongBaoAsync(TBGmailHDDV thongBao)
        {
            _context.TBGmailHDDV.Add(thongBao);
            await _context.SaveChangesAsync();
        }
    }
}
