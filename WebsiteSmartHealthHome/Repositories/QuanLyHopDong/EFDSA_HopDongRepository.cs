using WebsiteSmartHealthHome.Models.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public class EFDSA_HopDongRepository : IDSA_HopDongRepository
    {
        private readonly ApplicationDbContext _context;

        public EFDSA_HopDongRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DSA_HopDong dsAnh)
        {
            await _context.DSA_HopDong.AddAsync(dsAnh);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maAnh)
        {
            var dsAnh = await _context.DSA_HopDong.FindAsync(maAnh);
            if (dsAnh != null)
            {
                _context.DSA_HopDong.Remove(dsAnh);
                await _context.SaveChangesAsync();
            }
        }
    }
}
