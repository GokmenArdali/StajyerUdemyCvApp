using System.ComponentModel.DataAnnotations;

namespace StajyerUdemyCvApp.Web.Models
{
    public class AppUserLoginModel
    {
        [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
        public string UserName { get; set; } = default!;
        [Required(ErrorMessage ="Şifre gereklidir.")]
        public string Password { get; set; }=default!;
        public bool RememberMe { get; set; }
    }
}
