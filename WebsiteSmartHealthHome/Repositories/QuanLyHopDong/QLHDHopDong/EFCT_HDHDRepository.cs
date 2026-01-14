using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFCT_HDHDRepository : ICT_HDHDRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCT_HDHDRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CT_HDHD>> GetByMaHDHDAsync(int maHDHD)
        {
            return await _context.CT_HDHD
                .Include(ct => ct.CT_ThanhToan)
                    .ThenInclude(cttt => cttt.LoaiTTHD)
                .Include(ct => ct.CT_ThanhToan)
                    .ThenInclude(cttt => cttt.kyTT)
                .Where(ct => ct.MaHDHD == maHDHD)
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<CT_HDHD> chiTietList)
        {
            _context.CT_HDHD.AddRange(chiTietList);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByMaHDHDAsync(int maHDHD)
        {
            var chiTietList = await _context.CT_HDHD
                .Where(ct => ct.MaHDHD == maHDHD)
                .ToListAsync();
            _context.CT_HDHD.RemoveRange(chiTietList);
            await _context.SaveChangesAsync();
        }

        public async Task<long> GetTongDaThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT)
        {
            return await _context.CT_HDHD
                .Where(ct => ct.MaLoaiTT == maLoaiTT && ct.MaCanHo == maCanHo && ct.MaKyTT == maKyTT)
                .SumAsync(ct => ct.DonGia);
        }

        public async Task<long> GetTongDaThanhToanTuHoaDonDaHoanTatAsync(int maLoaiTT, int maCanHo, int maKyTT, HashSet<int> maHDHDDaThanhToan)
        {
            if (!maHDHDDaThanhToan.Any()) return 0;
            return await _context.CT_HDHD
                .Where(ct => ct.MaLoaiTT == maLoaiTT
                          && ct.MaCanHo == maCanHo
                          && ct.MaKyTT == maKyTT
                          && maHDHDDaThanhToan.Contains(ct.MaHDHD))
                .SumAsync(ct => ct.DonGia);
        }

        public async Task<IEnumerable<CT_HDHD>> GetByCTThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT)
        {
            return await _context.CT_HDHD
                .Where(ct => ct.MaLoaiTT == maLoaiTT && ct.MaCanHo == maCanHo && ct.MaKyTT == maKyTT)
                .ToListAsync();
        }
    }
}
