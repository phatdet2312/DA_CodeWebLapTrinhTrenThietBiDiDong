using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;

namespace WebsiteSmartHealthHome.Repositories.QLSucKhoe
{
    public interface IChiSoSucKhoeRepository
    {
        Task<IEnumerable<ChiSoSucKhoe>> LayTatCaAsync();
        Task<ChiSoSucKhoe> LayTheoIdAsync(int id);
        Task<List<ChiSoSucKhoe>> LayTatCaChiSoSucKhoeTuMaKHAsync(int maKH);
        Task<List<TBGmailSucKhoe>> LayTatCaThongBaoSucKhoeTuMaKHAsync(int maKH);
        Task<ChiSoSucKhoe?> LayChiSoTuMaTBAsync(int maTB);
        Task<IEnumerable<ChiSoSucKhoe>> LayTheoListMaKHAsync(List<int> maKHs, DateTime? batDau = null, DateTime? ketThuc = null);
        Task<IEnumerable<ChiSoSucKhoe>> LayTheoMaKHAsync(int maKH);
        Task<IEnumerable<ChiSoSucKhoe>> LayTheoThoiGianAsync(DateTime? batDau, DateTime? ketThuc);
    }
}
