using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS
{
    public interface ICanHoRepository
    {
        Task<IEnumerable<CanHo>> GetAllAsync();
        Task<CanHo> GetByIdAsync(int id);
        Task<List<CanHo>> GetByIdsAsync(List<int> ids);
        Task<List<CanHo>> LayCanHoTheoMaTangAsync(int maTang);
        Task<IEnumerable<CanHo>> LayCanHoTheoLocAsync(int? maToaNha, int? maTang);
        Task AddAsync(CanHo canho);
        Task UpdateAsync(CanHo canho);
        Task DeleteAsync(int id);
    }
}
