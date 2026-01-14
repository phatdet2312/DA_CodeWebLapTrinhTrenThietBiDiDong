using WebsiteSmartHealthHome.Models.QuanLyLich;

namespace WebsiteSmartHealthHome.Repositories.QLLich
{
    public interface ISuKienRepository
    {
        Task<IEnumerable<SuKien>> LaySuKienTheoLichAsync(int maLich);
        Task<IEnumerable<SuKien>> LaySuKienTrongKhoangThoiGianAsync(DateTime tuNgay, DateTime denNgay, int maKH);
        Task<SuKien?> LaySuKienTheoIdAsync(int maSuKien);
        Task ThemSuKienAsync(SuKien suKien);
        Task CapNhatSuKienAsync(SuKien suKien);
        Task XoaSuKienAsync(int maSuKien);
    }
}
