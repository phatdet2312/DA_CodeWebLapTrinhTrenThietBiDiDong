using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public interface IHopDongRepository
    {
        Task<IEnumerable<HopDong>> GetAllAsync();
        Task<HopDong?> GetByIdAsync(int? id);
        Task<HopDong?> layHopDongTheoMaKHdAsync(int? maKH);
        Task<HopDong?> GetChuSoHuuHienTaiAsync(int maCanHo);
        Task<HopDong?> GetHopDongHienTaiCuaKhachHangAsync(int maKH);
        Task<HopDong> LayHopDongTuaMaKhachHangVaMaCanHoAsync(int maKhachHang, int maCanHo);
        Task<List<int>> LayListMaKHTheoToaNhaAsync(int maToaNha);
        Task<List<int>> LayListMaKHTheoTangAsync(int maTang);
        Task<List<int>> LayListMaKHTheoCanHoAsync(int maCanHo);
        Task AddAsync(HopDong hopDong);
        Task UpdateAsync(HopDong hopDong);
        Task DeleteAsync(int id);
    }
}
