using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;

namespace WebsiteSmartHealthHome.Models.QuanLyChat
{
    [PrimaryKey(nameof(MaLapChat), nameof(MaKH))]
    public class CT_LapChat
    {
        //chat phân làm 2 loại: chat 2 người là chat cá nhân 1-1 (ko thêm bản ghi cho nhóm này)
        //từ 3 người trở lên xem như là chat nhóm -> cho phép thêm thành viên
        [Required, Column(Order = 0)]
        public int MaLapChat { get; set; } // Khóa chính từ NoiThat

        [Required, Column(Order = 1)]
        public int MaKH { get; set; }// Khóa chính từ căn hộ


        public string? Ten { get; set; } = null;//đối với nhóm 2 người, đây là tên Chat nếu có
                                        //đối với nhóm >=3 người đây là tên riêng
                                        //hiển thị trong nhóm
        public DateTime NgayThemThanhVien { get; set; }//Ngày thêm thành viên
        public bool TTHienThi { get; set; } = true;//chức năng tương lai hiện/ẩn trò chuyện (không cần quan tâm)
        public DateTime? NgayDocTin { get; set; }
        public DateTime? NgayXoaTin { get; set; }//ngày mà thành viên của nhóm này xoá tin nhắn
                                                 //không phải ngày toàn bộ tin trong bảng TinNhan bị xoá
                                                 //dùng để xác định khoảng thời gian tin nhắn hiển thị
                                                 //theo nhu cầu thành viên. tin nhắn trước ngày này sẽ không
                                                 //hiển thị với thành viên đó


        [ForeignKey("MaLapChat")]
        public LapChat LapChat { get; set; }

        [ForeignKey("MaKH")]
        public KhachHang KhachHang { get; set; }

        public List<TinNhan>? TinNhans { get; set; }
        public List<LS_TaiFile>? lS_TaiFiles { get; set; }
        


    }
}
