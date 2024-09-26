using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WEBAPP_MINIPROJECT.Database;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class NotificationController : Controller
    {
        private readonly DatabaseContext _db;

        public NotificationController(DatabaseContext db)
        {
            _db = db;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NotificationModel notification)
        {
            if (ModelState.IsValid)
            {
                notification.CreateAt = DateTime.Now; 
                _db.Notification.Add(notification);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(notification);
        }

        [HttpGet]
        public async Task<IActionResult> UserNotifications()
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            var account = await _db.Account.FirstOrDefaultAsync(a => a.Username == currentUsername);

            if (account == null)
            {
                return NotFound();
            }

            var notifications = await _db.NotiRecipient
                .Where(nr => nr.AccountId == account.account_id)
                .Include(nr => nr.Notification)
                .Select(nr => new
                {
                    NotiId = nr.Notification.NotiId,
                    ReImg = account.ProfileImg,
                    OwnImg = nr.Notification.Activity.Account.ProfileImg,
                    ReUsername = account.Username,
                    OwnUsername = nr.Notification.Activity.Account.Username,
                    NotiType = nr.Notification.NotiType,
                    Message = nr.Notification.Message,
                    TimeAgo = nr.Notification.TimeAgo
                })
                .ToListAsync();

            return Json(notifications);
        }

    }
}
