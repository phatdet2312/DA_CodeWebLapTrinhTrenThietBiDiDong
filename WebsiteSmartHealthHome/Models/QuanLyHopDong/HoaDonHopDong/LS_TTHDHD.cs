using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyTrangThai;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    public class LS_TTHDHD
    {
        [Key]
        public int MaLS { get; set; } // Mã lịch sử (khóa chính)

        public int MaHDHD { get; set; } // Số hóa đơn (khóa ngoại)

        public int? MaTT { get; set; } // Mã trạng thái (khóa ngoại)

        [Required]
        public DateTime ThoiGianThayDoi { get; set; } // Thời gian thay đổi trạng thái

        public string? GhiChu { get; set; } // Ghi chú (tùy chọn)

        [ForeignKey("MaHDHD")]
        public HD_HopDong HD_HopDong { get; set; } // Quan hệ với Hóa đơn thanh toán hợp đồng

        [ForeignKey("MaTT")]
        public TrangThai? TrangThai { get; set; } // Quan hệ với TrangThai
        public List<TB_GmailHDHD>? TB_GmailHDHDs { get; set; }
    }
}
