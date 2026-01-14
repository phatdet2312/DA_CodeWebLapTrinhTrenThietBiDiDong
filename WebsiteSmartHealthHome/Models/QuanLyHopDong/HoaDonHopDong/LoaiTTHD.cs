using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    public class LoaiTTHD
    {
        [Key]
        public int MaLoaiTT { get; set; }
        public string TenLoaiTT { get; set; }
        public bool TTHienThi { get; set; } = true;
        public string? UrlIcon { get; set; }
        public List<CT_ThanhToan>? CT_ThanhToans { get; set; }
    }
}
