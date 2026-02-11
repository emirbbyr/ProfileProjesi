using BlogApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete.Efcore
{
    public static class SeedData
    {
        public static void TestVerileriniDoldur(IApplicationBuilder app)
        {
            var context = app.ApplicationServices.CreateScope().ServiceProvider.GetService<BlogContext>();
            if (context != null)
            {
                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }

                if (!context.Tags.Any())
                {
                    context.Tags.AddRange(
                        new Entity.Tag { Text = "Web Programlama", Url = "web-programlama", Color = TagColors.warning },
                        new Entity.Tag { Text = "Backend", Url = "Backend-programlama", Color = TagColors.primary },
                        new Entity.Tag { Text = "Frontend", Url = "Frontend-programlama", Color = TagColors.success },
                        new Entity.Tag { Text = "FullStack", Url = "FullStack-programlama", Color = TagColors.secondary },
                        new Entity.Tag { Text = "Php", Url = "Php-programlama", Color = TagColors.primary }
                    );
                    context.SaveChanges();
                }
                if (!context.Users.Any())
                {
                    context.Users.AddRange(
                        new User { UserName = "sadikturan", Name = "Sadık Turan", Email = "info@sadikturan.com", Password = "123456", Image = "p1.jpg" },
                        new User { UserName = "cinarturan", Name = "Çınar Turan", Email = "info@cinarturan.com", Password = "123456", Image = "p2.jpg" }
                    );
                    context.SaveChanges();
                }

                if (!context.Posts.Any())
                {
                    context.Posts.AddRange(
                        new Post
                        {
                            Title = "AspNetCore",
                            Description = "Asp Derslerii",
                            Content = "Asp Dersleri",
                            Url = "aspnet-core",
                            IsActive = true,
                            Image = "1.jpg",
                            PublishedOn = DateTime.Now.AddDays(-10),
                            Tags = context.Tags.Take(1).ToList(),
                            UserId = 1,
                            Comments = new List<Comment>{
                            new Comment {Text="İyi bir kurs", PublishedOn=new DateTime(),UserId=1} ,
                            new Comment {Text="Çok faydalandığım bir kurs", PublishedOn=new DateTime(),UserId=2}
                            }
                        },
                         new Post
                         {
                             Title = "Php",
                             Description = "php Derslerii",
                             Content = "php Dersleri",
                             Url = "php",
                             IsActive = true,
                             Image = "2.jpg",
                             PublishedOn = DateTime.Now.AddDays(-20),
                             Tags = context.Tags.Take(2).ToList(),
                             UserId = 1
                         },
                         new Post
                         {
                             Title = "Django",
                             Description = "Django Derslerii",
                             Content = "Django Dersleri",
                             Url = "django",
                             IsActive = true,
                             Image = "3.jpg",
                             PublishedOn = DateTime.Now.AddDays(-5),
                             Tags = context.Tags.Take(1).ToList(),
                             UserId = 2
                         },
                           new Post
                           {
                               Title = "React",
                               Content = "React Dersleri",
                               Url = "react-dersleri",
                               IsActive = true,
                               Image = "3.jpg",
                               PublishedOn = DateTime.Now.AddDays(-30),
                               Tags = context.Tags.Take(4).ToList(),
                               UserId = 2
                           },
                           new Post
                           {
                               Title = "Angular",
                               Content = "Angular Dersleri",
                               Url = "angular",
                               IsActive = true,
                               Image = "3.jpg",
                               PublishedOn = DateTime.Now.AddDays(-40),
                               Tags = context.Tags.Take(4).ToList(),
                               UserId = 2
                           },
                         new Post
                         {
                             Title = "Web Tasarım",
                             Content = "Web Tasarım Dersleri",
                             Url = "web-tasarım",
                             IsActive = true,
                             Image = "3.jpg",
                             PublishedOn = DateTime.Now.AddDays(-50),
                             Tags = context.Tags.Take(4).ToList(),
                             UserId = 2
                         }

                    );
                    context.SaveChanges();
                }
            }
        }
    }
}
//Bu dosya uygulama ilk kez çalıştığında veritabanını otomatik hazırlamak ve örnek (test) verileri eklemek için kullanılır.
//Kısaca: Seed (tohum) data sınıf
//✅Migration varsa uygular
//✅ Veritabanı boşsa otomatik doldurur
//✅ Test / demo için hazır veri sağlar
//✅ Tekrar çalışsa bile veriyi çoğaltmaz