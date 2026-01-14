using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong
{
    [PrimaryKey(nameof(MaLoaiTT), nameof(MaCanHo), nameof(MaKyTT), nameof(MaHDHD))] // Định nghĩa khóa chính composite
    public class CT_HDHD //Chi tiết hóa đơn hợp đồng
    {
        [Required]
        public int MaLoaiTT { get; set; }
        [Required]
        public int MaCanHo { get; set; }//thah toán căn hộ nào
        [Required]
        public int MaKyTT { get; set; }//thah toán căn hộ nào
        [Required]
        public int MaHDHD { get; set; }



        public int SL { get; set; }
        public int? PhanTramThuc { get; set; }//% thực lấy từ MucDo của TTTT&MucTT 
                                              //chỉ xuất hiện khi thanh toán trên web
                                              //có thể có hoặc hkông không ảnh hưởng tính toán.
        public long DonGia { get; set; } 

        [ForeignKey("MaLoaiTT, MaCanHo, MaKyTT")]
        public CT_ThanhToan? CT_ThanhToan { get; set; }

        [ForeignKey("MaHDHD")]
        public HD_HopDong HD_HopDong { get; set; }//hóa đơn xóa thì CT xóa theo

      
    }
}
