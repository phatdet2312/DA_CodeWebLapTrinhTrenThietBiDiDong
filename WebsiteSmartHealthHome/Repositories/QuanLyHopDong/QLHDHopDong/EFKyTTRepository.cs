using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFKyTTRepository : IKyTTRepository
    {
        private readonly ApplicationDbContext _context;
        public EFKyTTRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<KyTT> ThemKyTTMoiAsync(KyTT kyTT)
        {
            _context.KyTT.Add(kyTT);
            await _context.SaveChangesAsync();
            return kyTT;
        }

        public async Task<IEnumerable<KyTT>> GetAllAsync()
        {
            return await _context.KyTT.ToListAsync();
        }

        public async Task<KyTT> GetByIdAsync(int id)
        {
            return await _context.KyTT.FirstOrDefaultAsync(k => k.MaKyTT == id);
        }
        public async Task<KyTT> LayKyTTTuTenAsync(string ten)
        {
            return await _context.KyTT.FirstOrDefaultAsync(k => k.TenKyTT == ten);
        }


        public async Task CapNhatKyTTAsync(KyTT kyTT)
        {
            _context.KyTT.Update(kyTT);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> KyTTCoDuocSuDungAsync(int maKyTT)
            => await _context.CT_ThanhToan.AnyAsync(ct => ct.MaKyTT == maKyTT);

        public async Task XoaKyTTAsync(int maKyTT)
        {
            var ky = await GetByIdAsync(maKyTT);
            if (ky != null)
            {
                _context.KyTT.Remove(ky);
                await _context.SaveChangesAsync();
            }
        }
    }
}
