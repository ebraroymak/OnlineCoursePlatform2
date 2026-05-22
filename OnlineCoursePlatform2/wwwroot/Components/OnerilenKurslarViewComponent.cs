using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCoursePlatform.Data;
using OnlineCoursePlatform.Models;

namespace OnlineCoursePlatform2.Views.Account.Shared.Components
{
    public class OnerilenKurslarViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public OnerilenKurslarViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var onerilen = new List<Course>();

            if (userId.HasValue)
            {
                var tamamlananDersler = await _context.UserProgresses
                    .Where(up => up.UserId == userId && up.IsCompleted)
                    .Select(up => up.LessonId)
                    .ToListAsync();

                var tamamlananKategoriler = await _context.Lessons
                    .Where(l => tamamlananDersler.Contains(l.Id))
                    .Select(l => l.Course.CategoryId)
                    .Distinct()
                    .ToListAsync();

                onerilen = await _context.Courses
                    .Include(c => c.Category)
                    .Where(c => tamamlananKategoriler.Contains(c.CategoryId) && c.UserId != userId)
                    .Take(4)
                    .ToListAsync();
            }

            return View(onerilen);
        }
    }
}