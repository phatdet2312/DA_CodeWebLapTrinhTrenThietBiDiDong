using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh
{
    // Repositories/IThietBiRepository.cs
    public interface ICT_ThietBiRepository
    {
        Task<List<CT_ThietBi>> LayThietBiTheoPhongAsync(int maPhong);
        Task<CT_ThietBi?> LayThietBiTheoDeviceIdAsync(string device);
        Task<CT_ThietBi?> GetByIdAsync(int maCT);
        Task CapNhatAsync(CT_ThietBi thietBi);

    }

}
