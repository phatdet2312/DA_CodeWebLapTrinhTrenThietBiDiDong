using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;

namespace WebsiteSmartHealthHome.Models.QuanLyCanHo
{
    public class CanHo
    {
        [Key]
        public int MaCanHo { get; set; }
        [Required]
        public int MaTang {  get; set; }
        public int? MaHienTrang { get; set;}

        [Required, StringLength(200)]
        public string TenCanHo { get; set; }
        [Required, Range(1, 10)]
        public int ViTriDay { get; set; }// vị trí dãy của căn hộ ở tầng đó 
        [Required, Range(0, 10000)]
        public int ThuTu { get; set; }//thứ tự căn hộ, hay còn goi sô căn hộ,
                                        //đánh số để xếp căn hộ
                                        //dùng để xác định thứ tự phòng liền kề trong dãy

        [Range (0.01, 10000000000000.00)]
        public long? Gia {  get; set; }//giá bán

        public long? GiaThue { get; set; }//GiaThue
        public int? MaMucTT { get; set; }
        public string? MoTa { get; set; }
        public double? Dai { get; set; }
        public double? Rong { get; set; }
        public double? Cao { get; set; }
        public string? UrlAnh { get; set; }
        public string? TamNhin { get; set; }//view nhìn là gì
        public bool TTDeXuat { get; set; } = true; // Thuộc tính để admin chọn căn hộ đề xuất
        public bool TTHienThi { get; set; } = true;

        //khóa ngoại 1 tầng có nhiều căn hộ
        [ForeignKey("MaTang")]
        public Tang Tang { get; set; }//tầng không được null, xóa tầng thì xóa căn hộ 

        //1 hiện trạng có thê dùng cho nhiều căn hộ 
        [ForeignKey("MaHienTrang")]
        public HienTrang? HienTrang { get; set; } //nhận null khi xóa hiện trạng

        [ForeignKey("MaMucTT")]
        public TTTTvaMucTT? TTTTvaMucTT { get; set; }

        //? Cho Phép null hoặc có thể tạo bản ghi sau (?)
        public List<Phong>? Phongs {  get; set; }//cha->con 1 căn hộ có nhiều phòng
        public List<DSA_CanHo>? DSA_CanHos { get; set; }//cha->con 1 căn hộ có nhiều ảnh
        public List<CT_NoiThat>? CT_NoiThats { get; set; }//cha->con 1 căn hộ có nhiều nội thất

        public List<CT_DichVu>? CT_DichVus { get; set; }
        public List<HopDong>? HopDongs { get; set; }

    }
}
