using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface IDichVuRepository
    {
        Task<IEnumerable<DichVu>> GetAllAsync();
        Task<DichVu> GetByIdAsync(int id);
        Task AddAsync(DichVu dichVu);
        Task UpdateAsync(DichVu dichVu);
        Task DeleteAsync(int id);
    }
}
