using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebsiteSmartHealthHome.Models.NguoiDung
{
    public class ThongTinNguoiDung : IdentityUser
    {
        [Required]
        public string HoTen { get; set; }
        public string? DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? SDT { get; set; }
        public bool IsSuperAdmin { get; set; } // Thêm thuộc tính này

        // Bổ sung cho theo dõi hoạt động (không ảnh hưởng chức năng cũ)
        public DateTime? ThoiGianBatDauOnline { get; set; } // Thời gian bắt đầu online có đăng nhập
                                                            // và có trong giao diện web, mỗi khi vào web
                                                            //sẽ cập nhật 1 lần duy nhất
                                                            //đồng thời ThoiGianOffine = ThoiGianBatDauOnline
                                                            //TrangThaiHoatDong = true
                                                            //cho đến khi thoát web hoặc đăng xuất

        public DateTime? ThoiGianOffline { get; set; } = null; // Thời gian offline thoát khỏi web này
                                                              //khi trangthaihoatdong = true, thì mỗi 3p kiểm tra 1 lần 
                                                              //nếu thấy người dùng đang online thì cập nhật vào đây
                                                              //nếu không thấy người dùng thì cập nhật lần cuối
                                                              //sau đó TrangThaiHoatDong = false
        public bool TrangThaiHoatDong { get; set; } = false; //false = 0 off, true =1 onl
    }
}
