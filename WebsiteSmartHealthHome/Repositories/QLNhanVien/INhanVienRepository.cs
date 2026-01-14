using WebsiteSmartHealthHome.Models.QuanLyNhanVien;

namespace WebsiteSmartHealthHome.Repositories.QLNhanVien
{
    public interface INhanVienRepository
    {
        Task<NhanVien> GetByUserIdAsync(string userId);
        Task AddAsync(NhanVien nhanVien);
        Task DeleteAsync(int maNV);
        Task<bool> ExistsAsync(string userId);
    }
}
