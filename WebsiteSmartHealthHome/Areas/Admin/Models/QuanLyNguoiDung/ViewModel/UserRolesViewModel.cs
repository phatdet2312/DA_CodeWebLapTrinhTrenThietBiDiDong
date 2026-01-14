namespace WebsiteSmartHealthHome.Areas.Admin.Models.QuanLyNguoiDung.ViewModel
{
    public class UserRolesViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string HoTen { get; set; }
        public List<string> Roles { get; set; }
        public List<string> AllRoles { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime? ThoiGianBatDauOnline { get; set; } // Thời gian bắt đầu online có đăng nhập
                                                            // và có trong giao diện web, mỗi khi vào web
                                                            //sẽ cập nhật 1 lần duy nhất
                                                            //đồng thời ThoiGianOffine = ThoiGianBatDauOnline
                                                            //TrangThaiHoatDong = true
                                                            //cho đến khi thoát web hoặc đăng xuất

        public DateTime? ThoiGianOffline { get; set;} // Thời gian offline thoát khỏi web này
                                                              //khi trangthaihoatdong = true, thì mỗi 3p kiểm tra 1 lần 
                                                              //nếu thấy người dùng đang online thì cập nhật vào đây
                                                              //nếu không thấy người dùng thì cập nhật lần cuối
                                                              //sau đó TrangThaiHoatDong = false
        public bool TrangThaiHoatDong { get; set; } //false = 0 off, true =1 onl
    }
}
