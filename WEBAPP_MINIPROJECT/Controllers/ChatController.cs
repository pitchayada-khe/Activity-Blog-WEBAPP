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
            return View();
        }

        //public async Task<IActionResult> Index()
        //{
        //    //var chatGroups = await _db.ChatGroup.ToListAsync();
        //    //return View(chatGroups);
        //}

        //public IActionResult Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(ChatGroupModel chatGroup)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _db.ChatGroup.Add(chatGroup);
        //        await _db.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(chatGroup);
        //}

        //public async Task<IActionResult> Details(int id)
        //{
        //    //var chatGroup = await _db.ChatGroup.FindAsync(id);
        //    //if (chatGroup == null)
        //    //{
        //    //    return NotFound();
        //    //}
        //    //return View(chatGroup);
        //}

    }
}
