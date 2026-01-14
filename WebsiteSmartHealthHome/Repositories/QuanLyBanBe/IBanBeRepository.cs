using WebsiteSmartHealthHome.Models.QuanLyBanBe;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBanBe
{
    public interface IBanBeRepository
    {
        Task<IEnumerable<BanBe>> GetAllAsync();  // Lấy tất cả bản ghi BanBe
        Task<BanBe> GetByIdAsync(int maKHGui, int maKHNhan);  // Lấy theo khóa chính kép
        Task<BanBe> KiemTraBanGhiBanBEAsync(int maKH1, int maKH2);
        Task ThemAsync(BanBe banBe);  // Thêm bản ghi mới
        Task CapNhatAsync(BanBe banBe);  // Cập nhật (ví dụ: TrangThai)
        Task XoaAsync(int maKHGui, int maKHNhan);  // Xóa theo khóa chính kép

        // Lấy danh sách bạn bè của một khách hàng (TrangThai = true)
        Task<IEnumerable<BanBe>> LayDanhSachBanBeCuaKhachHangAsync(int maKH);

        Task<IEnumerable<BanBe>> LayYeuCauDaGuiAsync(int maKHGui);
        Task<IEnumerable<BanBe>> LayYeuCauKetBanAsync(int maKHNhan);
    }
}