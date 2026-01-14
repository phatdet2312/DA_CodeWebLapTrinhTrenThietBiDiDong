using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFHD_DichVuRepository : IHD_DichVuRepository
    {
        private readonly ApplicationDbContext _context;

        public EFHD_DichVuRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HD_DichVu>> GetAllAsync()
        {
            return await _context.HD_DichVu
                .Include(h => h.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDDVs)
                .Include(h => h.LS_TTHDDVs)
                .ToListAsync();
        }

        public async Task<HD_DichVu?> GetByIdAsync(int maHDDV)
        {
            return await _context.HD_DichVu
                .Include(h => h.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDDVs)
                .Include(h => h.LS_TTHDDVs)
                .FirstOrDefaultAsync(h => h.MaHDDV == maHDDV);
        }

        public async Task<IEnumerable<HD_DichVu>> GetByMaKHAsync(int maKH)
        {
            return await _context.HD_DichVu
                .Include(h => h.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDDVs)
                    .ThenInclude(ct => ct.CT_DichVu!)
                        .ThenInclude(ctdv => ctdv.DichVu)
                .Include(h => h.CT_HDDVs)
                    .ThenInclude(ct => ct.CT_DichVu!)
                        .ThenInclude(ctdv => ctdv.ky)
                .Include(h => h.CT_HDDVs)
                    .ThenInclude(ct => ct.CT_DichVu!)
                        .ThenInclude(ctdv => ctdv.CanHo!)
                            .ThenInclude(ch => ch.Tang!)
                                .ThenInclude(t => t.ToaNha)
                .Include(h => h.LS_TTHDDVs!)
                    .ThenInclude(ls => ls.TrangThai)
                .Where(h => h.MaKH == maKH)
                .OrderByDescending(h => h.NgayThanhToan)
                .ToListAsync();
        }

        public async Task AddAsync(HD_DichVu hoaDon)
        {
            _context.HD_DichVu.Add(hoaDon);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HD_DichVu hoaDon)
        {
            _context.HD_DichVu.Update(hoaDon);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maHDDV)
        {
            var hoaDon = await _context.HD_DichVu.FindAsync(maHDDV);
            if (hoaDon != null)
            {
                _context.HD_DichVu.Remove(hoaDon);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int maHDDV)
        {
            return await _context.HD_DichVu.AnyAsync(h => h.MaHDDV == maHDDV);
        }

        public async Task<IEnumerable<HD_DichVu>> GetByMaHDDVListAsync(IEnumerable<int> maHDDVList)
        {
            return await _context.HD_DichVu
                .Include(h => h.PTTT)
                .Where(h => maHDDVList.Contains(h.MaHDDV))
                .ToListAsync();
        }

    }
}
