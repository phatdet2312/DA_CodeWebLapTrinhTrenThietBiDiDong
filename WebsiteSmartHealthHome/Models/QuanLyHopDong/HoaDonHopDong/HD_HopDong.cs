using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyPTTT;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    public class HD_HopDong//Hóa đơn thanh toán hợp đông
    {
        [Key] // Đánh dấu là khóa chính
        public int MaHDHD { get; set; }//Mã hóa đơn hợp đồng
        public int? MaHopDong { get; set; }
        public int? MaPT { get; set; }
        public DateTime NgayThanhToan { get; set; }//ngày thanh toán
        public string? GhiChu {  get; set; }

        [ForeignKey("MaHopDong")]
        public HopDong? HopDong { get; set; }// cho phép xóa hợp đồng nhận null
                                             // nhưng không được xóa hóa đơn

        [ForeignKey("MaPT")]
        public PTTT? PTTT { get; set; }// cho phép xóa PTTT nhận null
                                       // nhưng không được xóa hóa đơn

        public List<LS_TTHDHD>? LS_TTHDHDs { get; set; }
        public List<CT_HDHD>? CT_HDHDs { get; set; }

    }
}
