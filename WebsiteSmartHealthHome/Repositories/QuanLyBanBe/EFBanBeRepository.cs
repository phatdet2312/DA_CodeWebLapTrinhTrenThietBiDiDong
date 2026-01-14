using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBanBe;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBanBe
{
    public class EFBanBeRepository : IBanBeRepository
    {
        private readonly ApplicationDbContext _context;

        public EFBanBeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BanBe>> GetAllAsync()
        {
            // Lấy tất cả bản ghi BanBe, include KhachHang để lấy thông tin
            return await _context.BanBe
                .Include(bb => bb.KhachHangGui)
                .Include(bb => bb.KhachHangNhan)
                .ToListAsync();
        }

        public async Task<BanBe> GetByIdAsync(int maKHGui, int maKHNhan)
        {
            // Tìm bản ghi theo khóa chính kép 1 CHIỀU
            //chỉ tìm theo 1 chiều, khoá chính là 1 cặp,
            //vì thế chỉ phù hợp khi tìm bản ghi bạn bè + xác định người gửi.
            var banBe = await _context.BanBe
                .Include(bb => bb.KhachHangGui)
                .Include(bb => bb.KhachHangNhan)
                .FirstOrDefaultAsync(bb => bb.MaKHGui == maKHGui && bb.MaKHNhan == maKHNhan);

            if (banBe == null)
            {
                banBe = null;
                return banBe;
            }
            return banBe;
        }

        public async Task<BanBe> KiemTraBanGhiBanBEAsync(int maKH1, int maKH2)
        {
            //  Kiểm tra bản ghi BanBe (cả 2 chiều) bất kể MaKH ở khoá nào miễn có
            //sẽ là bạn bè
            var banBe = await _context.BanBe
                .Include(bb => bb.KhachHangGui)
                .Include(bb => bb.KhachHangNhan)
                .FirstOrDefaultAsync(bb =>//KHÔNG NÉM LỖI
                    (bb.MaKHGui == maKH1 && bb.MaKHNhan == maKH2) ||
                    (bb.MaKHGui == maKH2 && bb.MaKHNhan == maKH1));
            if (banBe == null)
            {
                banBe = null;
                return banBe;
            }
            return banBe;
        }

        public async Task ThemAsync(BanBe banBe)
        {
            if (banBe == null)
            {
                throw new ArgumentNullException(nameof(banBe));
            }

            _context.BanBe.Add(banBe);
            await _context.SaveChangesAsync();
        }

        public async Task CapNhatAsync(BanBe banBe)
        {
            _context.BanBe.Update(banBe);
            await _context.SaveChangesAsync();
        }

        public async Task XoaAsync(int maKHGui, int maKHNhan)
        {
            var banBe = await KiemTraBanGhiBanBEAsync(maKHGui, maKHNhan);
            if (banBe != null)
            {
                _context.BanBe.Remove(banBe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BanBe>> LayDanhSachBanBeCuaKhachHangAsync(int maKH)
        {
            // Lọc bản ghi nơi maKH là Gui hoặc Nhan, và TrangThai = true
            // Lọc bạn bè + include User của cả 2 bên
            return await _context.BanBe
                .Where(bb => (bb.MaKHGui == maKH || bb.MaKHNhan == maKH) && bb.TrangThai)
                .Include(bb => bb.KhachHangGui)
                    .ThenInclude(kh => kh.User)  // Include User của người gửi
                .Include(bb => bb.KhachHangNhan)
                    .ThenInclude(kh => kh.User)  // Include User của người nhận
                .ToListAsync();
        }

        public async Task<IEnumerable<BanBe>> LayYeuCauDaGuiAsync(int maKHGui)
        {
            return await _context.BanBe
                .Include(b => b.KhachHangNhan)
                .ThenInclude(kh => kh.User)
                .Where(b => b.MaKHGui == maKHGui && b.TrangThai == false)
                .ToListAsync();
        }

        public async Task<IEnumerable<BanBe>> LayYeuCauKetBanAsync(int maKHNhan)
        {
            return await _context.BanBe
                .Include(b => b.KhachHangGui)
                .ThenInclude(kh => kh.User)
                .Where(b => b.MaKHNhan == maKHNhan && b.TrangThai == false)
                .ToListAsync();
        }
    }
}