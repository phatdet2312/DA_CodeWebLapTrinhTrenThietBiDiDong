using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyNhanVien;

namespace WebsiteSmartHealthHome.Models.QuanLyChat
{
    public class TinNhan
    {
        [Key]
        public int MaTin { get; set; }
        [Required]
        public int MaLapChat { get; set; }
        [Required]
        public int MaKH { get; set; }
        public string? NoiDung {  get; set; }
        public DateTime NgayGui { get; set; }

        [ForeignKey("MaLapChat, MaKH")]
        public CT_LapChat CT_LapChat { get; set; }//1 tin nhắn chỉ thuộc 1 người trong nhóm chat

        public List<FileChat>? FileChats { get; set; }//1 tin nhắn có thể có nhiều file
    }
}
