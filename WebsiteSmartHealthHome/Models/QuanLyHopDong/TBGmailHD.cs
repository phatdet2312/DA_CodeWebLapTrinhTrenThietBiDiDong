using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong
{
    public class TBGmailHD
    {
        [Key]
        public int MaTB { get; set; }

        public int MaHopDong { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime ThoiGianGui { get; set; }

        [ForeignKey("MaHopDong")]
        public HopDong HopDong { get; set; }//XÓA HỢP ĐỒNG THÌ TBGMAIL XÓA THEO
    }
}
