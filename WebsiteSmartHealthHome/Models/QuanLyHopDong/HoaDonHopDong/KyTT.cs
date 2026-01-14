using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    public class KyTT
    {

        [Key]
        public int MaKyTT { get; set; }
        public string TenKyTT { get; set; }
        public List<CT_ThanhToan>? CT_ThanhToans { get; set; }

    }
}
