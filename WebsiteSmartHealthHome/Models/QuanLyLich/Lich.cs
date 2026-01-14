using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLyLich
{
    public class Lich
    {
        [Key]
        public int MaLich {  get; set; }
        public int MaKH { get; set; }
        public string? TenLich { get; set; }
        public string? MauSac {  get; set; }
        public DateTime? ThoiGian { get; set; }
        public string? MoTa { get; set; }

        [ForeignKey("MaKH")] //1 khách hàng có nhiều lịch
        public KhachHang KhachHang { get; set; }
    }
}
