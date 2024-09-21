using Microsoft.AspNetCore.Mvc;
using WEBAPP_MINIPROJECT.Database;
using WEBAPP_MINIPROJECT.Models;
using System.IO;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class AccountController : Controller
    {
        private readonly DatabaseContext _db;

        public AccountController(DatabaseContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        private string GetRandomProfileImage()
        {
            var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");
            var images = Directory.GetFiles(imgPath, "*.png").ToList();

            if (images.Count == 0)
                return null;

            var random = new Random();
            var randomImage = images[random.Next(images.Count)];

            return Path.GetFileName(randomImage);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string Email, string Username, string Password, string confirmPassword)
        {
            if (Password != confirmPassword)
            {
                ModelState.AddModelError("PasswordMismatch", "Passwords do not match.");
                return View();
            }
            
            var existingUsername = _db.Account.FirstOrDefault(a => a.Username == Username);
            if (existingUsername != null)
            {
                ModelState.AddModelError("UsernameExists", "Username already exists!");
                return View();
            }


            var existingEmail = _db.Account.FirstOrDefault(a => a.Email == Email);
            if (existingEmail != null)
            {
                ModelState.AddModelError("EmailExists", "Email already exists!");
                return View();
            }

            if (ModelState.IsValid)
            {
                var profileImg = GetRandomProfileImage();

                var newAccount = new AccountModel(Email, Username, Password, profileImg);

                _db.Account.Add(newAccount);
                _db.SaveChanges();
                ViewBag.RegisterSuccess = true;
            }
            else
            {
                ViewBag.Email = Email;
                ViewBag.Username = Username;
                ViewBag.Password = Password;
                ViewBag.ConfirmPassword = confirmPassword;
                ViewBag.RegisterSuccess = false;
            }

            return View();

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Username, string Password)
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(currentUsername))
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                var account = _db.Account.FirstOrDefault(a => a.Username == Username && a.Password == Password);

                if (account != null)
                {
                    HttpContext.Session.SetString("Username", Username);
                    HttpContext.Session.SetInt32("AccountId",account.account_id);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password !");
                }
            }
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Username");
            return RedirectToAction("Login", "Account");
        }
    }
}
