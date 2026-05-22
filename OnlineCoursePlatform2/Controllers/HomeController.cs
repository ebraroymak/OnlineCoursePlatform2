using Microsoft.AspNetCore.Mvc;
using OnlineCoursePlatform.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OnlineCoursePlatform.Data;

namespace OnlineCoursePlatform.Controllers
{
    public class HomeController : Controller
    {

        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            return View();
        }

       
        public IActionResult Kurslarim()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var kurslar = _context.Courses.Where(c => c.UserId == userId).ToList();
            return View(kurslar);
        }

        public IActionResult KursEkle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KursEkle(string title)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index");

            var course = new Course
            {
                Title = title,
                UserId = userId.Value
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction("Kurslarim");
        }

        [HttpPost]
        public IActionResult KursSil(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index");

            var course = _context.Courses
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }

            return RedirectToAction("Kurslarim");
        }
        
        public IActionResult DersEkle(int id)
        {
           
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index");

           
            var kurs = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (kurs == null)
                return NotFound(); 

           
            ViewBag.KursAdi = kurs.Title;
            ViewBag.KursId = id;

            
            return View();
        }
      
        [HttpPost]
        public IActionResult DersEkle(int kursId, string title, string content, string videoUrl, int order)
        {
            
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index");

           
            var ders = new Lesson
            {
                Title = title,
                Content = content,
                VideoUrl = videoUrl,
                Order = order,
                CourseId = kursId
            };

            
            _context.Lessons.Add(ders);
            _context.SaveChanges();

            
            return RedirectToAction("Details", new { id = kursId });
        }
        public IActionResult Sertifikalarim()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            
            var tamamlananDersler = _context.UserProgresses
                .Where(up => up.UserId == userId && up.IsCompleted)
                .Select(up => up.LessonId)
                .ToList();

            
            var tamamlananKurslar = _context.Courses
                .Include(c => c.Lessons)
                .Where(c => c.UserId == userId) 
                .ToList();

           
            var sonuc = new List<Course>();

            foreach (var course in _context.Courses.Include(c => c.Lessons).ToList())
            {
                var kursDersIds = course.Lessons.Select(l => l.Id).ToList();
                if (kursDersIds.All(d => tamamlananDersler.Contains(d)))
                {
                    sonuc.Add(course);
                }
            }

            return View(sonuc);
        }
        public IActionResult EsnekOgrenme()
        {
            return View();
        }
        public IActionResult OnerilenKurslar()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var tamamlananDersler = _context.UserProgresses
                .Where(up => up.UserId == userId && up.IsCompleted)
                .Select(up => up.LessonId)
                .ToList();

            var tamamlananKategoriler = _context.Lessons
                .Where(l => tamamlananDersler.Contains(l.Id))
                .Select(l => l.Course.CategoryId)
                .Distinct()
                .ToList();

            var onerilenKurslar = _context.Courses
                .Include(c => c.Category)
                .Where(c => tamamlananKategoriler.Contains(c.CategoryId) && c.UserId != userId)
                .Take(4)
                .ToList();

            // Artýk direkt partial view'a veriyoruz
            return PartialView("_OnerilenKurslarPartial", onerilenKurslar);
        }
    }
}