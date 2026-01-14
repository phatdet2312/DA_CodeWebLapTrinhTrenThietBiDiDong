using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLySucKhoe
{
    public class TBGmailSucKhoe
    {
        [Key]
        public int MaTB { get; set; }

        public int MaSucKhoe { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime ThoiGianGui { get; set; }

        public bool TrangThaiXemTB { get; set; } = false;

        [ForeignKey("MaSucKhoe")]
        public ChiSoSucKhoe ChiSoSucKhoe { get; set; }//XÓA HỢP ĐỒNG THÌ TBGMAIL XÓA THEO
    }
}
