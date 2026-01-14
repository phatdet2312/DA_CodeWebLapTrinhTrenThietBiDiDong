using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLyBanBe
{
    [PrimaryKey(nameof(MaKHGui), nameof(MaKHNhan))]
    public class BanBe
    {
        [Required]
        public int MaKHGui { get; set; }
        [Required]
        public int MaKHNhan { get; set; }

        public DateTime NgayGui { get; set; }//ngày kết bạn
        public DateTime? NgayDongY { get; set; } = null;//ngày kết bạn
        public bool TrangThai { get; set; } = false; //false = chờ đồng ý, true = đã đồng ý 
       
        [ForeignKey("MaKHGui")]
        public KhachHang KhachHangGui { get; set; }
        [ForeignKey("MaKHNhan")]
        public KhachHang KhachHangNhan { get; set; }
    }
}
