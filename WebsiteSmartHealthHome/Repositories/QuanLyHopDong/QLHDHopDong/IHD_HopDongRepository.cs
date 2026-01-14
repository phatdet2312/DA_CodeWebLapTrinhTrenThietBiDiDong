using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface IHD_HopDongRepository
    {
        Task<IEnumerable<HD_HopDong>> GetAllAsync();
        Task<HD_HopDong?> GetByIdAsync(int maHDHD);
        Task<IEnumerable<HD_HopDong>> GetByMaKHAsync(int maKH);
        Task AddAsync(HD_HopDong hoaDon);
        Task UpdateAsync(HD_HopDong hoaDon);
        Task DeleteAsync(int maHDHD);
        Task<bool> ExistsAsync(int maHDHD);
        Task<IEnumerable<HD_HopDong>> GetByMaHDHDListAsync(IEnumerable<int> maHDHDList);
    }
}
