using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo
{
    public interface ITangRepository
    {
        Task<IEnumerable<Tang>> GetAllAsync();
        Task<IEnumerable<Tang>> GetDisplayedAsync();
        Task<Tang> GetByIdAsync(int id);
        Task<List<Tang>> LayTangTheoMaToaNhaAsync(int maToaNha);
        Task<List<Tang>> GetByIdsAsync(List<int> ids);
        Task AddAsync(Tang tang);
        Task UpdateAsync(Tang tang);
        Task DeleteAsync(int id);
    }
}
