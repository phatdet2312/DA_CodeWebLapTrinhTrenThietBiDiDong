using System.Threading.Tasks;
using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    public interface IFileChatRepository
    {
        Task<FileChat> ThemFileAsync(FileChat fileChat);
        Task<IEnumerable<FileChat>> LayFileTheoTinNhanAsync(int maTin);
        Task<FileChat?> LayFileTheoMaAsync(int maFile);
        Task<int> DemFileTheoNguoiTrongLapChatAsync(int? maLapChat, int maKH);
        Task<int> DemFileTrongLapChatAsync(int maLapChat);
    }
}
