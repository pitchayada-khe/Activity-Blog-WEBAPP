using Microsoft.AspNetCore.Mvc;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class MyPostController : Controller
    {
        public IActionResult MyPostPage()
        {
            return View();
        }
    }
}
