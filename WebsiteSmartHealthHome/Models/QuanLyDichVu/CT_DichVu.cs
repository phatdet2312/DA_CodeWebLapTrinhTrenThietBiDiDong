using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    [PrimaryKey(nameof(MaDV), nameof(MaCanHo), nameof(MaKy))]
    public class CT_DichVu //chi tiết kỳ đó căn hộ đó có dịch vụ nào
    {
        public int MaDV { get; set; }
        public int MaCanHo { get; set; }
        public int MaKy { get; set; }

        [Range(0.01, 1000000000.00)]
        public long? Gia { get; set; }
        public DateTime? NgayDenHan { get; set; } = null;
        public string? GhiChu { get; set; }

        public string? urlAnh { get; set; }//ảnh minh chứng cho dịch vụ
        
        [ForeignKey("MaDV")]
        public DichVu DichVu { get; set; }

        [ForeignKey("MaCanHo")]
       public CanHo CanHo { get; set; }

      

        [ForeignKey("MaKy")]
        public Ky ky { get; set; }

        public List<CT_HDDV>? CT_HDDVs { get; set; }
    }

}
