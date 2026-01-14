using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat
{
    public interface ILapChatRepository
    {
        Task<LapChat> ThemAsync(LapChat lapChat);
        Task<LapChat> LayTheoMaAsync(int maLapChat);
        Task<IEnumerable<LapChat>> LayDanhSachLapChatCuaKhachHangAsync(int maKH);
        Task CapNhatAsync(LapChat lapChat);
    }
}
