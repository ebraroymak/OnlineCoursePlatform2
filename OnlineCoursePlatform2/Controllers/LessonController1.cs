using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCoursePlatform.Models;
using OnlineCoursePlatform.Data;
using System;
using System.Linq;

namespace OnlineCoursePlatform.Controllers
{
    public class LessonController : Controller
    {
        private readonly AppDbContext _context;

        public LessonController(AppDbContext context)
        {
            _context = context;
        }

        // 📌 Belirli bir kursa ait dersleri listele
        public IActionResult Index(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                .FirstOrDefault(c => c.Id == courseId && c.UserId == userId);

            if (course == null)
                return NotFound();

            var lessons = _context.Lessons
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.Order)
                .ToList();

            ViewBag.CourseId = courseId;
            ViewBag.CourseTitle = course.Title;

            return View(lessons);
        }

        // 🆕 DERS DETAY SAYFASI (YENİ EKLENDİ)
        public IActionResult Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var lesson = _context.Lessons.Find(id);
            if (lesson == null) return NotFound();

            // Tamamlanma durumunu kontrol et
            var isCompleted = false;
            if (userId != null)
            {
                isCompleted = _context.UserProgresses
                    .Any(up => up.UserId == userId && up.LessonId == id && up.IsCompleted);
            }
            ViewBag.IsCompleted = isCompleted;

            return View(lesson);
        }

        // ➕ Ders ekleme sayfası (GET)
        public IActionResult Create(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                .FirstOrDefault(c => c.Id == courseId && c.UserId == userId);

            if (course == null)
                return NotFound();

            ViewBag.CourseId = courseId;
            ViewBag.CourseTitle = course.Title;

            return View();
        }

        // ➕ Ders ekleme işlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Lesson lesson)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                .FirstOrDefault(c => c.Id == lesson.CourseId && c.UserId == userId);

            if (course == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                if (lesson.Order == 0)
                {
                    var maxOrder = _context.Lessons
                        .Where(l => l.CourseId == lesson.CourseId)
                        .Max(l => (int?)l.Order) ?? 0;
                    lesson.Order = maxOrder + 1;
                }

                _context.Lessons.Add(lesson);
                _context.SaveChanges();

                TempData["Success"] = "Ders başarıyla eklendi!";
                return RedirectToAction("Index", new { courseId = lesson.CourseId });
            }

            ViewBag.CourseId = lesson.CourseId;
            return View(lesson);
        }

        // ✏️ Ders düzenleme (GET)
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var lesson = _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefault(l => l.Id == id);

            if (lesson == null)
                return NotFound();

            if (lesson.Course.UserId != userId)
                return NotFound();

            return View(lesson);
        }

        // ✏️ Ders düzenleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Lesson lesson)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var course = _context.Courses
                .FirstOrDefault(c => c.Id == lesson.CourseId && c.UserId == userId);

            if (course == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Lessons.Update(lesson);
                _context.SaveChanges();

                TempData["Success"] = "Ders başarıyla güncellendi!";
                return RedirectToAction("Index", new { courseId = lesson.CourseId });
            }

            return View(lesson);
        }

        // 🗑️ Ders silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var lesson = _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefault(l => l.Id == id);

            if (lesson == null)
                return NotFound();

            if (lesson.Course.UserId != userId)
                return NotFound();

            int courseId = lesson.CourseId;
            _context.Lessons.Remove(lesson);
            _context.SaveChanges();

            TempData["Success"] = "Ders başarıyla silindi!";
            return RedirectToAction("Index", new { courseId = courseId });
        }

        // 🆕 DERSİ TAMAMLA (YENİ EKLENDİ)
        [HttpPost]
        public IActionResult CompleteLesson(int lessonId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var progress = _context.UserProgresses
                .FirstOrDefault(up => up.UserId == userId && up.LessonId == lessonId);

            if (progress == null)
            {
                progress = new UserProgress
                {
                    UserId = userId.Value,
                    LessonId = lessonId,
                    IsCompleted = true,
                    CompletedDate = DateTime.Now
                };
                _context.UserProgresses.Add(progress);
            }
            else if (!progress.IsCompleted)
            {
                progress.IsCompleted = true;
                progress.CompletedDate = DateTime.Now;
            }

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = lessonId });
        }
    }
}