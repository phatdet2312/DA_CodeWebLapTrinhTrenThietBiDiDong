using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface IHD_DichVuRepository
    {
        Task<IEnumerable<HD_DichVu>> GetAllAsync();
        Task<HD_DichVu?> GetByIdAsync(int maHDDV);
        Task<IEnumerable<HD_DichVu>> GetByMaKHAsync(int maKH);
        Task AddAsync(HD_DichVu hoaDon);
        Task UpdateAsync(HD_DichVu hoaDon);
        Task DeleteAsync(int maHDDV);
        Task<bool> ExistsAsync(int maHDDV);
        Task<IEnumerable<HD_DichVu>> GetByMaHDDVListAsync(IEnumerable<int> maHDDVList);
    }
}
