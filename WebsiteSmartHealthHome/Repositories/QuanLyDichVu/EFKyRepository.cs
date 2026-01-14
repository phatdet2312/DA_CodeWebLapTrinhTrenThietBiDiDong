using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFKyRepository : IKyRepository
    {
        private readonly ApplicationDbContext _context;

        public EFKyRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Ky> ThemKyMoiAsync(Ky ky)
        {
            _context.Ky.Add(ky);
            await _context.SaveChangesAsync();
            return ky;
        }

        public async Task<IEnumerable<Ky>> GetAllAsync()
        {
            return await _context.Ky.ToListAsync();
        }

        public async Task<Ky> GetByIdAsync(int id)
        {
            return await _context.Ky.FirstOrDefaultAsync(k => k.MaKy == id);
        }

        public async Task CapNhatKyAsync(Ky ky)
        {
            _context.Ky.Update(ky);
            await _context.SaveChangesAsync();
        }

        // MỚI: Kiểm tra kỳ có đang được dùng trong CT_DichVu không
        public async Task<bool> KyCoDuocSuDungAsync(int maKy)
            => await _context.CT_DichVu.AnyAsync(ct => ct.MaKy == maKy);

        // MỚI: Xóa kỳ (chỉ gọi khi đã kiểm tra không dùng)
        public async Task XoaKyAsync(int maKy)
        {
            var ky = await GetByIdAsync(maKy);
            if (ky != null)
            {
                _context.Ky.Remove(ky);
                await _context.SaveChangesAsync();
            }


        }
    }
}
