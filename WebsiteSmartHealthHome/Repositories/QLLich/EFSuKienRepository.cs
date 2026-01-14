using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyLich;

namespace WebsiteSmartHealthHome.Repositories.QLLich
{
    public class EFSuKienRepository : ISuKienRepository
    {
        private readonly ApplicationDbContext _context;

        public EFSuKienRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SuKien>> LaySuKienTheoLichAsync(int maLich)
        {
            return await _context.SuKien
                .Where(sk => sk.MaLich == maLich)
                .OrderBy(sk => sk.ThoiGianBatDau)
                .ToListAsync();
        }

        public async Task<IEnumerable<SuKien>> LaySuKienTrongKhoangThoiGianAsync(DateTime tuNgay, DateTime denNgay, int maKH)
        {
            return await _context.SuKien
                .Include(sk => sk.Lich)
                .Where(sk => sk.Lich.MaKH == maKH &&
                             sk.ThoiGianBatDau >= tuNgay &&
                             sk.ThoiGianBatDau < denNgay)
                .OrderBy(sk => sk.ThoiGianBatDau)
                .ToListAsync();
        }

        public async Task<SuKien?> LaySuKienTheoIdAsync(int maSuKien)
        {
            return await _context.SuKien
                .Include(sk => sk.Lich)
                .FirstOrDefaultAsync(sk => sk.MaSuKien == maSuKien);
        }

        public async Task ThemSuKienAsync(SuKien suKien)
        {
            _context.SuKien.Add(suKien);
            await _context.SaveChangesAsync();
        }

        public async Task CapNhatSuKienAsync(SuKien suKien)
        {
            _context.SuKien.Update(suKien);
            await _context.SaveChangesAsync();
        }

        public async Task XoaSuKienAsync(int maSuKien)
        {
            var suKien = await LaySuKienTheoIdAsync(maSuKien);
            if (suKien != null)
            {
                _context.SuKien.Remove(suKien);
                await _context.SaveChangesAsync();
            }
        }
    }
}
