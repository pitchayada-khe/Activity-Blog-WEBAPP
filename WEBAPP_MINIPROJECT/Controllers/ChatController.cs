using Microsoft.AspNetCore.Mvc;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult ChatPage()
        {
            return View();
        }

    }
}
