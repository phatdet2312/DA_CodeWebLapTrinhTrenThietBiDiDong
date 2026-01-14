using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho
{
    public interface IToaNhaRepository
    {
        Task<IEnumerable<ToaNha>> GetAllAsync();
        Task<IEnumerable<ToaNha>> GetDisplayedAsync();
        Task<ToaNha> GetByIdAsync(int maToaNha);
        Task AddAsync(ToaNha toaNha);
        Task UpdateAsync(ToaNha toaNha);
        Task DeleteAsync(int maToaNha);
    }
}
