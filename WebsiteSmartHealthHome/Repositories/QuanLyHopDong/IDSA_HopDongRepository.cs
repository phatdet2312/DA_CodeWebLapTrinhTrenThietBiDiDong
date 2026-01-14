using WebsiteSmartHealthHome.Models.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public interface IDSA_HopDongRepository
    {
        Task AddAsync(DSA_HopDong dsAnh);
        Task DeleteAsync(int maAnh);
    }
}
