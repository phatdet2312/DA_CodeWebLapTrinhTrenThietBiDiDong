using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Repositories.QLKhachHang
{
    public class EFKhachHangRepository : IKhachHangRepository
    {
        private readonly ApplicationDbContext _context;

        public EFKhachHangRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả khách hàng
        public async Task<IEnumerable<KhachHang>> GetAllAsync()
        {
            return await _context.KhachHang
                .Include(kh => kh.User)


                .ToListAsync();
        }

        // Lấy khách hàng theo MaKH
        public async Task<KhachHang> GetByIdAsync(int maKH)
        {
            var khachHang = await _context.KhachHang
                .Include(kh => kh.User)
                .FirstOrDefaultAsync(kh => kh.MaKH == maKH);

            if (khachHang == null)
            {
                throw new KeyNotFoundException($"Khách hàng với ID {maKH} không tồn tại.");
            }

            return khachHang;
        }

        // Lấy khách hàng theo UserId
        public async Task<KhachHang> GetByUserIdAsync(string userId)
        {
            var khachHang = await _context.KhachHang
                .Include(kh => kh.User)


                .FirstOrDefaultAsync(kh => kh.UserId == userId);

            if (khachHang == null)
            {
                throw new KeyNotFoundException($"Khách hàng với UserId {userId} không tồn tại.");
            }

            return khachHang;
        }


        public async Task<IEnumerable<KhachHang>> LayTheoCanHoAsync(int maCanHo)
        {
            return await _context.HopDong
                .Where(hd => hd.MaCanHo == maCanHo && hd.TrạngThaiHD == true)
                .Select(hd => hd.KhachHang)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<KhachHang>> LayKhachHangCuaHopDonHieuLucgAsync()
        {
            return await _context.HopDong
                .Where(hd => hd.TrạngThaiHD == true)
                .Include(hd => hd.KhachHang) // Include để lấy thông tin khách hàng
                .Select(hd => hd.KhachHang)
                .Distinct() // Tránh trùng nếu 1 KH có nhiều hợp đồng
         .      ToListAsync();
        }

        // Thêm khách hàng mới
        public async Task AddAsync(KhachHang khachHang)
        {
            if (khachHang == null)
            {
                throw new ArgumentNullException(nameof(khachHang));
            }

            _context.KhachHang.Add(khachHang);
            await _context.SaveChangesAsync();
        }

        // Cập nhật khách hàng
        public async Task UpdateAsync(KhachHang khachHang)
        {
            if (khachHang == null)
            {
                throw new ArgumentNullException(nameof(khachHang));
            }

            _context.KhachHang.Update(khachHang);
            await _context.SaveChangesAsync();
        }

        // Xóa khách hàng
        public async Task DeleteAsync(int maKH)
        {
            var khachHang = await _context.KhachHang.FindAsync(maKH);
            if (khachHang != null)
            {
                _context.KhachHang.Remove(khachHang);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"Khách hàng với ID {maKH} không tồn tại.");
            }
        }
    }
}