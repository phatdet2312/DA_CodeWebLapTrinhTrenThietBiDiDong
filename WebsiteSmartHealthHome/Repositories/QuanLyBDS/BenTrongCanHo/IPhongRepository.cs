using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo
{
    public interface IPhongRepository
    {
        Task<IEnumerable<Phong>> GetAllAsync();
        Task<Phong> GetByIdAsync(int id);
        Task AddAsync(Phong phong);
        Task UpdateAsync(Phong phong);
        Task DeleteAsync(int id);
        Task<List<Phong>> GetByMaCanHoAsync(int maCanHo);

    }
}
