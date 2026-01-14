using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo
{
    public class EFPhongRepository : IPhongRepository
    {
        private readonly ApplicationDbContext _context;
        public EFPhongRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Phong>> GetAllAsync() => await _context.Phong.Include(p => p.DSA_Phongs).ToListAsync();
        public async Task<Phong> GetByIdAsync(int id) => await _context.Phong.Include(p => p.DSA_Phongs).FirstOrDefaultAsync(p => p.MaPhong == id);
        public async Task AddAsync(Phong phong) { _context.Phong.Add(phong); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Phong phong) { _context.Phong.Update(phong); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id)
        {
            var phong = await _context.Phong.Include(p => p.DSA_Phongs).FirstOrDefaultAsync(p => p.MaPhong == id);
            if (phong != null)
            {
                if (phong.DSA_Phongs != null)
                {
                    foreach (var img in phong.DSA_Phongs)
                    {
                        var path = Path.Combine("wwwroot", img.UrlAnh.TrimStart('/'));
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    }
                }
                _context.Phong.Remove(phong);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Phong>> GetByMaCanHoAsync(int maCanHo)
        {
            return await _context.Phong
                .Where(p => p.MaCanHo == maCanHo)
                .OrderBy(p => p.MaPhong)
                .ToListAsync();
        }

    }

}
