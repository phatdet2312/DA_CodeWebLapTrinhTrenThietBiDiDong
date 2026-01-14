using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai
{
    public class LoaiHopDong
    {
        [Key]
        public int MaLoaiHD { get; set; }
        [Required, StringLength(50)]
        public string TenLoai { get; set; }
        public string GhiChu { get; set; }
        public bool TTHienThi { get; set; } = true; // Mặc định hiển thị
        public List<HopDong>? HopDongs { get; set; }
    }
}
