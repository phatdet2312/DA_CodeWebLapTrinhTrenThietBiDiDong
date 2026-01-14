using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Repositories.QuanLyTTTTvaMucTT
{
    public class EFttttvaMucTTRepository : ITTTTvaMucTTRepository
    {
        private readonly ApplicationDbContext _context;
        public EFttttvaMucTTRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Tương tự như EFProductRepository, nhưng cho Thanh toán tối thiểu và mức thanh toán
        public async Task<IEnumerable<TTTTvaMucTT>> GetAllAsync()
        {
            return await _context.TTTTvaMucTT.ToListAsync();
        }
        public async Task<TTTTvaMucTT> GetByIdAsync(int maMucTT)
        {
            var ttttvaMucTT = await _context.TTTTvaMucTT.FindAsync(maMucTT);
            if (ttttvaMucTT == null)
            {
                throw new KeyNotFoundException($"Thanh toán tối thiểu và mức thanh toán với ID {maMucTT} không tồn tại.");
            }
            return ttttvaMucTT;
        }
        public async Task AddAsync(TTTTvaMucTT ttttvaMucTT)
        {
            if (ttttvaMucTT == null)
            {
                throw new ArgumentNullException(nameof(ttttvaMucTT));
            }
            _context.TTTTvaMucTT.Add(ttttvaMucTT);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(TTTTvaMucTT ttttvaMucTT)
        {
            _context.TTTTvaMucTT.Update(ttttvaMucTT);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int maMucTT)
        {
            var ttttvaMucTT = await _context.TTTTvaMucTT.FindAsync(maMucTT);
            if (ttttvaMucTT != null)
            {
                _context.TTTTvaMucTT.Remove(ttttvaMucTT);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<TTTTvaMucTT>> GetDisplayedAsync()
        {
            return await _context.TTTTvaMucTT
                .Where(d => d.TTHienThi)
                .ToListAsync();
        }
    }
}
