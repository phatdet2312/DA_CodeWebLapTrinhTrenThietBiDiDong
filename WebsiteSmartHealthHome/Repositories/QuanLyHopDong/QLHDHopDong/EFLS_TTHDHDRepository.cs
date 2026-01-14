using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFLS_TTHDHDRepository : ILS_TTHDHDRepository
    {
        private readonly ApplicationDbContext _context;
        public EFLS_TTHDHDRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LS_TTHDHD>> GetByMaHDHDAsync(int maHDHD)
        {
            return await _context.LS_TTHDHD
                .Include(ls => ls.TrangThai)
                .Where(ls => ls.MaHDHD == maHDHD)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .ToListAsync();
        }

        //lấy 1 bản ghi mới nhất trạng thái của hoá đơn
        public async Task<LS_TTHDHD?> GetLatestByMaHDHDAsync(int maHDHD)
        {
            return await _context.LS_TTHDHD
                .Where(ls => ls.MaHDHD == maHDHD)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(LS_TTHDHD lichSu)
        {
            _context.LS_TTHDHD.Add(lichSu);
            await _context.SaveChangesAsync();
        }

        public async Task<HashSet<int>> GetMaHDHDDaThanhToanAsync(int maTTDaThanhToan)
        {
            return await _context.LS_TTHDHD
                .Where(ls => ls.MaTT == maTTDaThanhToan)
                .GroupBy(ls => ls.MaHDHD)
                .Select(g => g.OrderByDescending(ls => ls.ThoiGianThayDoi).First().MaHDHD)
                .ToHashSetAsync();
        }

        public async Task<HashSet<int>> GetMaHDDHDangThanhToanGanDayAsync(int maTTDangThanhToan, TimeSpan thoiGianCho)
        {
            var thoiGianGioiHan = DateTime.Now - thoiGianCho;
            return await _context.LS_TTHDHD
                .Where(ls => ls.MaTT == maTTDangThanhToan && ls.ThoiGianThayDoi >= thoiGianGioiHan)
                .Select(ls => ls.MaHDHD)
                .Distinct()
                .ToHashSetAsync();
        }

        public async Task<LS_TTHDHD?> GetLatestByMaHDHDAndMaTTAsync(int maHDHD, int maTT)
        {
            return await _context.LS_TTHDHD
                .Where(ls => ls.MaHDHD == maHDHD && ls.MaTT == maTT)
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(LS_TTHDHD entity)
        {
            _context.LS_TTHDHD.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<HashSet<int>> GetMaHDHDCoTrangThaiMoiNhatAsync(int maTT)
        {
            return await _context.LS_TTHDHD
                .Where(ls => ls.MaTT == maTT)
                .GroupBy(ls => ls.MaHDHD)
                .Select(g => g.OrderByDescending(ls => ls.ThoiGianThayDoi).First().MaHDHD)
                .ToHashSetAsync();
        }

        public async Task<LS_TTHDHD?> GetLatestTrangThaiByCTThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT)
        {
            var latestRecord = await _context.CT_HDHD
                .Where(ct => ct.MaLoaiTT == maLoaiTT && ct.MaCanHo == maCanHo && ct.MaKyTT == maKyTT)
                .Select(ct => ct.MaHDHD)
                .SelectMany(maHDHD => _context.LS_TTHDHD
                    .Where(ls => ls.MaHDHD == maHDHD)
                    .OrderByDescending(ls => ls.ThoiGianThayDoi)
                    .Take(1)
                )
                .OrderByDescending(ls => ls.ThoiGianThayDoi)
                .FirstOrDefaultAsync();
            return latestRecord;
        }
    }
}
