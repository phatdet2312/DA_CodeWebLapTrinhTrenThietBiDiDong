using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public class EFLoaiHopDongRepository : ILoaiHopDongRepository
    {
        private readonly ApplicationDbContext _context;
        public EFLoaiHopDongRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<LoaiHopDong>> GetAllAsync()
            => await _context.LoaiHopDong.Where(l => l.TTHienThi).ToListAsync();
        public async Task<LoaiHopDong> LayLoaiHoDongTuTenAsync(string ten)
        {
            return await _context.LoaiHopDong.FirstOrDefaultAsync(k => k.TenLoai == ten);
        }

    }
}
