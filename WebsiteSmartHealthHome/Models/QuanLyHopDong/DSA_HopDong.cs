using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong
{
    public class DSA_HopDong
    {
        [Key]
        public int MaAnh { get; set; }
        public int MaHopDong { get; set; }
        public string UrlAnh { get; set; }
        [ForeignKey("MaHopDong")]
        public HopDong HopDong { get; set; }

    }
}
