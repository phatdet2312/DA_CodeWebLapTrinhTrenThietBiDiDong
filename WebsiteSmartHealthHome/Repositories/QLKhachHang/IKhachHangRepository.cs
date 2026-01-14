using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Repositories.QLKhachHang
{
    public interface IKhachHangRepository
    {
        Task<IEnumerable<KhachHang>> GetAllAsync();
        Task<KhachHang> GetByIdAsync(int maKH);
        Task<KhachHang> GetByUserIdAsync(string userId);
        Task<IEnumerable<KhachHang>> LayTheoCanHoAsync(int maCanHo);
        Task<List<KhachHang>> LayKhachHangCuaHopDonHieuLucgAsync();
        Task AddAsync(KhachHang khachHang);
        Task UpdateAsync(KhachHang khachHang);
        Task DeleteAsync(int maKH);
    }
}