using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NuGet.Packaging;

namespace WebsiteSmartHealthHome.Models.QuanLyChat
{
    public class LS_TaiFile
    {
        [Key]
        public int MaLST { get; set; }
        
        public int MaFile  { get; set; }
        public int? MaLapChat { get; set; }
        public int? MaKH { get; set; }
        public DateTime NgayTai { get; set; }//Ngày tải file
        public bool? TrangThai { get; set; } = null ;

        [ForeignKey("MaFile")]
        public FileChat FileChat { get; set; }

        [ForeignKey("MaLapChat, MaKH")]
        public CT_LapChat? CT_LapChat { get; set; }
    }
}
