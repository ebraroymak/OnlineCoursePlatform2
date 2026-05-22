using Microsoft.EntityFrameworkCore;
using OnlineCoursePlatform.Models;
using OnlineCoursePlatform.Data;


var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session
builder.Services.AddSession();

var app = builder.Build();

// Middleware
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ROUTING
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Course}/{action=Index}/{id?}");

// Veritabanını başlat
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // 📌 1. KULLANICI EKLE
        if (!context.Users.Any(u => u.Email == "ayse123@gmail.com"))
        {
            context.Users.Add(new User
            {
                Email = "ayse123@gmail.com",
                Sifre = BCrypt.Net.BCrypt.HashPassword("123456"),
                Ad = "Ayse",
                Soyad = "Aslan"
            });
            context.SaveChanges();
            Console.WriteLine("Kullanıcı eklendi.");
        }

        // 📌 2. KATEGORİLERİ EKLE (YENİ EKLENEN KISIM)
        if (!context.Categories.Any())
        {
            var kategoriler = new List<Category>
            {
                new Category { Name = "Web Geliştirme", Description = "HTML, CSS, JavaScript, React, ASP.NET" },
                new Category { Name = "Mobil Uygulama", Description = "Flutter, React Native, iOS, Android" },
                new Category { Name = "Veri Bilimi", Description = "Python, Yapay Zeka, Makine Öğrenmesi" },
                new Category { Name = "Tasarım", Description = "UI/UX, Photoshop, Figma" },
                new Category { Name = "Siber Güvenlik", Description = "Ağ güvenliği, Etik hacking" },
                new Category { Name = "Oyun Geliştirme", Description = "Unity, Unreal Engine" },
                new Category { Name = "İşletme & Yönetim", Description = "Proje yönetimi, Pazarlama" },
                new Category { Name = "Veritabanı", Description = "SQL, MongoDB, Veritabanı yönetimi" }
            };

            context.Categories.AddRange(kategoriler);
            context.SaveChanges();
            Console.WriteLine("8 kategori eklendi.");
        }

        // 📌 3. KURSLARI EKLE
        if (!context.Courses.Any())
        {
            var adminUser = context.Users.FirstOrDefault(u => u.Email == "ayse123@gmail.com");
            if (adminUser != null)
            {
                var kurslar = new List<Course>
                {
                    new Course { Title = "C# Programlama Temelleri", UserId = adminUser.Id },
                    new Course { Title = "ASP.NET Core MVC", UserId = adminUser.Id },
                    new Course { Title = "SQL Server Veritabanı", UserId = adminUser.Id },
                    new Course { Title = "JavaScript Modern Web", UserId = adminUser.Id },
                    new Course { Title = "HTML5 & CSS3", UserId = adminUser.Id },
                    new Course { Title = "React.js Giriş", UserId = adminUser.Id },
                    new Course { Title = "Python Programlama", UserId = adminUser.Id },
                    new Course { Title = "Entity Framework Core", UserId = adminUser.Id },
                    new Course { Title = "Web API Geliştirme", UserId = adminUser.Id },
                    new Course { Title = "Bootstrap 5", UserId = adminUser.Id }
                };

                context.Courses.AddRange(kurslar);
                context.SaveChanges();
                Console.WriteLine("10 kurs eklendi.");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("HATA: " + ex.Message);
        if (ex.InnerException != null)
        {
            Console.WriteLine("İç Hata: " + ex.InnerException.Message);
        }
    }
}

app.Run();