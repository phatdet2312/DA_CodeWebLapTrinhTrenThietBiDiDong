using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat
{
    public class DSA_NoiThat
    {
        [Key]
        public String MaAnh { get; set; }//1 ảnh nội thất chỉ thuộc về 1 căn hộ
        public int MaCanHo { get; set; }
        public int MaNoiThat { get; set; }
        public int MaHienTrang { get; set; }
        public string UrlAnh { get; set; }

        [ForeignKey("MoiThat, MaCanHo, MaHienTrang")]
        public CT_NoiThat CT_NoiThat { get; set; }//1 ảnh chi thuộc 1 chi tiết nội thất,
                                                  //không nhận null,
                                                  //xóa CT_NoiThat thì ảnh xóa theo
    }
}
