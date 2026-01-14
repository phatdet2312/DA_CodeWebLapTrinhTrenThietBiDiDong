using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    [PrimaryKey(nameof(MaDV), nameof(MaCanHo), nameof(MaKy), nameof(MaHDDV))]
    public class CT_HDDV
    {
        public int MaDV { get; set; }
       public int  MaCanHo { get; set; }
        public int MaKy { get; set; }
      public int MaHDDV { get; set; }

        public int SL { get; set; }
        public long DonGia { get; set; }

        

        [ForeignKey("MaDV, MaCanHo, MaKy")]
        public CT_DichVu? CT_DichVu { get; set; }
        [ForeignKey("MaHDDV")]
        public HD_DichVu HD_DichVu { get; set; } = null!;
    }
}
