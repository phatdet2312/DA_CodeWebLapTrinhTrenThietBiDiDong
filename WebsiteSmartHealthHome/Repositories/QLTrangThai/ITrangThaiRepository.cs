using WebsiteSmartHealthHome.Models.QuanLyTrangThai;

namespace WebsiteSmartHealthHome.Repositories.QLTrangThai
{
    public interface ITrangThaiRepository
    {
        Task<IEnumerable<TrangThai>> GetAllAsync();
        Task<TrangThai?> GetByIdAsync(int? maTT);
        Task<TrangThai> GetByTenAsync(string tenTrangThai);
        Task AddAsync(TrangThai trangThai);
        Task UpdateAsync(TrangThai trangThai);
        Task DeleteAsync(int maTT);
    }
}