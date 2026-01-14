using WebsiteSmartHealthHome.Models.QuanLyLich;

namespace WebsiteSmartHealthHome.Repositories.QLLich
{
    public interface ILichRepository
    {
        Task<IEnumerable<Lich>> LayTatCaLichCuaKhachHangAsync(int maKH);
        Task<Lich?> LayLichTheoIdAsync(int maLich);
        Task ThemLichAsync(Lich lich);
        Task CapNhatLichAsync(Lich lich);
        Task XoaLichAsync(int maLich);
    }
}
