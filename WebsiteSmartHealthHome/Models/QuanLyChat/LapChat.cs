using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyNhanVien;

namespace WebsiteSmartHealthHome.Models.QuanLyChat
{
    public class LapChat //lapchat hay nói cách khách là tạo trò chuyện
    {
        [Key]
        public int MaLapChat { get; set; }
        //khi tạo nhóm chat bắt buộc có MaKH tạo, nhưng khi xoá KH cho phép null
        //vì chat không chỉ của riêng 1 người. 
        public int? MaKH { get; set; }//nếu người lặp chat không phải NV (UserId không có trong NhanVien)
                                     //thì khi lặp chỉ cần có MaKH, không cần MaNV
                                     //do đó MaNV cho phép null.
        public int? MaNV { get; set; }//Nếu người lặp chat là nhân viên thì có mã nhân viên
                                      // và có cả MaKH. 
        public string? Ten {  get; set; }//dành cho nhóm chat 3 người trở lên
        public string? AvatarNhom { get; set; } = null;//avartar nhóm nhiều, nhóm 1-1 avatar sẽ là ảnh đại diện
        public string? AnhNen { get; set; } = null;//ảnh nền trong nhóm chat 1-1 và nhiều.
        public DateTime NgayTao { get; set; }//Ngày tạo chat
        public bool TTHienThi { get; set; } = true;
        public DateTime? NgayTat { get; set; }//nếu TTHienThi = true thì NgayTat = null
                                              //Nếu TTHienThi = false thì cập nhật lại NgayTat
                                              //Qúa 15 ngày Xoá MaLapNhom này để xoá toàn bộ thông
                                              //tin về cuộc trò chuyện.
        [ForeignKey("MaKH")]
        public KhachHang? KhachHang { get; set; }//1 nhóm nhóm chat chỉ thuộc 1 khách hàng
        
        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }//1 nhóm nhóm chat chỉ do 1 nhân viên tạo

        public List<CT_LapChat>? CT_LapChats { get; set; }
    }
}
