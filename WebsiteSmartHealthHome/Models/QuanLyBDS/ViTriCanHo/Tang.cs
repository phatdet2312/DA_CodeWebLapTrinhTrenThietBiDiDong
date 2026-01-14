using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo
{
    public class Tang
    {
        [Key]
        public int MaTang { get; set; }
        [Required]
        public int MaToaNha { get; set; }
        [Required, StringLength(100)]
        public String TenTang { get; set; }
        [Required]
        public int SoHanhLang { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public bool TTDeXuat { get; set; } = false; // Mặc định không đề xuất
        [ForeignKey ("MaToaNha")]   
        public ToaNha ToaNha { get; set; }//1 tầng chỉ thuộc về 1 căn hộ,
                                          //xóa tòa nhà thì tầng xóa theo
        
        public List<CanHo>? CanHos { get; set; }//quan hệ cha->con
                                              //1 tầng có nhiều căn hộ
    }
}
