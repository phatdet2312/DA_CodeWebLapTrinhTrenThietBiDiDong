using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    public class TBGmailHDDV
    {
        [Key]
        public int MaTB { get; set; }

        public int MaLS { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime ThoiGianGui { get; set; }


        [ForeignKey("MaLS")]
        public LS_TTHDDV? LS_TTHDDV { get; set; } // Quan hệ với HoaDon
    }
}
