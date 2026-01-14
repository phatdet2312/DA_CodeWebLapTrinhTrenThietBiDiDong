using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLySucKhoe
{
    public class ChiSoSucKhoe
    {
        [Key]
        public int MaSucKhoe { get; set; }
        public int MaKH {  get; set; }
        public double? NhipTim_Bpm {  get; set; }
        public double? OxyMau_Sp02 { get; set; }
        public int? NhipTho_Breath { get; set; }
        public string? HuyetAp_Pressure { get; set; }
        public string? DoCanThang_Stress { get; set; }
        public double? HVR {  get; set; }
        public DateTime ThoiGianDo {  get; set; }

        [ForeignKey("MaKH")]
        public KhachHang KhachHang { get; set; }
    }
}
