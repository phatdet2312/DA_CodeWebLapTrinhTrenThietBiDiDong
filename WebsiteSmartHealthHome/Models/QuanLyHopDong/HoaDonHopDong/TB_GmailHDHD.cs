using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    public class TB_GmailHDHD
    {
        [Key]
        public int MaTB { get; set; }

        public int MaLS { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime ThoiGianGui { get; set; }

        [ForeignKey("MaLS")]
        public LS_TTHDHD LS_TTHDHD { get; set; }
    }
}
