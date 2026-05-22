using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCoursePlatform.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders başlığı zorunludur")]
        [Display(Name = "Ders Başlığı")]
        public string Title { get; set; }

        [Display(Name = "Video URL")]
        public string? VideoUrl { get; set; }

        [Display(Name = "Ders İçeriği")]
        public string Content { get; set; }

        [Display(Name = "Ders Sırası")]
        public int Order { get; set; }

        [Display(Name = "Ders Süresi (dakika)")]
        public int? Duration { get; set; }

        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
    }
}