using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OnlineCoursePlatform.Data;
using System.Linq;
using System;

namespace OnlineCoursePlatform.Controllers
{
    public class YorumController : Controller
    {
        private readonly AppDbContext _context;

        public YorumController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult YorumEkle(global::OnlineCoursePlatform.Models.Yorum yorum)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            yorum.OlusturulmaTarihi = DateTime.Now;
            _context.Yorumlar.Add(yorum);
            _context.SaveChanges();

            return RedirectToAction("Details", "Course", new { id = yorum.KursId });
        }

        public IActionResult Sil(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var yorum = _context.Yorumlar.Find(id);
            if (yorum != null && yorum.KullaniciId == userId)
            {
                var kursId = yorum.KursId;
                _context.Yorumlar.Remove(yorum);
                _context.SaveChanges();
                return RedirectToAction("Details", "Course", new { id = kursId });
            }
            return RedirectToAction("Index", "Home");
        }
    }
}