using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo
{
    public interface IDSAPhongRepository
    {
        Task AddAsync(DSA_Phong dsAnh);
        Task DeleteByMaPhongAsync(int maPhong);
        Task DeleteAsync(int maAnh);
        Task<List<DSA_Phong>> GetByMaPhongAsync(int maPhong);
    }
}
