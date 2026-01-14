using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface ICT_HDDVRepository
    {
        Task<IEnumerable<CT_HDDV>> GetByMaHDDVAsync(int maHDDV);
        Task AddRangeAsync(IEnumerable<CT_HDDV> chiTietList);
        Task DeleteByMaHDDVAsync(int maHDDV);
        Task<long> GetTongDaThanhToanAsync(int maDV, int maCanHo, int maKy);
        Task<long> GetTongDaThanhToanTuHoaDonDaHoanTatAsync(int maDV, int maCanHo, int maKy, HashSet<int> maHDDVDaThanhToan);
        Task<IEnumerable<CT_HDDV>> GetByCTDichVuAsync(int maDV, int maCanHo, int maKy);
    }
}
