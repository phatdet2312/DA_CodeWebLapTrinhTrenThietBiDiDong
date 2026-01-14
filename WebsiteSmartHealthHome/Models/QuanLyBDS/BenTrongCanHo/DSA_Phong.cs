using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo
{
    public class DSA_Phong
    {
        [Key]
        public int MaAnh { get; set; }
        public int MaPhong { get; set; }
        public string UrlAnh { get; set; }
        
        [ForeignKey("MaPhong")]
        public Phong Phong { get; set; }//1 ảnh chỉ thuộc 1 phòng,
                                        //xóa phòng thì ảnh xóa theo
    }
}
