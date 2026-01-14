using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public interface ILoaiTTHDRepository
    {
        Task<IEnumerable<LoaiTTHD>> GetAllAsync();
        Task<LoaiTTHD> GetByIdAsync(int id);
        Task<LoaiTTHD> LayLoaiTTHDTuTenAsync(string ten);
        Task AddAsync(LoaiTTHD loaiTTHD);
        Task UpdateAsync(LoaiTTHD loaiTTHD);
        Task DeleteAsync(int id);
    }
}
