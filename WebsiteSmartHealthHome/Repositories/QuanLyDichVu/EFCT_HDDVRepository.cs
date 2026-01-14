using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFCT_HDDVRepository : ICT_HDDVRepository
    {
        private readonly ApplicationDbContext _context;

        public EFCT_HDDVRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CT_HDDV>> GetByMaHDDVAsync(int maHDDV)
        {
            return await _context.CT_HDDV
                .Include(ct => ct.CT_DichVu)
                    .ThenInclude(ctdv => ctdv.DichVu)
                .Include(ct => ct.CT_DichVu)
                    .ThenInclude(ctdv => ctdv.ky)
                .Where(ct => ct.MaHDDV == maHDDV)
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<CT_HDDV> chiTietList)
        {
            _context.CT_HDDV.AddRange(chiTietList);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByMaHDDVAsync(int maHDDV)
        {
            var chiTietList = await _context.CT_HDDV
                .Where(ct => ct.MaHDDV == maHDDV)
                .ToListAsync();
            _context.CT_HDDV.RemoveRange(chiTietList);
            await _context.SaveChangesAsync();
        }

        public async Task<long> GetTongDaThanhToanAsync(int maDV, int maCanHo, int maKy)
        {
            return await _context.CT_HDDV
                .Where(ct => ct.MaDV == maDV && ct.MaCanHo == maCanHo && ct.MaKy == maKy)
                .SumAsync(ct => ct.DonGia);
        }


        public async Task<long> GetTongDaThanhToanTuHoaDonDaHoanTatAsync(int maDV, int maCanHo, int maKy, HashSet<int> maHDDVDaThanhToan)
        {
            if (!maHDDVDaThanhToan.Any()) return 0;

            return await _context.CT_HDDV
                .Where(ct => ct.MaDV == maDV
                          && ct.MaCanHo == maCanHo
                          && ct.MaKy == maKy
                          && maHDDVDaThanhToan.Contains(ct.MaHDDV))
                .SumAsync(ct => ct.DonGia);
        }


        public async Task<IEnumerable<CT_HDDV>> GetByCTDichVuAsync(int maDV, int maCanHo, int maKy)
        {
            return await _context.CT_HDDV
                .Where(ct => ct.MaDV == maDV && ct.MaCanHo == maCanHo && ct.MaKy == maKy)
                .ToListAsync();
        }
    }
}
