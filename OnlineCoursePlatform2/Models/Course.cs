using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCoursePlatform.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UserId { get; set; }
        public int? CategoryId { get; set; }

        [Display(Name = "Kapak Resmi")]
        public string? CoverImageUrl { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        public virtual ICollection<Lesson>? Lessons { get; set; }
    }
}