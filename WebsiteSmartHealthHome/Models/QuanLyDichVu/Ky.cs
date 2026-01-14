using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.QuanLyDichVu
{
    public class Ky
    {
      
        [Key]
        public int MaKy { get; set; }
        public string TenKy { get; set; }
        public List<CT_DichVu>? CT_DichVus { get; set; }

    }
}
