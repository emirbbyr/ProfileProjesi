using System.Security.Claims;
using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete.Efcore;
using BlogApp.Entity;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;



namespace BlogApp.Controllers
{
    public class PostsController : Controller
    {
        private IPostRepository _postRepository;
        private ICommentRepository _commentRepository;
        private ITagRepository _tagRepository;

        public PostsController(IPostRepository postRepository, ICommentRepository commentRepository, ITagRepository tagRepository)
        {
            _postRepository = postRepository;
            _commentRepository = commentRepository;
            _tagRepository = tagRepository;
        }

        public async Task<IActionResult> Index(string tag)
        {
            var claims = User.Claims;
            var posts = _postRepository.Posts.Where(i => i.IsActive);
            if (!string.IsNullOrEmpty(tag))
            {
                posts = posts.Where(x => x.Tags.Any(t => t.Url == tag));
            }

            return View(
                new PostsAndTagsViewModel
                {
                    Posts = await posts.ToListAsync()
                }
            );
        }
        public async Task<IActionResult> Details(string url)
        {
            return View(await _postRepository
            .Posts
            .Include(x => x.User) //posttan gelen user
            .Include(x => x.Tags)
            .Include(c => c.Comments)
            .ThenInclude(u => u.User) //posttan gelen commentten gelen user için thenınclude kullanıyoruz. Bu sayede postu yapan kişinin değil yorumu yapan kişinin bilgilerine ulaşabiliyoruz.
            .FirstOrDefaultAsync(p => p.Url == url));

        }

        [HttpPost]
        [Authorize]  //Sadece giriş yapmış kullanıcılar bu metodu çağırabilir demek
        public IActionResult AddComment(int PostId, string Text, string Url)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);  //giriş yapan kullanıcının idsini alma

            var entity = new Comment //Burada yeni bir Comment entity’si yaratıyorsun.
            {
                PostId = PostId, //Bu yorum hangi post’a ait
                Text = Text, //Kullanıcının yazdığı yorum içeriği
                PublishedOn = DateTime.Now, //Yorumun atıldığı tarih-saat
                UserId = int.Parse(userId!)
            };

            _commentRepository.CreateComment(entity); //Yorumu veritabanına kaydetme

            return RedirectToRoute("post_details", new { url = Url }); //Kayıttan sonra kullanıcıyı tekrar post sayfasına yollar / Kullanıcı yorumu atınca aynı sayfada kalmış gibi olur
        }

        [Authorize] //Sadece giriş yapmış kullanıcılar bu metodu çağırabilir demek
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostCreateViewModel modell)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _postRepository.CreatePost(
                   new Post
                   {
                       Title = modell.Title,
                       Content = modell.Content,
                       Url = modell.Url,
                       UserId = int.Parse(userId ?? ""),
                       PublishedOn = DateTime.Now,
                       Image = "2.jpg",
                       IsActive = false
                   }
               );
                return RedirectToAction("Index");
            }
            return View(modell);
        }

        [Authorize]
        public async Task<IActionResult> List()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");  //
            var role = User.FindFirstValue(ClaimTypes.Role);
            var posts = _postRepository.Posts;
            if (string.IsNullOrEmpty(role)) //herhangi bir role claimi gelmiyorsa normal bir kullanıcıdır / dolayısıyla sadece kendi eklediği postları düzenleyebilir.
            {
                posts = posts.Where(i => i.UserId == userId);  //kendi userId ile eklenmiş kayıtları alıyoruz.
            }
            return View(await posts.ToListAsync()); //role claimi varsa tüm postlar listelenir.
        }

        [Authorize]
        public IActionResult Edit(int? id) //sayfadan gelen id
        {
            if (id == null)
            {
                return NotFound();
            }
            var post = _postRepository.Posts.Include(i => i.Tags).FirstOrDefault(i => i.PostId == id); //her yüklenen postun taglerinide veri tabanından al talimatı Incude ile vedilk.
            if (post == null)
            {
                return NotFound();
            }

            ViewBag.Tags = _tagRepository.Tags.ToList();
            return View(new PostCreateViewModel
            {
                PostId = post.PostId,
                Title = post.Title,
                Description = post.Description,
                Content = post.Content,
                Url = post.Url,
                IsActive = post.IsActive,
                Tags = post.Tags

            });
        }

        [HttpPost]
        [Authorize]
        public IActionResult Edit(PostCreateViewModel modell, int[] tagIds) //int dizisi ile foreachte dönen taglerin idlerini controlleraa çekiyoruz.
        {
            if (ModelState.IsValid)
            {
                var entityToUpdate = new Post
                {
                    PostId = modell.PostId,
                    Title = modell.Title,
                    Description = modell.Description,
                    Content = modell.Content,
                    Url = modell.Url,


                };
                if (User.FindFirstValue(ClaimTypes.Role) == "admin")
                {
                    entityToUpdate.IsActive = modell.IsActive;
                }
                _postRepository.EditPost(entityToUpdate, tagIds);
                return RedirectToAction("List");
            }
            ViewBag.Tags = _tagRepository.Tags.ToList();

            return View(modell);
        }


    }
}