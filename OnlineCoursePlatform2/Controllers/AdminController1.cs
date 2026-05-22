using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCoursePlatform.Data;
using OnlineCoursePlatform.Models;
using System.Linq;

namespace OnlineCoursePlatform.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsUserAdmin()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return false;
            var user = _context.Users.Find(userId);
            return user != null && user.IsAdmin;
        }

        public IActionResult Index()
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");

           
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalCourses = _context.Courses.Count();
            ViewBag.TotalLessons = _context.Lessons.Count();
            ViewBag.TotalCompletedLessons = _context.UserProgresses.Count(up => up.IsCompleted);

            
            var totalLessons = _context.Lessons.Count();
            var completedLessons = _context.UserProgresses.Count(up => up.IsCompleted);
            ViewBag.CompletionRate = totalLessons == 0 ? 0 : (completedLessons * 100 / totalLessons);

            
            var son6Ay = Enumerable.Range(0, 6).Select(i => DateTime.Now.AddMonths(-i).ToString("MMM yyyy")).Reverse().ToList();
            var aylikKullaniciSayilari = new List<int>();

            foreach (var ay in son6Ay)
            {
                var ayBaslangic = DateTime.Parse(ay);
                var sayi = _context.Users.Count(u => u.OlusturulmaTarihi.HasValue && u.OlusturulmaTarihi.Value.Month == ayBaslangic.Month && u.OlusturulmaTarihi.Value.Year == ayBaslangic.Year);
                aylikKullaniciSayilari.Add(sayi);
            }

            ViewBag.Aylar = son6Ay;
            ViewBag.AylikKullanicilar = aylikKullaniciSayilari;

            return View();
        }

        public IActionResult Kullanicilar()
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult Kurslar()
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var courses = _context.Courses.Include(c => c.Category).Include(c => c.User).ToList();
            return View(courses);
        }

        public IActionResult Yorumlar()
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var yorumlar = _context.Yorumlar.Include(y => y.Kullanici).Include(y => y.Kurs).ToList();
            return View(yorumlar);
        }

        [HttpPost]
        public IActionResult KullaniciSil(int id)
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public IActionResult KullaniciAdminYap(int id)
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.IsAdmin = !user.IsAdmin;
                _context.SaveChanges();
            }
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public IActionResult YorumSil(int id)
        {
            if (!IsUserAdmin()) return RedirectToAction("Login", "Account");
            var yorum = _context.Yorumlar.Find(id);
            if (yorum != null)
            {
                _context.Yorumlar.Remove(yorum);
                _context.SaveChanges();
            }
            return RedirectToAction("Yorumlar");
        }
    }
}