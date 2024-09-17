using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WEBAPP_MINIPROJECT.Database;
using WEBAPP_MINIPROJECT.Models;
using System.Linq;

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(AccountModel obj, string confirmPassword)
        {
            if (obj.Password != confirmPassword)
            {
                ModelState.AddModelError("PasswordMismatch", "Passwords do not match.");
                return View();
            }

            var existingUsername = _db.Account.FirstOrDefault(a => a.Username == obj.Username);
            if (existingUsername != null)
            {
                ModelState.AddModelError("UsernameExists", "Username already exists!");
                return View();
            }

            var existingEmail = _db.Account.FirstOrDefault(a => a.Email == obj.Email);
            if (existingEmail != null)
            {
                ModelState.AddModelError("EmailExists", "Email already exists!");
                return View();
            }

            _db.Account.Add(obj);
            _db.SaveChanges();

            ViewBag.RegisterSuccess = true;
            return RedirectToAction("Login", "Account");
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

            var account = _db.Account.FirstOrDefault(a => a.Username == Username && a.Password == Password);

            if (account != null)
            {
                HttpContext.Session.SetString("Username", Username);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Invalid username or password !");
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Username");
            return RedirectToAction("Login", "Account");
        }
    }
}
