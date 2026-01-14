using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface ICT_HDHDRepository
    {
        Task<IEnumerable<CT_HDHD>> GetByMaHDHDAsync(int maHDHD);
        Task AddRangeAsync(IEnumerable<CT_HDHD> chiTietList);
        Task DeleteByMaHDHDAsync(int maHDHD);
        Task<long> GetTongDaThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT);
        Task<long> GetTongDaThanhToanTuHoaDonDaHoanTatAsync(int maLoaiTT, int maCanHo, int maKyTT, HashSet<int> maHDHDDaThanhToan);
        Task<IEnumerable<CT_HDHD>> GetByCTThanhToanAsync(int maLoaiTT, int maCanHo, int maKyTT);
    }
}
