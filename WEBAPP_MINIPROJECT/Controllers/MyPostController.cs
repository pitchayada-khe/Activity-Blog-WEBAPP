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
                .Select(a => new MyPostActivityViewModel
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
                    MemberJoinedCount = a.MemberJoinedCount,
                    StatusClosing = a.StatusClosing
                })
                .ToListAsync();

            foreach (var post in userPosts)
            {
                if (post.MemberJoinedCount >= post.MemberCount && post.StatusClosing != true)
                {
                    var activityToUpdate = await _db.Activity.FindAsync(post.ActivityId);
                    if (activityToUpdate != null)
                    {
                        activityToUpdate.StatusClosing = true;
                        _db.Update(activityToUpdate);
                    }
                }
            }
            await _db.SaveChangesAsync();

            var sortedUserPosts = userPosts
                .OrderByDescending(a =>
                {
                    if (a.ClosingDate.HasValue && a.ClosingTime.HasValue)
                    {
                        var closingDateTime = a.ClosingDate.Value.Date + a.ClosingTime.Value;
                        return closingDateTime - DateTime.Now; 
                    }
                    return TimeSpan.MaxValue; 
                })
                .ToList();
            
            var joinedActivities = await _db.JoinActivity
                .Include(j => j.Activity)
                .ThenInclude(a => a.Account)
                .Where(j => j.account_id == account.account_id)
                .Select(j => new MyPostActivityViewModel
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
            
            var sortedJoinedActivities = joinedActivities
                .OrderBy(a =>
                {
                    var activityStart = a.ActivityDate.Date + a.ActivityTime; 
                    return activityStart - DateTime.Now;
                })
                .ToList();

            var viewModel = new MyPostViewModel
            {
                CreatedPosts = sortedUserPosts,
                JoinedActivities = sortedJoinedActivities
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
            activity.StatusClosing = true;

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

        [HttpPost]
        public async Task<IActionResult> UnJoin(int activityId)
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            var account = await _db.Account.FirstOrDefaultAsync(a => a.Username == currentUsername);

            // ค้นหา JoinActivity ที่ต้องการลบ
            var joinActivity = await _db.JoinActivity
                .FirstOrDefaultAsync(j => j.activity_id == activityId && j.account_id == account.account_id);

            if (joinActivity != null)
            {
                _db.JoinActivity.Remove(joinActivity);

                var activity = await _db.Activity.FindAsync(activityId);
                if (activity != null)
                {
                    activity.MemberJoinedCount--;
                    _db.Activity.Update(activity);
                }

                await _db.SaveChangesAsync();
            }

            return RedirectToAction("MyPostPage", "MyPost");
        }
    }
}