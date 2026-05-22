using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using OnlineCoursePlatform.Models; 
using OnlineCoursePlatform.Data;
using System.Linq;
using System;
using System.Collections.Generic;

namespace OnlineCoursePlatform.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            try
            {
                
                var user = _context.Users.FirstOrDefault(u => u.Email == email);

                if (user != null && BCrypt.Net.BCrypt.Verify(sifre, user.Sifre))
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);

                    var kurslar = _context.Courses.Where(c => c.UserId == user.Id).ToList();

                    if (!kurslar.Any())
                    {
                        var yeniKurslar = new List<OnlineCoursePlatform.Models.Course>
                        {
                            new OnlineCoursePlatform.Models.Course { Title = "C# Programlama Temelleri", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "ASP.NET Core MVC", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "SQL Server Veritabanı", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "JavaScript Modern Web", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "HTML5 & CSS3", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "React.js Giriş", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "Python Programlama", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "Entity Framework Core", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "Web API Geliştirme", UserId = user.Id },
                            new OnlineCoursePlatform.Models.Course { Title = "Bootstrap 5", UserId = user.Id }
                        };

                        _context.Courses.AddRange(yeniKurslar);
                        _context.SaveChanges();
                    }

                    return RedirectToAction("Kurslarim", "Home");
                }

                ViewBag.Hata = "Email veya şifre hatalı!";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Giriş hatası: " + ex.Message;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string email, string sifre, string ad, string soyad)
        {
            try
            {
                var mevcutKullanici = _context.Users.FirstOrDefault(u => u.Email == email);
                if (mevcutKullanici != null)
                {
                    ViewBag.Hata = "Bu email adresi zaten kayıtlı!";
                    return View();
                }

                string sifreHash = BCrypt.Net.BCrypt.HashPassword(sifre);

                var user = new OnlineCoursePlatform.Models.User
                {
                    Email = email,
                    Sifre = sifreHash,
                    Ad = ad,
                    Soyad = soyad
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Kurslarim", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Kayıt hatası: " + ex.Message;
                return View();
            }
        }

        public IActionResult Profil()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var kullanici = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (kullanici == null) return NotFound();

            return View(kullanici);
        }

        [HttpPost]
        public IActionResult ProfilGuncelle(OnlineCoursePlatform.Models.User model, string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId == null) return RedirectToAction("Login", "Account");

                var kullanici = _context.Users.FirstOrDefault(u => u.Id == userId);
                if (kullanici == null) return NotFound();

                kullanici.Ad = model.Ad;
                kullanici.Soyad = model.Soyad;

                if (!string.IsNullOrEmpty(mevcutSifre))
                {
                    if (!BCrypt.Net.BCrypt.Verify(mevcutSifre, kullanici.Sifre))
                    {
                        ViewBag.Hata = "Mevcut şifre yanlış!";
                        return View("Profil", kullanici);
                    }
                    if (yeniSifre != yeniSifreTekrar)
                    {
                        ViewBag.Hata = "Yeni şifreler eşleşmiyor!";
                        return View("Profil", kullanici);
                    }
                    kullanici.Sifre = BCrypt.Net.BCrypt.HashPassword(yeniSifre);
                }

                _context.SaveChanges();
                ViewBag.Mesaj = "Profil güncellendi!";
                return View("Profil", kullanici);
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Hata: " + ex.Message;
                return View("Profil", model);
            }
        }
            public IActionResult OtomatikKullaniciOlustur()
        {
            var email = "ebrar@test.com";
            var sifre = "123456";

            var mevcut = _context.Users.FirstOrDefault(u => u.Email == email);
            if (mevcut == null)
            {
                var user = new User
                {
                    Email = email,
                    Sifre = BCrypt.Net.BCrypt.HashPassword(sifre),
                    Ad = "Ebrar",
                    Soyad = "Oymak"
                };
                _context.Users.Add(user);
                _context.SaveChanges();
                return Content("✅ Kullanıcı oluşturuldu!<br>Email: ebrar@test.com<br>Şifre: 123456", "text/html");
            }
            return Content("❌ Kullanıcı zaten var! Email: " + email, "text/html");
        }
    }
    }
