using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFLoaiTTHDRepository : ILoaiTTHDRepository
    {
        private readonly ApplicationDbContext _context;
        public EFLoaiTTHDRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LoaiTTHD>> GetAllAsync()
        {
            return await _context.LoaiTTHD.ToListAsync();
        }

        public async Task<LoaiTTHD> GetByIdAsync(int id)
        {
            return await _context.LoaiTTHD.FirstOrDefaultAsync(l => l.MaLoaiTT == id);
        }
        public async Task<LoaiTTHD> LayLoaiTTHDTuTenAsync(string ten)
        {
            return await _context.LoaiTTHD.FirstOrDefaultAsync(l => l.TenLoaiTT == ten);
        }

        public async Task AddAsync(LoaiTTHD loaiTTHD)
        {
            _context.LoaiTTHD.Add(loaiTTHD);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LoaiTTHD loaiTTHD)
        {
            _context.LoaiTTHD.Update(loaiTTHD);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var loaiTTHD = await _context.LoaiTTHD.FindAsync(id);
            if (loaiTTHD != null)
            {
                _context.LoaiTTHD.Remove(loaiTTHD);
                await _context.SaveChangesAsync();
            }
        }
    }
}
