using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;

namespace WebsiteSmartHealthHome.Repositories.QLSucKhoe
{

    public interface ITBGmailSucKhoeRepository
    {
        Task ThemThongBaoAsync(TBGmailSucKhoe thongBao);
        Task<TBGmailSucKhoe> LayThongBaoTheoMaAsync(int maTB);
        Task<List<TBGmailSucKhoe>> LayTatCaThongBaoSucKhoeTuMaSucKhoeAsync(int maSucKhoe);
        Task CapNhatThongBaoAsync(TBGmailSucKhoe thongBao);
        Task XoaThongBaoAsync(int maTB);
    }
}
