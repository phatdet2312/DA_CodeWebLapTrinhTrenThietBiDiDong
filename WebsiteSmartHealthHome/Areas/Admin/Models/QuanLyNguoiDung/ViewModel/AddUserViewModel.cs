using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Areas.Admin.Models.QuanLyNguoiDung.ViewModel
{
    public class AddUserViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public List<string> SelectedRoles { get; set; }
        public List<string> AllRoles { get; set; }
    }
}
