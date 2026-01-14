using WebsiteSmartHealthHome.Models.NguoiDung;
using Microsoft.AspNetCore.Identity;

namespace WebsiteSmartHealthHome.Repositories.QLNguoiDung
{
    public interface INguoiDungRepository
    {
        Task<string> GetHoTenByEmailAsync(string email);
        Task<string> GetHoTenByUserNameAsync(string userName);
        Task<string> GetHoTenBySDTAsync(string sDT);

        Task<ThongTinNguoiDung> FindByEmailOrSDTOrUserNameAsync(string loginInput);
        // Lấy danh sách người dùng theo trạng thái hoạt động
        Task<IEnumerable<ThongTinNguoiDung>> LayDanhSachTheoTrangThaiHoatDongAsync();
    }
}