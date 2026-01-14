using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho
{
    public class EFToaNhaRepository : IToaNhaRepository
    {
        private readonly ApplicationDbContext _context;
        public EFToaNhaRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Tương tự như EFProductRepository, nhưng cho Tòa nhà
        public async Task<IEnumerable<ToaNha>> GetAllAsync()
        {
            return await _context.ToaNha.ToListAsync();
        }
        public async Task<ToaNha> GetByIdAsync(int maToaNha)
        {
            var toaNha = await _context.ToaNha.FindAsync(maToaNha);
            if (toaNha == null)
            {
                throw new KeyNotFoundException($"Tòa nhà với ID {maToaNha} không tồn tại.");
            }
            return toaNha;
        }
        public async Task AddAsync(ToaNha toaNha)
        {
            if (toaNha == null)
            {
                throw new ArgumentNullException(nameof(toaNha));
            }
            _context.ToaNha.Add(toaNha);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(ToaNha toaNha)
        {
            _context.ToaNha.Update(toaNha);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int maToaNha)
        {
            var toaNha = await _context.ToaNha.FindAsync(maToaNha);
            if (toaNha != null)
            {
                _context.ToaNha.Remove(toaNha);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<ToaNha>> GetDisplayedAsync()
        {
            return await _context.ToaNha
                .Where(d => d.TTHienThi)
                .ToListAsync();
        }
    }
}
