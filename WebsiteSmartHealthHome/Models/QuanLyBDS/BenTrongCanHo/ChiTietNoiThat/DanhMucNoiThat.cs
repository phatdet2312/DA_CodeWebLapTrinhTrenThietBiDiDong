using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat
{
    public class DanhMucNoiThat //Danh mục nội thất ví dụ: điện tử, gia dụng,....
    {
        [Key]
        public int MaDMNT { get; set; }
        [Required, StringLength(100)]
        public string TenDMNT { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public bool TTDeXuat { get; set; } = false; // Mặc định không đề xuất
        public List<NoiThat>? NoiThats { get; set; }//1 danh mục có nhiều nội thất
    }
}
