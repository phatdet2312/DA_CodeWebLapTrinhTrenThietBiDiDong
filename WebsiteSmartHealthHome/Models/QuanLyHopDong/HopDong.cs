using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyPTTT;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using WebsiteSmartHealthHome.Models.QuanLyNhanVien;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;

namespace WebsiteSmartHealthHome.Models.QuanLyHopDong
{
    public class HopDong
    {

        [Key] // Đánh dấu là khóa chính
        public int MaHopDong { get; set; }//Định danh duy nhất hợp đồng
        public int MaKH { get; set; }//khóa ngoại từ KhachHang
        public int MaCanHo { get; set; }//Khóa ngoại từ CanHo
        public int MaLoaiHD { get; set; }//phân biệt: Mua, thuê,...
        public int MaVaiTroHD { get; set; }//phân biệt: Chủ, ở ghép,....
        public int? MaNV {  get; set; }//nhân viên xử lý
        public long? GiaTriCanHo { get; set; }//giá trị tại thời điểm lặp hợp đồng
        public long? GiaThoaThuan { get; set; }//có thể là giá bán thực tế hoặc giá cho thuê
        public DateTime NgayLap { get; set; }//ngày đăng kí lặp hợp đồng
        public DateTime? NgayXuLyDuKien { get; set; }//ngày xử lý hợp đồng
        public DateTime? NgayHieuLuc { get; set; }//ngày hiệu lực hợp đồng
        public DateTime? NgayHetHan { get; set; }
        public string? DiaChiKyHopDong { get; set; }
        public string? UrlAnhHD { get; set; }
        public string? SDTNhanLienLac { get; set; }
        public int SoLanDoiTT { get; set; } = 0;
        public bool? TrạngThaiHD { get; set; } = null;//0 = đã hủy/hoặc chờ ký
                                                      //1 = đã ký, không cho phép sửa hợp đồng

        [ForeignKey("MaKH")]
        public KhachHang KhachHang { get; set; }//1 hợp đồng chỉ thuộc 1 khách hàng,
                                                //khi xóa khách hàng hợp đồng xóa theo

        [ForeignKey("MaCanHo")]
        public CanHo CanHo { get; set; }

        [ForeignKey("MaLoaiHD")]
        public LoaiHopDong LoaiHopDong { get; set; }

        [ForeignKey("MaVaiTroHD")]
        public VaiTroHD VaiTroHD { get; set; }

        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }//1 hợp đồng chỉ có 1 nhân viên quản lý,
                                               //khi xóa nhân viên hợp đồng thành null,
                                               //cài đặt thành NoAction để sử lý set null thủ công
        public List<HD_HopDong>? HD_HopDongs { get; set; }
        public List<DSA_HopDong>? DSA_HopDongS { get; set; }

    }
}
