using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyLich;

namespace WebsiteSmartHealthHome.Repositories.QLLich
{
    public class EFLichRepository : ILichRepository
    {
        private readonly ApplicationDbContext _context;

        public EFLichRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lich>> LayTatCaLichCuaKhachHangAsync(int maKH)
        {
            return await _context.Lich
                .Where(l => l.MaKH == maKH)
                .OrderBy(l => l.TenLich)
                .ToListAsync();
        }

        public async Task<Lich?> LayLichTheoIdAsync(int maLich)
        {
            return await _context.Lich.FirstOrDefaultAsync(l => l.MaLich == maLich);
        }

        public async Task ThemLichAsync(Lich lich)
        {
            _context.Lich.Add(lich);
            await _context.SaveChangesAsync();
        }

        public async Task CapNhatLichAsync(Lich lich)
        {
            _context.Lich.Update(lich);
            await _context.SaveChangesAsync();
        }

        public async Task XoaLichAsync(int maLich)
        {
            var lich = await LayLichTheoIdAsync(maLich);
            if (lich != null)
            {
                _context.Lich.Remove(lich);
                await _context.SaveChangesAsync();
            }
        }
    }
}
