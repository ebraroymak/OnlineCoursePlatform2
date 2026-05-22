using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OnlineCoursePlatform.Models;
using OnlineCoursePlatform.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;  
using System.Collections.Generic;  

namespace OnlineCoursePlatform.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index(string searchTerm)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var query = _context.Courses
                .Include(c => c.Category)
                .Where(c => c.UserId == userId);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c => c.Title.Contains(searchTerm));
            }

            var courses = query.ToList();

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SearchTerm = searchTerm;

            return View(courses);
        }

       
        public IActionResult Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            var ilgiliKurslar = new List<Course>();
            if (course.CategoryId != null)
            {
                ilgiliKurslar = _context.Courses
                    .Include(c => c.Category)
                    .Where(c => c.CategoryId == course.CategoryId && c.Id != course.Id)
                    .Take(4)
                    .ToList();
            }

            var yorumlar = _context.Yorumlar
                .Where(y => y.KursId == id)
                .OrderByDescending(y => y.OlusturulmaTarihi)
                .ToList();

            ViewBag.Yorumlar = yorumlar;
            ViewBag.KullaniciId = userId;
            ViewBag.IlgiliKurslar = ilgiliKurslar;

            return View(course);
        }

    
        public IActionResult Ekle()
        {
            ViewBag.Kategoriler = _context.Categories.ToList();
            return View();
        }

       
        [HttpPost]
        public IActionResult Ekle(Course course)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(course.Title))
            {
                ViewBag.Kategoriler = _context.Categories.ToList();
                return View(course);
            }

            course.UserId = userId.Value;
            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

      
        public IActionResult Sil(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                                 .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

     
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                                 .Include(c => c.Category)
                                 .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (course == null)
                return NotFound();

            ViewBag.Kategoriler = _context.Categories.ToList();

            return View(course);
        }

        
        [HttpPost]
        public IActionResult Edit(Course course)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var existingCourse = _context.Courses
                                         .FirstOrDefault(c => c.Id == course.Id && c.UserId == userId);

            if (existingCourse == null)
                return NotFound();

            existingCourse.Title = course.Title;
            existingCourse.CategoryId = course.CategoryId;
            existingCourse.CoverImageUrl = course.CoverImageUrl;  

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        
        public IActionResult Sertifika(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            
            var tamamlananDersler = _context.UserProgresses
                .Where(up => up.UserId == userId && up.IsCompleted)
                .Select(up => up.LessonId)
                .ToList();

            var kursDersIds = _context.Lessons
                .Where(l => l.CourseId == id)
                .Select(l => l.Id)
                .ToList();

            bool tamamlandi = kursDersIds.All(d => tamamlananDersler.Contains(d));

            if (!tamamlandi)
            {
                TempData["Hata"] = "Sertifika alabilmek için önce tüm dersleri tamamlamalısın.";
                return RedirectToAction("Details", new { id });
            }

            var user = _context.Users.Find(userId);
            ViewBag.KullaniciAdi = user?.Ad + " " + user?.Soyad;
            ViewBag.KursAdi = course.Title;
            ViewBag.Tarih = DateTime.Now.ToString("dd MMMM yyyy");
            ViewBag.KursId = course.Id;

            return View();
        }
    }
}