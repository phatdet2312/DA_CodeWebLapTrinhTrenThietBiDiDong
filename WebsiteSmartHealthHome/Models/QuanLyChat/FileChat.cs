using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace WebsiteSmartHealthHome.Models.QuanLyChat
{
    public class FileChat //bảng lưu thông tin file
    {
        [Key]
        public int MaFile { get; set; }
        [Required]
        public int MaTin { get; set; }//khoá ngoại tham chiếu từ TinNhan,
                                      //để biết trong 1 tin có bao nhiêu file

        public string? TenFile { get; set; } //tên file khi gửi/tải về

        [Required, StringLength(10)]
        public string LoaiFile { get; set; } //pdf,docx,pptx,...

        [Required, Range(0, 100000000000000000)]
        public long KichThuoc { get; set; }//kích thước file

        [Required, StringLength(200)]
        public string DuongDan { get; set; }//không được null
        public bool TrangThai { get; set; } = true;// true = có sẳn, flose = đã xoá.


        [ForeignKey("MaTin")]
        public TinNhan TinNhan { get; set; }//1 tin nhắn chỉ thuộc 1 người trong nhóm chat

        public List<LS_TaiFile>? lS_TaiFiles { get; set; }
    
    }
}
