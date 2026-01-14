namespace WebsiteSmartHealthHome.Services.GuiEmailTHongBao
{
    public interface IEmailService
    {
        Task GuiEmailAsync(string emailNguoiNhan, string tieuDe, string noiDungHtml);
        Task GuiEmailThanhToanDichVuThanhCongAsync(int maHDDV, string emailKhachHang);
        Task GuiEmailThanhToanHopDongThanhCongAsync(int maHDHD, string emailKhachHang);
        Task GuiEmailCanhBaoSucKhoeAsync(int maSucKhoe, string emailNguoiNhan, string tenKH, List<string> chiSoBatThuong, DateTime thoiGianDo, string loiKhuyen = null);
        Task GuiEmailNhacNhoDoSucKhoeAsync(int maSucKhoe, string emailNguoiNhan, string tenKH, string thoiGianChuaDo = "một thời gian");
    }
}
