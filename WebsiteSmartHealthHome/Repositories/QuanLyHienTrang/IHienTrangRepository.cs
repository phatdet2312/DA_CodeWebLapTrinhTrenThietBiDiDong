using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHienTrang
{
    public interface IHienTrangRepository
    {
        Task<IEnumerable<HienTrang>> GetAllAsync();
        Task<IEnumerable<HienTrang>> GetDisplayedAsync();
        Task<HienTrang> GetByIdAsync(int maHienTrang);
        Task AddAsync(HienTrang hienTrang);
        Task UpdateAsync(HienTrang hienTrang);
        Task DeleteAsync(int maHienTrang);
    }
}
