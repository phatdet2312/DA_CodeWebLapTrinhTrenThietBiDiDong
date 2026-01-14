using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface ILS_TTHDDVRepository
    {
        Task<IEnumerable<LS_TTHDDV>> GetByMaHDDVAsync(int maHDDV);
        Task<LS_TTHDDV?> GetLatestByMaHDDVAsync(int maHDDV);
        Task AddAsync(LS_TTHDDV lichSu);
        Task<HashSet<int>> GetMaHDDVDaThanhToanAsync(int maTTDaThanhToan);
        Task<HashSet<int>> GetMaHDDVDangThanhToanGanDayAsync(int maTTDangThanhToan, TimeSpan thoiGianCho);
        Task<LS_TTHDDV?> GetLatestByMaHDDVAndMaTTAsync(int maHDDV, int maTT);
        Task UpdateAsync(LS_TTHDDV entity);
        //lấy trạng thái mới nhất theo mã hoá đơn
        Task<HashSet<int>> GetMaHDDVCoTrangThaiMoiNhatAsync(int maTT);
        Task<LS_TTHDDV?> GetLatestTrangThaiByCTDichVuAsync(int maDV, int maCanHo, int maKy);
    }
}
