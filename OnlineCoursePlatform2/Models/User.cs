using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCoursePlatform.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Email zorunludur")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        public string Sifre { get; set; }

        public string? Ad { get; set; }
        public string? Soyad { get; set; }

        public bool IsAdmin { get; set; } = false;

        public DateTime? OlusturulmaTarihi { get; set; }

        public string? ProfilResmi { get; set; }
    }
}