using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS
{
    public class EFDSACanHoRepository : IDSACanHoRepository
    {
        private readonly ApplicationDbContext _context;
        public EFDSACanHoRepository(ApplicationDbContext context)
        {
            _context = context;
        }





        public async Task AddAsync(DSA_CanHo dsAnh)
        {
            await _context.DSA_CanHo.AddAsync(dsAnh);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteByMaCanHoAsync(int maCanHo)
        {
            var anhs = await _context.DSA_CanHo
                .Where(img => img.MaCanHo == maCanHo)
                .ToListAsync();
            if (anhs != null && anhs.Any())
            {
                _context.DSA_CanHo.RemoveRange(anhs);
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteAsync(int maAnh)
        {
            var dsAnh = await _context.DSA_CanHo.FindAsync(maAnh);
            if (dsAnh != null)
            {
                _context.DSA_CanHo.Remove(dsAnh);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Successfully deleted image with ID: {maAnh}");
            }
            else
            {
                Console.WriteLine($"Image with ID {maAnh} not found in database");
            }
        }

        public async Task<List<DSA_CanHo>> GetByMaCanHoAsync(int maCanHo)
        {
            return await _context.DSA_CanHo
                .Where(img => img.MaCanHo == maCanHo)
                .OrderBy(img => img.MaAnh)
                .ToListAsync();
        }
    }
}
