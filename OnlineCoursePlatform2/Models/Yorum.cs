using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineCoursePlatform.Models  // ✅ Models olmalı!
{
    public class Yorum
    {
        [Key]
        public int Id { get; set; }

        public string Icerik { get; set; }

        public DateTime OlusturulmaTarihi { get; set; }

        public int KullaniciId { get; set; }

        public int KursId { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual User? Kullanici { get; set; }

        [ForeignKey("KursId")]
        public virtual Course? Kurs { get; set; }
    }
}