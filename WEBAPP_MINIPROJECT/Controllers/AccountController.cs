using Microsoft.AspNetCore.Mvc;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class AccountController : Controller
    {
        public static List<AccountModel> accounts = new List<AccountModel>
        {
            new AccountModel("LEVYWANG","levywangx","851997")
        };

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string DisplayName, string Username, string Password, string confirmPassword)
        {
            if (Password != confirmPassword)
            {
                ModelState.AddModelError("PasswordMismatch", "Passwords do not match.");
            }

            var existingAccount = accounts.FirstOrDefault(a => a.Username == Username);
            if (existingAccount != null)
            {
                ModelState.AddModelError("UsernameExists", "Username already exists!");
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            var newAccount = new AccountModel(DisplayName, Username, Password);
            accounts.Add(newAccount);
            ViewBag.RegisterSuccess = true;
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

            var account = accounts.FirstOrDefault(a => a.Username == Username && a.Password == Password);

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
