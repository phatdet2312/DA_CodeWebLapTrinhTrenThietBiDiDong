using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo
{
    public class Phong
    {
        [Key]
        public int MaPhong { get; set; }
        [Required]
        public int MaCanHo { get; set; }
        [Required, StringLength(100)]
        public String TenPhong { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public bool TTDeXuat { get; set; } = false; // Mặc định không đề xuất
        
        [ForeignKey("MaCanHo")]
        public CanHo CanHo { get; set; }//1 phòng chỉ thuộc về 1 căn hộ,
                                        //xóa căn hộ thì phòng xóa theo

        public List<DSA_Phong>? DSA_Phongs { get; set; }//quan hệ cha->con
                                                //1 phòng có nhiều  ảnh
    }
}
