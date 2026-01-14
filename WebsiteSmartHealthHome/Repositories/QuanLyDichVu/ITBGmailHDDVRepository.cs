using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public interface ITBGmailHDDVRepository
    {
        Task ThemThongBaoAsync(TBGmailHDDV thongBao);
    }
}
