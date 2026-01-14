using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public interface ILoaiHopDongRepository
    {
        Task<IEnumerable<LoaiHopDong>> GetAllAsync();
        Task<LoaiHopDong> LayLoaiHoDongTuTenAsync(string ten);
    }
}
