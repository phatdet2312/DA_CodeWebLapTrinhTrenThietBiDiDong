using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface ICT_ThanhToanRepository
    {
        Task<IEnumerable<CT_ThanhToan>> GetAllByMaLoaiTTAsync(int maLoaiTT);
        Task<CT_ThanhToan> GetByIdAsync(int maLoaiTT, int maCanHo, int maKyTT);
        Task XoaCT_ThanhToanAsync(CT_ThanhToan ct);
        Task<bool> CoTrongHoaDonHopDongAsync(int maLoaiTT, int maCanHo, int maKyTT);
        Task CapNhatCT_ThanhToanAsync(CT_ThanhToan ct);
        Task AddAsync(CT_ThanhToan ct);
        Task<IEnumerable<CT_ThanhToan>> GetCTThanhToanByMaLoaiTTAsync(int maLoaiTT);
        Task<List<CT_ThanhToan>> KiemTraTonTaiHangLoatAsync(int maLoaiTT, List<int> danhSachMaCanHo, List<int> danhSachMaKyTT);
        Task GanKyTTChoNhieuCanHoAsync(List<CT_ThanhToan> danhSachCT);
        Task<Dictionary<int, int>> GetSoHoaDonChuaThanhToanAsync(int maKH);
        Task<List<CT_ThanhToan>> GetKyTTChuaThanhToanByLoaiTTAsync(int maKH, int maLoaiTT);
    }
}
