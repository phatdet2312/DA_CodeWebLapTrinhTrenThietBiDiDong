using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo
{
    public class EFTangRepository : ITangRepository
    {
        private readonly ApplicationDbContext _context;
        public EFTangRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Lấy toàn bộ danh sách tầng
        public async Task<IEnumerable<Tang>> GetAllAsync()
        {
            return await _context.Tang
                .Include(t => t.ToaNha) // Include thêm thông tin về tòa nhà
                .ToListAsync();
        }
        // Lấy 1 tầng theo id
        public async Task<Tang> GetByIdAsync(int id)
        {
            return await _context.Tang
                .Include(t => t.ToaNha)
                .FirstOrDefaultAsync(t => t.MaTang == id); // Tìm tầng có Id khớp với id, lấy bản ghi đầu tiên
        }


        public async Task<List<Tang>> LayTangTheoMaToaNhaAsync(int maToaNha)
        {
            return await _context.Tang
                .Where(t => t.MaToaNha == maToaNha)
                .ToListAsync();
        }


        // Bất đồng bộ lấy danh sách tầng theo danh sách id
        public async Task<List<Tang>> GetByIdsAsync(List<int> ids)
        {
            return await _context.Tang
                .Include(t => t.ToaNha)
                .Where(t => ids.Contains(t.MaTang))
                .ToListAsync();
        }
        public async Task AddAsync(Tang tang)
        {
            _context.Tang.Add(tang);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Tang tang)
        {
            _context.Tang.Update(tang);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var tang = await _context.Tang
                .FirstOrDefaultAsync(t => t.MaTang == id);
            if (tang == null)
            {
                return; // Nếu không tìm thấy tầng, thoát
            }
            _context.Tang.Remove(tang);
            await _context.SaveChangesAsync();
        }



        public async Task<IEnumerable<Tang>> GetDisplayedAsync()
        {
            return await _context.Tang
                .Include(t => t.ToaNha)
                .Where(d => d.TTHienThi)
                .ToListAsync();
        }
    }



}
