using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyPTTT;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    public class HD_DichVu
    {
        [Key]
        public int MaHDDV { get; set; }
        public int MaKH { get; set; }
        public int MaPT { get; set; }
        public DateTime NgayThanhToan { get; set; }//không null

        [ForeignKey("MaPT")]
        public PTTT? PTTT { get; set; }

        [ForeignKey("MaKH")]
        public KhachHang? KhachHang { get; set; }

        public List<CT_HDDV>? CT_HDDVs { get; set; }
        public List<LS_TTHDDV>? LS_TTHDDVs { get; set; }
    }
}


