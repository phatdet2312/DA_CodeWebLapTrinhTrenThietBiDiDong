using System.ComponentModel.DataAnnotations;

namespace WebsiteSmartHealthHome.Models.NguoiDung
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email or Phone Number")]
        public string LoginInput { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
