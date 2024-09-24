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
                .Select(a => new ActivityViewModel
                {
                    ActivityId = a.activity_id,
                    Title = a.Title,
                    Detail = a.Detail,
                    Username = a.Account.Username, 
                    ProfileImg = a.Account.ProfileImg, 
                    ActivityDate = a.ActivityDate, 
                    ActivityTime = a.ActivityTime, 
                    ClosingDate = a.ClosingDate, 
                    ClosingTime = a.ClosingTime, 
                    MemberCount = a.MemberCount, 
                    ActivityType = a.ActivityType, 
                    MemberJoinedCount = a.MemberJoinedCount
                })
                .ToListAsync();

            var joinedActivities = await _db.JoinActivity
                .Include(j => j.Activity)
                .ThenInclude(a => a.Account) 
                .Where(j => j.account_id == account.account_id)
                .Select(j => new ActivityViewModel
                {
                    ActivityId = j.Activity.activity_id,
                    Title = j.Activity.Title,
                    Detail = j.Activity.Detail,
                    Username = j.Activity.Account.Username,
                    ProfileImg = j.Activity.Account.ProfileImg,
                    ActivityDate = j.Activity.ActivityDate,
                    ActivityTime = j.Activity.ActivityTime,
                    ClosingDate = j.Activity.ClosingDate,
                    ClosingTime = j.Activity.ClosingTime,
                    MemberCount = j.Activity.MemberCount,
                    ActivityType = j.Activity.ActivityType,
                    MemberJoinedCount = j.Activity.MemberJoinedCount
                })
                .ToListAsync();

            var viewModel = new MyPostViewModel
            {
                CreatedPosts = userPosts,
                JoinedActivities = joinedActivities
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ClosePost(int id)
        {
            var activity = await _db.Activity.FindAsync(id);
            if (activity == null)
            {
                return NotFound();
            }

            activity.ClosingDate = DateTime.Now;
            activity.ClosingTime = TimeSpan.FromTicks(DateTime.Now.TimeOfDay.Ticks);

            await _db.SaveChangesAsync();

           
            return RedirectToAction("MyPostPage", "MyPost");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _db.Activity.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            var joinActivities = await _db.JoinActivity
                .Where(j => j.activity_id == id)
                .ToListAsync();

            _db.JoinActivity.RemoveRange(joinActivities);
            _db.Activity.Remove(post);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal server error");
            }

            return RedirectToAction("MyPostPage", "MyPost");
        }
    }
}