using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface ILS_TTHDHDRepository
    {
        Task<IEnumerable<LS_TTHDHD>> GetByMaHDHDAsync(int maHDHD);
        Task<LS_TTHDHD?> GetLatestByMaHDHDAsync(int maHDHD);

        Task AddAsync(LS_TTHDHD lichSu);
        Task<HashSet<int>> GetMaHDHDDaThanhToanAsync(int maTTDaThanhToan);
        Task<HashSet<int>> GetMaHDDHDangThanhToanGanDayAsync(int maTTDangThanhToan, TimeSpan thoiGianCho);
        Task<LS_TTHDHD?> GetLatestByMaHDHDAndMaTTAsync(int maHDHD, int maTT);
        Task UpdateAsync(LS_TTHDHD entity);
        Task<HashSet<int>> GetMaHDHDCoTrangThaiMoiNhatAsync(int maTT);
        Task<LS_TTHDHD?> GetLatestTrangThaiByCTThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT);
    }
}
