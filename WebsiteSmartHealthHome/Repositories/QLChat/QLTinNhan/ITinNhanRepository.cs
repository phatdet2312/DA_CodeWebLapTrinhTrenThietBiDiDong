using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    public interface ITinNhanRepository
    {
        Task<bool> ThemTinNhanAsync(TinNhan tinNhan);
        Task<object?> LayTinNhanTheoLapChatAsync(int maLapChat, int skip, int take, int maKH);
        Task<TinNhan?> LayTinNhanMoiNhatAsync(int maLapChat);
        Task<int> DemTinNhanAsync(int maLapChat);
        Task<int> DemTinNhanTheoNguoiTrongLapChatAsync(int? maLapChat, int maKH);
        Task<int> DemTinNhanChuaDocAsync(int maLapChat, DateTime tuNgay);
    }
}
