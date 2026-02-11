using System.Security.Claims;
using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete.Efcore;
using BlogApp.Entity;
using BlogApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BlogApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserRepository _userRepository;
        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index", "Posts");
            }
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel modell)   //Üye Olma 
        {
            if (ModelState.IsValid)
            {
                var user = await _userRepository.Users.FirstOrDefaultAsync(x => x.UserName == modell.UserName || x.Email == modell.Email);
                if (user == null)
                {
                    _userRepository.CreateUser(new User
                    {
                        UserName = modell.UserName,
                        Name = modell.Name,
                        Email = modell.Email,
                        Password = modell.Password,
                        Image = "p1.jpg"
                    });
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Username ya da Email kullanımda.");
                }
            }
            return View(modell);
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel modell) //LoginViewModel post edildiğinde modell bize bilgileri getirecek.
        {
            if (ModelState.IsValid)
            {
                var UserVarMi = _userRepository.Users.FirstOrDefault(x => x.Email == modell.Email && x.Password == modell.Password);
                if (UserVarMi != null)
                {
                    var userClaims = new List<Claim>(); //Kullanıcı için kimlik bilgileri (Claims) oluşturuluyor
                    userClaims.Add(new Claim(ClaimTypes.NameIdentifier, UserVarMi.UserId.ToString()));  // UserId
                    userClaims.Add(new Claim(ClaimTypes.Name, UserVarMi.UserName ?? "")); //UserName
                    userClaims.Add(new Claim(ClaimTypes.GivenName, UserVarMi.Name ?? ""));//Gerçek isim

                    if (UserVarMi.Email == "info@sadikturan.com")  //Bu kullanıcı admin mi?
                    {
                        userClaims.Add(new Claim(ClaimTypes.Role, "admin"));  //Sonradan: [Authorize(Roles="admin")] demenin altyapısı burası.
                    }

                    var claimsIdendity = new ClaimsIdentity(userClaims, CookieAuthenticationDefaults.AuthenticationScheme); //“Bu bilgiler cookie sistemiyle doğrulanacak”  Yani bu kullanıcı artık cookie ile tanınacak
                    var authProperties = new AuthenticationProperties //Bİr sonraki girişte beni hatırlasın mı? true /Tarayıcı kapansa bile beni hatırla
                    {
                        IsPersistent = true
                    };

                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); //daha önceden oluşturulmuş çerez varsa sil. Önceden oturum varsa temizle
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdendity), authProperties); // Yeni cookie oluşturuluyor (login gerçekleşiyor) -> Claims’i şifreler ->Cookie içine koyar ->Tarayıcıya yazar ->Kullanıcıyı giriş yapmış sayar

                    return RedirectToAction("Index", "Posts");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı Adı Veya Şifre Yanlış.");
                }
                //giriş → kimlik oluşturma → cookie üretme → yetkili kullanıcıya çevirme
            }

            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult Profile(string username) //string username program.csde tanımladımız routea erişebilmek için.
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }
            var user = _userRepository
            .Users
            .Include(x => x.Posts)
            .Include(x => x.Comments)
            .ThenInclude(x => x.Post)//commentin postuna erişmek için theninclude.
            .FirstOrDefault(x => x.UserName == username);

            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

    }
}