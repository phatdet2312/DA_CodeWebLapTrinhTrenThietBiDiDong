

using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLyTrangThai
{
    public class TrangThai
    {
        [Key] // Đánh dấu là khóa chính
        public int MaTT { get; set; } // Khóa chính

        [Required, StringLength(50)]
        public string TenTT { get; set; }
        public string? UrlAnh { get; set; }

        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị

        public List<LS_TTHDHD>? LS_TTHDHDs { get; set; }
    }
}