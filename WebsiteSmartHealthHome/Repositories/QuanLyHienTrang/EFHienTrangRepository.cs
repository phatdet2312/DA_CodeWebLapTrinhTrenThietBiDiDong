using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHienTrang
{
    public class EFHienTrangRepository : IHienTrangRepository
    {
        private readonly ApplicationDbContext _context;
        public EFHienTrangRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Tương tự như EFProductRepository, nhưng cho Hiện trạng
        public async Task<IEnumerable<HienTrang>> GetAllAsync()
        {
            return await _context.HienTrang.ToListAsync();
        }
        public async Task<HienTrang> GetByIdAsync(int maHienTrang)
        {
            var hienTrang = await _context.HienTrang.FindAsync(maHienTrang);
            if (hienTrang == null)
            {
                throw new KeyNotFoundException($"Hiện trạng với ID {maHienTrang} không tồn tại.");
            }
            return hienTrang;
        }
        public async Task AddAsync(HienTrang hienTrang)
        {
            if (hienTrang == null)
            {
                throw new ArgumentNullException(nameof(hienTrang));
            }
            _context.HienTrang.Add(hienTrang);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(HienTrang hienTrang)
        {
            _context.HienTrang.Update(hienTrang);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int maHienTrang)
        {
            var hienTrang = await _context.HienTrang.FindAsync(maHienTrang);
            if (hienTrang != null)
            {
                _context.HienTrang.Remove(hienTrang);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<HienTrang>> GetDisplayedAsync()
        {
            return await _context.HienTrang
                .Where(d => d.TTHienThi)
                .ToListAsync();
        }
    }
}
