namespace WebsiteSmartHealthHome.Areas.Admin.Models.QuanLyNguoiDung.ViewModel
{
    public class UserDetailsViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string HoTen { get; set; }
        public bool IsLocked { get; set; }
        public List<string> Roles { get; set; }
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public DateTime? NgaySinhKH { get; set; }
        public string DiaChiKH { get; set; }
        public string DTKH { get; set; }
        public string EmailKH { get; set; }
        public string AvatarUrl { get; set; }
        public bool IsSuperAdmin { get; set; }
    }
}
