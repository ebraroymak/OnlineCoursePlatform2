using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCoursePlatform.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // Hangi kullanıcı kaydoldu?
        public int UserId { get; set; }

        // Hangi kursa kaydoldu?
        public int CourseId { get; set; }

        // Ne zaman kaydoldu?
        public DateTime EnrolledAt { get; set; }

        // Kurs tamamlandı mı?
        public bool IsCompleted { get; set; }

        // Ne zaman tamamlandı? (null olabilir)
        public DateTime? CompletedAt { get; set; }

        // İlerleme yüzdesi (0-100)
        public int Progress { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }
    }
}