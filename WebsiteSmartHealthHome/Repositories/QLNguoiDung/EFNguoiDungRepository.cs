using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;

namespace WebsiteSmartHealthHome.Repositories.QLNguoiDung
{
    public class EFNguoiDungRepository : INguoiDungRepository
    {
        private readonly ApplicationDbContext _context;

        public EFNguoiDungRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetHoTenByEmailAsync(string email)
        {
            var user = await _context.Users
                .Where(u => u.Email == email) // Tìm theo email
                .Select(u => u.HoTen)
                .FirstOrDefaultAsync();
            return user ?? string.Empty;
        }

        public async Task<string> GetHoTenByUserNameAsync(string userName)
        {
            var user = await _context.Users
                .Where(u => u.UserName == userName) // Tìm theo user name
                .Select(u => u.HoTen)
                .FirstOrDefaultAsync();
            return user ?? string.Empty;
        }

        public async Task<string> GetHoTenBySDTAsync(string sDT)
        {
            var user = await _context.Users
                .Where(u => u.SDT == sDT) // Tìm theo user name
                .Select(u => u.HoTen)
                .FirstOrDefaultAsync();
            return user ?? string.Empty;
        }

        public async Task<ThongTinNguoiDung> FindByEmailOrSDTOrUserNameAsync(string loginInput)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginInput || u.SDT == loginInput || u.UserName == loginInput);
        }

        // Lấy danh sách người dùng theo trạng thái hoạt động
        public async Task<IEnumerable<ThongTinNguoiDung>> LayDanhSachTheoTrangThaiHoatDongAsync()
        {
            return await _context.Users
                .Select(u => new ThongTinNguoiDung
                {
                    Id = u.Id,
                    TrangThaiHoatDong = u.TrangThaiHoatDong,
                    ThoiGianOffline = u.ThoiGianOffline
                })
                .ToListAsync();
        }
    }
}