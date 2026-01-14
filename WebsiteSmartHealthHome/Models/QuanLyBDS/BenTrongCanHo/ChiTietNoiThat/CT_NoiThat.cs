using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;

//bảng sinh ra từ quan hệ nhiều nhiều giữa NoiThat-CanHo-Hiện trạng
namespace WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat
{
    [PrimaryKey(nameof(MaNoiThat), nameof(MaCanHo), nameof(MaHienTrang))] // Định nghĩa khóa chính composite
    public class CT_NoiThat
    {
        [Required]
        public int MaNoiThat { get; set; } // Khóa chính từ NoiThat

        [Required]
        public int MaCanHo { get; set; }// Khóa chính từ căn hộ
        [Required]
        public int MaHienTrang { get; set; }// Khóa chính từ hiện trạng
        public int SL { get; set; } // Số lượng nội thất này trong căn hộ
        public long DonGia { get; set; } // Đơn giá của nó trong căn hộ này


        /*
         * MaCanho-MaNoiThat-MaHienTrang là khóa chính định danh duy nhất
        cho mỗi bản ghi trong CT_NoiThat. đọc kết hợp là mỗi bản ghi trong chi tiết
        nội thất thể hiện cho biêt bản ghi này là của căn hộ nào? dùng nọi thất gì?
        trình trạng ra sao?.
        */
        [ForeignKey("MaNoiThat")]
        public NoiThat NoiThat { get; set; }

        [ForeignKey("MaCanHo")]
        public CanHo CanHo { get; set; }
      
        [ForeignKey("MaHienTrang")]
        public HienTrang HienTrang { get; set; }

    }
}
