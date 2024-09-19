using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WEBAPP_MINIPROJECT.Database;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class MyPostController : Controller
    {
        private readonly DatabaseContext _db;

        public MyPostController(DatabaseContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> MyPostPage()
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            var account = await _db.Account.FirstOrDefaultAsync(a => a.Username == currentUsername);

            if (account == null)
            {
                return NotFound();
            }

            var userPosts = await _db.Activity
                .Include(a => a.Account)
                .Where(a => a.account_id == account.account_id)
                .ToListAsync();

            var joinedActivities = await _db.JoinActivity
                .Include(j => j.Activity)
                .Where(j => j.account_id == account.account_id)
                .Select(j => j.Activity)
                .ToListAsync();

            var viewModel = new MyPostViewModel
            {
                CreatedPosts = userPosts,
                JoinedActivities = joinedActivities
            };

            return View(viewModel);
        }
    }
}
