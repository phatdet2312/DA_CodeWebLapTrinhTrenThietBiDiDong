using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo
{
    public class EFDSAPhongRepository : IDSAPhongRepository
    {
        private readonly ApplicationDbContext _context;
        public EFDSAPhongRepository(ApplicationDbContext context) => _context = context;

        public async Task AddAsync(DSA_Phong dsAnh)
        {
            await _context.DSA_Phong.AddAsync(dsAnh);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByMaPhongAsync(int maPhong)
        {
            var anhs = await _context.DSA_Phong.Where(img => img.MaPhong == maPhong).ToListAsync();
            if (anhs.Any())
            {
                _context.DSA_Phong.RemoveRange(anhs);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int maAnh)
        {
            var dsAnh = await _context.DSA_Phong.FindAsync(maAnh);
            if (dsAnh != null)
            {
                _context.DSA_Phong.Remove(dsAnh);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<DSA_Phong>> GetByMaPhongAsync(int maPhong)
        {
            return await _context.DSA_Phong
                .Where(img => img.MaPhong == maPhong)
                .ToListAsync();
        }
    }
}
