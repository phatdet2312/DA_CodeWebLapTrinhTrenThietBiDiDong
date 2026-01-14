using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS
{
    public class EFCanHoRepository : ICanHoRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCanHoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        // Lấy toàn bộ danh sách căn hộ
        public async Task<IEnumerable<CanHo>> GetAllAsync()
        {
            return await _context.CanHo
                .Include(ch => ch.Tang) // Include thêm thông tin về tầng
                    .ThenInclude(ch => ch.ToaNha)
                .Include(ch => ch.HienTrang) // Include thêm hiện trạng
                .Include(ch => ch.TTTTvaMucTT) // Include thêm mức TT
                .Include(c => c.HopDongs).ThenInclude(hd => hd.LoaiHopDong)
                .Include(c => c.HopDongs).ThenInclude(hd => hd.KhachHang)
                .Include(ch => ch.DSA_CanHos) // Include danh sách ảnh
                .Include(ch => ch.Phongs) // THÊM MỚI: Include Phong
                .ThenInclude(p => p.DSA_Phongs) // Include DSA_Phong
                .ToListAsync();
        }
        // Lấy 1 căn hộ theo id
        public async Task<CanHo> GetByIdAsync(int id)
        {
            return await _context.CanHo
                .Include(ch => ch.Tang)
                .ThenInclude(t => t.ToaNha)
                .Include(ch => ch.HienTrang)
                .Include(ch => ch.TTTTvaMucTT)
                .Include(ch => ch.DSA_CanHos) // Include danh sách ảnh
                .Include(ch => ch.Phongs) // THÊM MỚI: Include Phong
                .ThenInclude(p => p.DSA_Phongs) // Include DSA_Phong
                .FirstOrDefaultAsync(ch => ch.MaCanHo == id); // Tìm căn hộ có Id khớp với id, lấy bản ghi đầu tiên
        }
        // Bất đồng bộ lấy danh sách căn hộ theo danh sách id
        public async Task<List<CanHo>> GetByIdsAsync(List<int> ids)
        {
            return await _context.CanHo
                .Include(ch => ch.Tang)
                .Include(ch => ch.HienTrang)
                .Include(ch => ch.TTTTvaMucTT)
                .Include(ch => ch.DSA_CanHos)
                .Include(ch => ch.Phongs) // THÊM MỚI
                .ThenInclude(p => p.DSA_Phongs)
                .Where(ch => ids.Contains(ch.MaCanHo))
                .ToListAsync();
        }
        public async Task AddAsync(CanHo canho)
        {
            _context.CanHo.Add(canho);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(CanHo canho)
        {
            _context.CanHo.Update(canho);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var canho = await _context.CanHo
                .Include(ch => ch.DSA_CanHos) // Bao gồm danh sách ảnh bổ sung
                .Include(ch => ch.Phongs) // THÊM MỚI: Bao gồm Phong
                .ThenInclude(p => p.DSA_Phongs) // Bao gồm DSA_Phong
                .FirstOrDefaultAsync(ch => ch.MaCanHo == id);
            if (canho == null)
            {
                return; // Nếu không tìm thấy căn hộ, thoát
            }
            // Xóa ảnh đại diện (UrlAnh)
            if (!string.IsNullOrEmpty(canho.UrlAnh))
            {
                var imagePath = Path.Combine("wwwroot", canho.UrlAnh.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }
            // Xóa các ảnh bổ sung (DSA_CanHos)
            if (canho.DSA_CanHos != null && canho.DSA_CanHos.Any())
            {
                foreach (var dsAnh in canho.DSA_CanHos)
                {
                    var imagePath = Path.Combine("wwwroot", dsAnh.UrlAnh.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
            }
      
            // Xóa căn hộ khỏi cơ sở dữ liệu
            _context.CanHo.Remove(canho);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CanHo>> LayCanHoTheoMaTangAsync(int maTang)
        {
            return await _context.CanHo
                .Where(t => t.MaTang == maTang)
                .ToListAsync();
        }


        public async Task<IEnumerable<CanHo>> LayCanHoTheoLocAsync(int? maToaNha, int? maTang)
        {
            var query = _context.CanHo
                .Include(ch => ch.Tang)
                    .ThenInclude(t => t.ToaNha)
                .AsQueryable();

            if (maToaNha.HasValue)
                query = query.Where(ch => ch.Tang.MaToaNha == maToaNha.Value);
            if (maTang.HasValue)
                query = query.Where(ch => ch.MaTang == maTang.Value);

            return await query.ToListAsync();
        }
    }
}
