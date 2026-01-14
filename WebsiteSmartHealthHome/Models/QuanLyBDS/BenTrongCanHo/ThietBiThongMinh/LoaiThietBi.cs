using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh
{
    public class LoaiThietBi
    {
        [Key]
        public int MaLoaiTB { get; set; }

        [Required, StringLength(100)]
        public string TenLoai { get; set; } // Đèn, Ổ cắm, Khóa cửa, Rèm, Điều hòa, Cảm biến...

        public string Icon { get; set; } // FontAwesome hoặc URL icon
        public string? MauSac { get; set; } = "#F28C38"; // Màu chủ đạo khi bật

        public List<CT_ThietBi> CT_ThietBis { get; set; }
    }
}
