using System.ComponentModel.DataAnnotations;
namespace StajyerUdemyCvApp.Web.Models
{
    public class AppUserUpdateModel
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="İsim gereklidir")]
        public string? FirstName { get; set; }
        [Required(ErrorMessage = "Soyisim gereklidir")]
        public string? LastName { get; set; }
        [Required(ErrorMessage = "Adres gereklidir")]
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Telefon numarası gereklidir")]
        public string? PhoneNumber { get; set; }
        public IFormFile? Picture { get; set; }
        [Required(ErrorMessage = "Ön yazı gereklidir")]
        public string? ShortDescription { get; set; }
    }
}
