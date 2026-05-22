using System.ComponentModel.DataAnnotations;

namespace OnlineCoursePlatform.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        public string Description { get; set; }

        // Bir kategoride birden çok kurs olabilir
        public List<Course> Courses { get; set; }
    }
}