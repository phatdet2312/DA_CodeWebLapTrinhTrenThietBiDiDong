using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat
{
    public interface ICT_LapChatRepository
    {
        Task ThemThanhVienAsync(CT_LapChat ctLapChat);
        Task<IEnumerable<CT_LapChat>> LayThanhVienCuaLapChatAsync(int maLapChat);
        Task CapNhatAsync(CT_LapChat ctLapChat);
        Task XoaThanhVienAsync(int maLapChat, int maKH);
    }
}
