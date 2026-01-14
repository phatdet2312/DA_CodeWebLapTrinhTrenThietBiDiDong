using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS
{
    public class DSA_CanHo
    {
        [Key]
        public int MaAnh { get; set; }
        public int MaCanHo { get; set; }
        public string UrlAnh { get; set; }
        [ForeignKey("MaCanHo")] 
        public CanHo CanHo { get; set; }

    }
}
