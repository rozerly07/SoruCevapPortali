using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SoruCevapPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var tarih = new DateTime(2026, 12, 1);
            modelBuilder.Entity<Category>().HasData(
                new Category() { Id = 1, Name = "Programlama", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 2, Name = "Veritabanı", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 3, Name = "Web Tasarım", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 4, Name = "Genel", IsActive = true, Created = tarih, Updated = tarih }
            );
        }

        public static async Task SeedIdentityAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
            var context = services.GetRequiredService<AppDbContext>();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Admin" });
            }
            if (!await roleManager.RoleExistsAsync("Uye"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Uye" });
            }

            if (await userManager.FindByNameAsync("admin") == null)
            {
                var admin = new AppUser { UserName = "admin", Email = "admin@sorucevap.com", FullName = "Site Yöneticisi", PhotoUrl = "no-img.png" };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (await userManager.FindByNameAsync("rozerly") == null)
            {
                var rozerly = new AppUser { UserName = "rozerly", Email = "rozerly@sorucevap.com", FullName = "Rozerly", PhotoUrl = "no-img.png" };
                await userManager.CreateAsync(rozerly, "Rozerly123!");
                await userManager.AddToRoleAsync(rozerly, "Uye");

                var soru1 = new Question
                {
                    Title = "ASP.NET Core MVC'de Controller ne işe yarar?",
                    Content = "MVC yapısını yeni öğreniyorum. Controller'ın görevi tam olarak nedir?",
                    CategoryId = 1,
                    UserId = rozerly.Id,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };
                var soru2 = new Question
                {
                    Title = "INNER JOIN ile LEFT JOIN farkı nedir?",
                    Content = "İki tabloyu birleştirirken hangisini ne zaman kullanmalıyım?",
                    CategoryId = 2,
                    UserId = rozerly.Id,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };
                context.Questions.AddRange(soru1, soru2);
                await context.SaveChangesAsync();
            }
        }
    }
}
