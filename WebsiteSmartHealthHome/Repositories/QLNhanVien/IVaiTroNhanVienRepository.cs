using WebsiteSmartHealthHome.Models.QuanLyNhanVien;

namespace WebsiteSmartHealthHome.Repositories.QLNhanVien
{
    public interface IVaiTroNhanVienRepository
    {
        Task AddAsync(VaiTroNhanVien vaiTroNhanVien);
        Task DeleteByMaNVAsync(int maNV);
        Task<IEnumerable<VaiTroNhanVien>> GetByMaNVAsync(int maNV);
    }
}
