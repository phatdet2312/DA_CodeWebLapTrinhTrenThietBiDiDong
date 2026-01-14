using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{

    public class DichVu
    {
        [Key]
        public int MaDV { get; set; }
        public string TenDV {  get; set; }
        public bool TTHienThi { get; set; } = true;
        public string? UrlIcon { get; set; }
        public List<CT_DichVu>? CT_DichVus { get; set; }
    }
}
