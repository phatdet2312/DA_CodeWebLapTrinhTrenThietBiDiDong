using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface ITB_GmailHDHDRepository
    {
        Task ThemThongBaoAsync(TB_GmailHDHD thongBao);
    }
}
