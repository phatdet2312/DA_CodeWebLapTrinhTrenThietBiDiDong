using WebsiteSmartHealthHome.Models.QuanLyThongKe;

namespace WebsiteSmartHealthHome.Repositories.QuanLyThongKe
{
    public interface IThongKeRepository
    {
        Task<List<ThongKeViewModel>> GetThongKeAsync(DateTime? startDate, DateTime? endDate);

    }
}
