using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT
{
    public class TTTTvaMucTT //Thanh toán tối thiểu và mức thanh toán
    {
        [Key]
        public int MaMucTT {  get; set; }
        public String Ten { get; set; }
        [Required]
        [Range(1, 100)]
        public int MucDo { get; set; }
        public bool TTHienThi { get; set; } = true;

        public List<CanHo>? CanHos {get; set; }


    }
}
