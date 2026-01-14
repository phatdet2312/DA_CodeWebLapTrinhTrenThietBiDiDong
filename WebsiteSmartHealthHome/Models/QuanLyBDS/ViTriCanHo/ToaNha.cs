using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo
{
    public class ToaNha
    {
        [Key]
        public int MaToaNha { get; set; }
        [Required, StringLength(100)]
        public String TenToaNha { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public bool TTDeXuat { get; set; } = false; // Mặc định không đề xuất
        public List<Tang>? Tangs { get; set; }//quan hệ cha->con
                                              //1 toàn nhà có nhiều tầng

    }
}
