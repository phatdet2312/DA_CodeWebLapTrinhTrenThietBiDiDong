using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat
{
    public class NoiThat
    {
        [Key]
        public int MaNoiThat { get; set; }
        [Required]
        public int MaDMNT { get; set; }

        [Required, StringLength(100)]
        public string TenNoiThat { get; set; }

        [Range(0.01, 100000000000.00)]
        public long Gia { get; set; }
        public string MoTa { get; set; }
        public string? UrlAnh { get; set; }
        public bool TTDeXuat { get; set; } = false;
        public bool TTHienThi { get; set; } = true;

        [ForeignKey("MaDMNT")]
        public DanhMucNoiThat DanhMucNoiThat { get; set; }//1 nội thất chi thuộc 1 danh mục, không nhận null

        public List<CT_NoiThat>? CT_NoiThats { get; set; }//1 nội thất có thể nhiều Chi tiết nội thất

    }
}
