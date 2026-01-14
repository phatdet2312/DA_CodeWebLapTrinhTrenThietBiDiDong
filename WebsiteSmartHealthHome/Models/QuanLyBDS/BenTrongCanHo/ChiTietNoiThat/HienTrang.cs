using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat
{
    public class HienTrang
    {
        [Key]
        public int MaHienTrang { get; set; }
        [Required, StringLength(50)]
        public string TenHienTrang { get; set; }//mới, cũ, hư hỏng,....

        [Range(1, 100)]
        public int MucDo {  get; set; } //bao nhiêu: ví dụ 100 (tức 100% mới).
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public List<CT_NoiThat>? CT_NoiThats { get; set; }//1 hiện trạng có thể xuất hiện trên nhiều chi tiết nội thất
        public List<CanHo>? CanHos { get; set; }//1 hiện trạng có thể xuất hiện trên nhiều căn hộ
    }
}
