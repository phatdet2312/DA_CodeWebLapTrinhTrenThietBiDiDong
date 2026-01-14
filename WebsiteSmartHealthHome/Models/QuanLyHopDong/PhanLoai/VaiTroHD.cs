using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai
{
    public class VaiTroHD
    {
        [Key]
        public int MaVaitroHD { get; set; }
        [Required, StringLength(50)]
        public string TenVaiTro { get; set; }
        public string GhiChu { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public List<HopDong>? HopDongs { get; set; }
    }
}
