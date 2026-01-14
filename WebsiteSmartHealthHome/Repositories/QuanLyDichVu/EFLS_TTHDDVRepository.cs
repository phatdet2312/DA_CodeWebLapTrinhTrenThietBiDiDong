using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFLS_TTHDDVRepository : ILS_TTHDDVRepository
    {
        private readonly ApplicationDbContext _context;

        public EFLS_TTHDDVRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //lấy tất cả bản ghi trạng thái của hoá đơn
        public async Task<IEnumerable<LS_TTHDDV>> GetByMaHDDVAsync(int maHDDV)
        {
            return await _context.LS_TTHDDV
                .Include(ls => ls.TrangThai)
                .Where(ls => ls.MaHDDV == maHDDV)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .ToListAsync();
        }

        //lấy 1 bản ghi mới nhất trạng thái của hoá đơn
        public async Task<LS_TTHDDV?> GetLatestByMaHDDVAsync(int maHDDV)
        {
            return await _context.LS_TTHDDV
                .Where(ls => ls.MaHDDV == maHDDV)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(LS_TTHDDV lichSu)
        {
            _context.LS_TTHDDV.Add(lichSu);
            await _context.SaveChangesAsync();
        }

        public async Task<HashSet<int>> GetMaHDDVDaThanhToanAsync(int maTTDaThanhToan)
        {
            return await _context.LS_TTHDDV
                .Where(ls => ls.MaTT == maTTDaThanhToan)
                .GroupBy(ls => ls.MaHDDV)
                .Select(g => g.OrderByDescending(ls => ls.ThoiGianThayDoi).First().MaHDDV)
                .ToHashSetAsync();
        }


        public async Task<HashSet<int>> GetMaHDDVDangThanhToanGanDayAsync(int maTTDangThanhToan, TimeSpan thoiGianCho)
        {
            var thoiGianGioiHan = DateTime.Now - thoiGianCho;

            return await _context.LS_TTHDDV
                .Where(ls => ls.MaTT == maTTDangThanhToan && ls.ThoiGianThayDoi >= thoiGianGioiHan)
                .Select(ls => ls.MaHDDV)
                .Distinct()
                .ToHashSetAsync();
        }


        public async Task<LS_TTHDDV?> GetLatestByMaHDDVAndMaTTAsync(int maHDDV, int maTT)
        {
            return await _context.LS_TTHDDV
                .Where(ls => ls.MaHDDV == maHDDV && ls.MaTT == maTT)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(LS_TTHDDV entity)
        {
            _context.LS_TTHDDV.Update(entity);
            await _context.SaveChangesAsync();
        }


        public async Task<HashSet<int>> GetMaHDDVCoTrangThaiMoiNhatAsync(int maTT)
        {
            return await _context.LS_TTHDDV
                .Where(ls => ls.MaTT == maTT)
                .GroupBy(ls => ls.MaHDDV)
                .Select(g => g.OrderByDescending(ls => ls.ThoiGianThayDoi).First().MaHDDV)
                .ToHashSetAsync();
        }

        // Trong EFLS_TTHDDVRepository.cs
        public async Task<LS_TTHDDV?> GetLatestTrangThaiByCTDichVuAsync(int maDV, int maCanHo, int maKy)
        {
            var latestRecord = await _context.CT_HDDV
                .Where(ct => ct.MaDV == maDV && ct.MaCanHo == maCanHo && ct.MaKy == maKy)
                .Select(ct => ct.MaHDDV)
                .SelectMany(maHDDV => _context.LS_TTHDDV
                    .Where(ls => ls.MaHDDV == maHDDV)
                    .OrderByDescending(ls => ls.ThoiGianThayDoi)
                    .Take(1)
                )
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();

            return latestRecord;
        }
    }
}
