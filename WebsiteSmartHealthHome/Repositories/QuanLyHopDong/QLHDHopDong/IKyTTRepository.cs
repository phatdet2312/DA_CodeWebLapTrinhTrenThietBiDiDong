using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface IKyTTRepository
    {
        Task<IEnumerable<KyTT>> GetAllAsync();
        Task<KyTT> GetByIdAsync(int id);
        Task<KyTT> LayKyTTTuTenAsync(string ten);
        Task<KyTT> ThemKyTTMoiAsync(KyTT kyTT);
        Task CapNhatKyTTAsync(KyTT kyTT);
        Task<bool> KyTTCoDuocSuDungAsync(int maKyTT);
        Task XoaKyTTAsync(int maKyTT);
    }
}
