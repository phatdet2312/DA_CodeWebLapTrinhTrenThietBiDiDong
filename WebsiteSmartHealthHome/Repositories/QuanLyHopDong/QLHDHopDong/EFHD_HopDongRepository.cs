using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFHD_HopDongRepository : IHD_HopDongRepository
    {
        private readonly ApplicationDbContext _context;
        public EFHD_HopDongRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HD_HopDong>> GetAllAsync()
        {
            return await _context.HD_HopDong
                .Include(h => h.HopDong).ThenInclude(hd => hd.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDHDs)
                .Include(h => h.LS_TTHDHDs)
                .ToListAsync();
        }

        public async Task<HD_HopDong?> GetByIdAsync(int maHDHD)
        {
            return await _context.HD_HopDong
                .Include(h => h.HopDong).ThenInclude(hd => hd.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDHDs)
                .Include(h => h.LS_TTHDHDs)
                .FirstOrDefaultAsync(h => h.MaHDHD == maHDHD);
        }

        public async Task<IEnumerable<HD_HopDong>> GetByMaKHAsync(int maKH)
        {
            return await _context.HD_HopDong
                .Include(h => h.HopDong).ThenInclude(hd => hd.KhachHang)
                .Include(h => h.PTTT)
                .Include(h => h.CT_HDHDs)
                    .ThenInclude(ct => ct.CT_ThanhToan!)
                        .ThenInclude(cttt => cttt.LoaiTTHD)
                .Include(h => h.CT_HDHDs)
                    .ThenInclude(ct => ct.CT_ThanhToan!)
                        .ThenInclude(cttt => cttt.kyTT)
                .Include(h => h.CT_HDHDs)
                    .ThenInclude(ct => ct.CT_ThanhToan!)
                        .ThenInclude(cttt => cttt.CanHo!)
                            .ThenInclude(ch => ch.Tang!)
                                .ThenInclude(t => t.ToaNha)
                .Include(h => h.LS_TTHDHDs!)
                    .ThenInclude(ls => ls.TrangThai)
                .Where(h => h.HopDong.MaKH == maKH)
                .OrderByDescending(h => h.NgayThanhToan)
                .ToListAsync();
        }

        public async Task AddAsync(HD_HopDong hoaDon)
        {
            _context.HD_HopDong.Add(hoaDon);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HD_HopDong hoaDon)
        {
            _context.HD_HopDong.Update(hoaDon);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maHDHD)
        {
            var hoaDon = await _context.HD_HopDong.FindAsync(maHDHD);
            if (hoaDon != null)
            {
                _context.HD_HopDong.Remove(hoaDon);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int maHDHD)
        {
            return await _context.HD_HopDong.AnyAsync(h => h.MaHDHD == maHDHD);
        }

        public async Task<IEnumerable<HD_HopDong>> GetByMaHDHDListAsync(IEnumerable<int> maHDHDList)
        {
            return await _context.HD_HopDong
                .Include(h => h.PTTT)
                .Where(h => maHDHDList.Contains(h.MaHDHD))
                .ToListAsync();
        }
    }
}
