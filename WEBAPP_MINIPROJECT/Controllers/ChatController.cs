using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEBAPP_MINIPROJECT.Database;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class ChatController : Controller
    {
        private readonly DatabaseContext _db;

        public ChatController(DatabaseContext db)
        {
            _db = db;
        }

        public IActionResult ChatPage()
        {
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                ViewBag.Username = username;
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }

            var img = _db.Account.FirstOrDefault(u => u.Username == username);

            if (img != null)
            {
                ViewBag.ProfileImg = "~/img/" + img.ProfileImg;
            }

            return View();
        }

    }
}
