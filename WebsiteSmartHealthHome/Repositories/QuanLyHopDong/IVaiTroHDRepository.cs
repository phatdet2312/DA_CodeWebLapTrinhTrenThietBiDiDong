using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public interface IVaiTroHDRepository
    {
        Task<IEnumerable<VaiTroHD>> GetAllAsync();
        Task<VaiTroHD> LayVaiTriHDTuTenAsync(string ten);

    }
}
