using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    public interface ILS_TaiFileRepository
    {
        Task<LS_TaiFile> ThemLichSuTaiFileAsync(int maFile, int maLapChat, int maKH);
    }
}
