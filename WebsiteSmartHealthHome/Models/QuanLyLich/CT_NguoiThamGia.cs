using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLyLich
{
    [PrimaryKey(nameof(MaKH), nameof(MaSuKien))]
    public class CT_NguoiThamGia
    {
        public int MaKH {  get; set; }
        public int MaSuKien { get; set; }
        public int VaiTroSuKien { get; set; }
        public DateTime ThoiGianThamGia { get; set; }

        [ForeignKey("MaKH")] //1 khách hàng có thể tham gia nhiều sự kiện
        public KhachHang KhachHang { get; set; }

        [ForeignKey("MaSuKien")]// mỗi sự kiện có thể có nhiều khách hàng
        public SuKien SuKien { get; set; }

    }
}
