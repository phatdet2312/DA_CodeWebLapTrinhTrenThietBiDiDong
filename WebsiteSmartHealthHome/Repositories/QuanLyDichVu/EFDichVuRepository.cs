using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFDichVuRepository : IDichVuRepository
    {
        private readonly ApplicationDbContext _context;

        public EFDichVuRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DichVu>> GetAllAsync()
        {
            return await _context.DichVu.ToListAsync();
        }

        public async Task<DichVu> GetByIdAsync(int id)
        {
            return await _context.DichVu.FirstOrDefaultAsync(d => d.MaDV == id);
        }

        public async Task AddAsync(DichVu dichVu)
        {
            _context.DichVu.Add(dichVu);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DichVu dichVu)
        {
            _context.DichVu.Update(dichVu);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var dichVu = await _context.DichVu.FindAsync(id);
            if (dichVu != null)
            {
                _context.DichVu.Remove(dichVu);
                await _context.SaveChangesAsync();
            }
        }
    }
}
