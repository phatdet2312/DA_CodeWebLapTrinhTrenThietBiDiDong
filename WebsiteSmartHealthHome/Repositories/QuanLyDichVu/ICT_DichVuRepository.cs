using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface ICT_DichVuRepository
    {
        Task<IEnumerable<CT_DichVu>> GetAllByMaDVAsync(int maDV);
        Task<CT_DichVu> GetByIdAsync(int maDV, int maCanHo, int maKy);
        Task XoaCT_DichVuAsync(CT_DichVu ct);

        // MỚI: Kiểm tra có trong hóa đơn không
        Task<bool> CoTrongHoaDonDichVuAsync(int maDV, int maCanHo, int maKy);
        Task CapNhatCT_DichVuAsync(CT_DichVu ct);
        Task<IEnumerable<CT_DichVu>> GetCTDichVuByMaDVAsync(int maDV);
        Task<List<CT_DichVu>> KiemTraTonTaiHangLoatAsync(int maDV, List<int> danhSachMaCanHo, List<int> danhSachMaKy);
        Task GanKyChoNhieuCanHoAsync(List<CT_DichVu> danhSachCT);
        Task<Dictionary<int, int>> GetSoHoaDonChuaThanhToanAsync(int maKH);
        Task<List<CT_DichVu>> GetKyChuaThanhToanByDichVuAsync(int maKH, int maDV);
    }
}
