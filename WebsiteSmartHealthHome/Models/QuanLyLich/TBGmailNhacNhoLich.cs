using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyLich
{
    public class TBGmailNhacNhoLich
    {
        [Key]
        public int MaTB { get; set; }

        public int MaSuKien { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime ThoiGianGui { get; set; }


        [ForeignKey("MaSuKien")]//1 sự kiện có thể gửi nhiều lần nhắc nhở
        public SuKien? SuKien { get; set; }
    }
}
