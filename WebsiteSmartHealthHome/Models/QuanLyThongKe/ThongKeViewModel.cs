namespace WebsiteSmartHealthHome.Models.QuanLyThongKe
{
    public class ThongKeViewModel
    {
        public string NgayThongKe { get; set; } // Ngày thống kê (định dạng dd-MM-yyyy)
        public int SoHopDongMoi { get; set; } // Số hợp đồng mới
        public int SoHoaDonThanhToan { get; set; } // Tổng số hóa đơn thanh toán (hợp đồng + dịch vụ)
        public double TongDoanhThu { get; set; } // Tổng doanh thu (hợp đồng + phí dịch vụ, triệu VND)
        public double DoanhThuHopDong { get; set; } // Doanh thu từ hợp đồng
        public double PhiDichVu { get; set; } // Phí từ dịch vụ (điện nước, sinh hoạt)
    }
}
