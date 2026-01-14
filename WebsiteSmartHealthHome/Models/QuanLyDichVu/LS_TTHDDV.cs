using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyTrangThai;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    public class LS_TTHDDV
    {
        [Key]
        public int MaLS { get; set; } // Mã lịch sử (khóa chính)

        public int MaHDDV { get; set; } // Số hóa đơn (khóa ngoại)

        public int MaTT { get; set; } // Mã trạng thái (khóa ngoại)

        [Required]
        public DateTime ThoiGianThayDoi { get; set; } // Thời gian thay đổi trạng thái

        public string? GhiChu { get; set; } // Ghi chú (tùy chọn)

        [ForeignKey("MaHDDV")]
        public HD_DichVu? HD_DichVu { get; set; } // Quan hệ với HoaDon


        [ForeignKey("MaTT")]
        public TrangThai? TrangThai { get; set; } // Quan hệ với TrangThai


        public List<TBGmailHDDV>? TBGmailHDDVs { get; set; }//LIST THÔNG BÁO ĐÃ GỬI
    }
}
