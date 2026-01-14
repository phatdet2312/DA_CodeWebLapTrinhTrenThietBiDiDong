using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface IKyRepository
    {
        Task<IEnumerable<Ky>> GetAllAsync();
        Task<Ky> GetByIdAsync(int id);
        Task<Ky> ThemKyMoiAsync(Ky ky);
        Task CapNhatKyAsync(Ky ky);
        Task<bool> KyCoDuocSuDungAsync(int maKy);     // MỚI
        Task XoaKyAsync(int maKy);                    // MỚI
    }
}
