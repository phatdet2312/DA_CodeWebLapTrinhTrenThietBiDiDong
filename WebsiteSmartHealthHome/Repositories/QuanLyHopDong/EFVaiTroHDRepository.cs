using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public class EFVaiTroHDRepository : IVaiTroHDRepository
    {
        private readonly ApplicationDbContext _context;
        public EFVaiTroHDRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<VaiTroHD>> GetAllAsync()
            => await _context.VaiTroHD.Where(v => v.TTHienThi).ToListAsync();

        public async Task<VaiTroHD> LayVaiTriHDTuTenAsync(string ten)
        {
            return await _context.VaiTroHD.FirstOrDefaultAsync(k => k.TenVaiTro == ten);
        }
    }
}
