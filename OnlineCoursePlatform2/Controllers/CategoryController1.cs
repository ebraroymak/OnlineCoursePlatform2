using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OnlineCoursePlatform.Models;
using OnlineCoursePlatform.Data;  
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace OnlineCoursePlatform.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            var kategoriler = _context.Categories.ToList();
            return View(kategoriler);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Category category)
        {
            
            if (string.IsNullOrEmpty(category.Name))
            {
                
                ModelState.AddModelError("Name", "Kategori adı boş olamaz!");
                return View(category);
            }

            
            _context.Categories.Add(category);
            _context.SaveChanges();

            
            return RedirectToAction("Index");
        }

        
        public IActionResult Edit(int id)
        {
            var kategori = _context.Categories.Find(id);
            if (kategori == null)
                return NotFound();

            return View(kategori);
        }

       
        [HttpPost]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var kategori = _context.Categories.Find(id);
            if (kategori != null)
            {
                _context.Categories.Remove(kategori);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}