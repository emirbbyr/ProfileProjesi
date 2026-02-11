using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete.Efcore;
using BlogApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete
{
    public class EfPostRepository : IPostRepository  //➡️ EfPostRepository sınıfı, IPostRepository interface’inin söz verdiği her şeyi GERÇEKLEŞTİRİR.
                                                     //➡️ Post verileriyle gerçek işlemleri yapan sınıf
                                                     //➡️“EF” = Entity Framework kullandığını ima eder
    {
        private BlogContext _context; //Dependency Injection “Ben oluşturmayayım, bana ver” mantığı
        public EfPostRepository(BlogContext context)
        {
            _context = context;
        }

        public IQueryable<Post> Posts => _context.Posts; //Veritabanındaki Post tablosunu dış dünyaya, sorgulanabilir şekilde açıyor / Post verileri üzerinde LINQ sorguları yazabilirsin



        //Create
        public void CreatePost(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
        }

        public void EditPost(Post post)
        {
            var entity = _context.Posts.FirstOrDefault(i => i.PostId == post.PostId);
            if (entity != null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.IsActive = post.IsActive;
                _context.SaveChanges();
            }
        }

        public void EditPost(Post post, int[] tagIds)
        {
            var entity = _context.Posts.Include(i => i.Tags).FirstOrDefault(i => i.PostId == post.PostId);
            if (entity != null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.IsActive = post.IsActive;
                entity.Tags = _context.Tags.Where(tag => tagIds.Contains(tag.TagId)).ToList(); //“Veritabanındaki Tag tablosundan, id’si tagIds dizisinin içinde olanları bul → liste yap → bu postun tag’leri olarak ata”
                _context.SaveChanges();
            }
        }
    }
}