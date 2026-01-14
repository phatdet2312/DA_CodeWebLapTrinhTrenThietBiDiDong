using System.Threading.Tasks;
using WebsiteSmartHealthHome.Models.QuanLyBDS;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS
{
    public interface IDSACanHoRepository
    {
        Task AddAsync(DSA_CanHo dsAnh);
        Task DeleteByMaCanHoAsync(int maCanHo); // Thêm phương thức xóa ảnh theo CanHoId
        Task DeleteAsync(int maAnh); // Thêm phương thức xóa ảnh theo ID (MaAnh là string)
        Task<List<DSA_CanHo>> GetByMaCanHoAsync(int maCanHo);
    }
}
