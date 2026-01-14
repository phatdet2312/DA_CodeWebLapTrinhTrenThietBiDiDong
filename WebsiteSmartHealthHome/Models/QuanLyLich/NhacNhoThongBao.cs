using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Models.QuanLyLich
{
    public class NhacNhoThongBaoThong 
    {
        [Key]
        public int MaNhacNho { get; set; }

        public int MaSuKien { get; set; }

        [Required]
        public string NoiDung { get; set; }//nội dung

        [Required]
        public DateTime ThoiGianNhac { get; set; }//thời igan nhắc


        [ForeignKey("MaSuKien")]//1 sự kiện có thể gửi nhiều lần nhắc nhở
        public SuKien? SuKien { get; set; } 
    }
}
