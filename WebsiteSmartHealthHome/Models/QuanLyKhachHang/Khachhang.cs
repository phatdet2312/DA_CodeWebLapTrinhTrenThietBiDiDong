
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using WebsiteSmartHealthHome.Models.NguoiDung;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyChat;
using WebsiteSmartHealthHome.Models.QuanLyBanBe;



namespace WebsiteSmartHealthHome.Models.QuanLyKhachHang
{
    public class KhachHang
    {
        [Key] // Đánh dấu là khóa chính
        public int MaKH { get; set; } // Khóa chính
        public string UserId { get; set; } // Khóa ngoại trỏ đến AspNetUsers (ThongTinNguoiDung

        [Required, StringLength(100)]
        public string TenKH { get; set; }

        public DateTime? NgaySinhKH { get; set; }
        public string? DiaChiKH { get; set; }

        public string? DTKH { get; set; }
        public string? EmailKH { get; set; }
        public string? AvatarUrl { get; set; }

        [ForeignKey("UserId")]
        public ThongTinNguoiDung User { get; set; } // Quan hệ 1-1 với ThongTinNguoiDung
                                                    // xóa user sẽ xóa khách hàng
        public List<HopDong>? HopDongs { get; set; }
        public List<LapChat>? LapChats { get; set; }
        public List<CT_LapChat>? CT_LapChats { get; set; }



        // public GioHang.GioHang GioHang { get; set; } // Navigation property trỏ đến GioHang
    }
}