using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.QuanLyNoiThat
{
    public class EFDanhMucNoiThatRepository : IDanhMucNoiThatRepository
    {
        private readonly ApplicationDbContext _context;
        public EFDanhMucNoiThatRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<DanhMucNoiThat>> GetAllAsync()
        {
            return await _context.DanhMucNoiThat.ToListAsync();
        }
        public async Task<DanhMucNoiThat> GetByIdAsync(int maDMNT)
        {
            var danhmucNoiThat = await _context.DanhMucNoiThat.FindAsync(maDMNT);
            if (danhmucNoiThat == null)
            {
                throw new KeyNotFoundException($"Danh mục nội thất với ID {maDMNT} không tồn tại.");
            }
            return danhmucNoiThat;
        }
        public async Task AddAsync(DanhMucNoiThat danhmucNoiThat)
        {
            if (danhmucNoiThat == null)
            {
                throw new ArgumentNullException(nameof(danhmucNoiThat));
            }
            _context.DanhMucNoiThat.Add(danhmucNoiThat);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(DanhMucNoiThat danhmucNoiThat)
        {
            _context.DanhMucNoiThat.Update(danhmucNoiThat);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int maDMNT)
        {
            var danhmucNoiThat = await _context.DanhMucNoiThat.FindAsync(maDMNT);
            if (danhmucNoiThat != null)
            {
                _context.DanhMucNoiThat.Remove(danhmucNoiThat);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<DanhMucNoiThat>> GetDisplayedAsync()
        {
            return await _context.DanhMucNoiThat
                .Where(d => d.TTHienThi)
                .ToListAsync();
        }
    }

}
