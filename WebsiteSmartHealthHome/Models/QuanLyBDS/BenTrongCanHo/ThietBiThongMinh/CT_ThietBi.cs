using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh
{
    public class CT_ThietBi
    {
        [Key]
        public int MaCT { get; set; }

        public int MaPhong { get; set; }
        public int MaLoaiTB { get; set; }

        [Required, StringLength(200)]
        public string TenThietBi { get; set; } = "Thiết bị mới";

        public string? HangSanXuat { get; set; } // Tuya, Lumi, Xiaomi, Aqara...

        public string? DeviceId { get; set; } // ID thiết bị thật (nếu kết nối sau)

        public bool TrangThai { get; set; } = false; // Bật = true

        public int? NhietDo { get; set; } // Chỉ dùng cho điều hòa
        public int? AmLuong { get; set; } // Chỉ dùng cho loa

        public int? DoMoRem { get; set; } // 0-100% cho rèm
        public DateTime ThoiGianThayDoi { get; set; }
        public DateTime ThoigianOnlineCuoi { get; set; }


        [ForeignKey("MaPhong")]
        public Phong? Phong { get; set; }

        [ForeignKey("MaLoaiTB")]
        public LoaiThietBi LoaiThietBi { get; set; }
    }
}
