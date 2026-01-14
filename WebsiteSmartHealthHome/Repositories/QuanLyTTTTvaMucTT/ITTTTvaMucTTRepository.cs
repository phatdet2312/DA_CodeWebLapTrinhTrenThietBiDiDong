using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Repositories.QuanLyTTTTvaMucTT
{
    public interface ITTTTvaMucTTRepository
    {
        Task<IEnumerable<TTTTvaMucTT>> GetAllAsync();
        Task<IEnumerable<TTTTvaMucTT>> GetDisplayedAsync();
        Task<TTTTvaMucTT> GetByIdAsync(int maMucTT);
        Task AddAsync(TTTTvaMucTT ttttvaMucTT);
        Task UpdateAsync(TTTTvaMucTT ttttvaMucTT);
        Task DeleteAsync(int maMucTT);
    }
}
