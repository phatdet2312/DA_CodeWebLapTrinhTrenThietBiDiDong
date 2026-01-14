using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    [PrimaryKey(nameof(MaLoaiTT), nameof(MaCanHo), nameof(MaKyTT))]
    public class CT_ThanhToan //chi tiết kỳ đó căn hộ đó có dịch vụ nào
    {
        public int MaLoaiTT { get; set; }
        public int MaCanHo { get; set; }
        public int MaKyTT { get; set; }

        [Range(0.01, 1000000000.00)]
        public long? Gia { get; set; }
        public DateTime? NgayDenHan { get; set; } = null;
        public string? GhiChu { get; set; }


        [ForeignKey("MaLoaiTT")]
        public LoaiTTHD LoaiTTHD { get; set; }

        [ForeignKey("MaCanHo")]
        public CanHo CanHo { get; set; }



        [ForeignKey("MaKyTT")]
        public KyTT kyTT { get; set; }

        public List<CT_HDHD>? CT_HDHDs { get; set; }
    }
}
