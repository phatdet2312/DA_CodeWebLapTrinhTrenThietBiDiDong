using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLyLich
{
    public class SuKien
    {
        [Key]
        public int MaSuKien { get; set; }
        public int MaLich { get; set; }
        public string TieuDe { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGIanKetThuc { get; set; }
        public string? DiaDiem { get; set; }
        public string? MoTa { get; set; }

        [ForeignKey("MaLich")]// mỗi lịch có nhiều sự kiện
        public Lich Lich { get; set; }
    }
}
