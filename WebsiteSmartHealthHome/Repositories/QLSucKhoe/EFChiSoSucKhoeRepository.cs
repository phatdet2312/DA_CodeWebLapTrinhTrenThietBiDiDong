using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;

namespace WebsiteSmartHealthHome.Repositories.QLSucKhoe
{
    public class EFChiSoSucKhoeRepository : IChiSoSucKhoeRepository
    {
        private readonly ApplicationDbContext _context;

        public EFChiSoSucKhoeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ChiSoSucKhoe>> LayTatCaAsync()
        {
            return await _context.ChiSoSucKhoe
                .Include(c => c.KhachHang)
                .OrderByDescending(c => c.ThoiGianDo)
                .ToListAsync();
        }

        public async Task<ChiSoSucKhoe> LayTheoIdAsync(int id)
        {
            return await _context.ChiSoSucKhoe
                .Include(c => c.KhachHang)
                .FirstOrDefaultAsync(c => c.MaSucKhoe == id);
        }

        public async Task<List<ChiSoSucKhoe>> LayTatCaChiSoSucKhoeTuMaKHAsync(int maKH)
        {
            return await _context.ChiSoSucKhoe
                .Where(t => t.MaKH == maKH)
                .ToListAsync();
        }

        public async Task<List<TBGmailSucKhoe>> LayTatCaThongBaoSucKhoeTuMaKHAsync(int maKH)
        {
            return await _context.TBGmailSucKhoe
                .Include(t => t.ChiSoSucKhoe)                    // Lấy lần đo liên quan
                    .ThenInclude(c => c.KhachHang)               // Lấy thông tin khách hàng (nếu cần)
                .Where(t => t.ChiSoSucKhoe.MaKH == maKH)         // ← Điều kiện đúng: lọc theo MaKH của ChiSoSucKhoe
                .OrderByDescending(t => t.ThoiGianGui)          // Sắp xếp mới nhất trước (tùy chọn)
                .ToListAsync();
        }

        public async Task<IEnumerable<ChiSoSucKhoe>> LayTheoListMaKHAsync(List<int> maKHs, DateTime? batDau = null, DateTime? ketThuc = null)
        {
            var query = _context.ChiSoSucKhoe
                .Include(c => c.KhachHang)
                .Where(c => maKHs.Contains(c.MaKH))
                .AsQueryable();

            if (batDau.HasValue) query = query.Where(c => c.ThoiGianDo >= batDau.Value);
            if (ketThuc.HasValue) query = query.Where(c => c.ThoiGianDo <= ketThuc.Value);

            return await query.OrderByDescending(c => c.ThoiGianDo).ToListAsync();
        }
        public async Task<IEnumerable<ChiSoSucKhoe>> LayTheoMaKHAsync(int maKH)
        {
            return await _context.ChiSoSucKhoe
                .Include(c => c.KhachHang)
                .Where(c => c.MaKH == maKH)
                .OrderByDescending(c => c.ThoiGianDo)
                .ToListAsync();
        }

        public async Task<ChiSoSucKhoe?> LayChiSoTuMaTBAsync(int maTB) // maTB = MaThongBao trong TBGmailSucKhoe
        {
            return await _context.TBGmailSucKhoe
                .Where(t => t.MaTB == maTB)              // Lọc theo mã thông báo
                .Select(t => t.ChiSoSucKhoe)                   // Lấy ChiSoSucKhoe liên quan
                .FirstOrDefaultAsync();                        // Lấy bản ghi đầu tiên (hoặc null nếu không tồn tại)
        }

        public async Task<IEnumerable<ChiSoSucKhoe>> LayTheoThoiGianAsync(DateTime? batDau, DateTime? ketThuc)
        {
            var query = _context.ChiSoSucKhoe
                .Include(c => c.KhachHang)
                .AsQueryable();

            if (batDau.HasValue)
                query = query.Where(c => c.ThoiGianDo >= batDau.Value);

            if (ketThuc.HasValue)
                query = query.Where(c => c.ThoiGianDo <= ketThuc.Value);

            return await query.OrderByDescending(c => c.ThoiGianDo).ToListAsync();
        }
    }
}
