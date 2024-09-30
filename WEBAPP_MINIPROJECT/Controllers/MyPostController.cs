 using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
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
            if (!string.IsNullOrEmpty(currentUsername))
            {
                ViewBag.Username = currentUsername;
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }

            var account = await _db.Account.FirstOrDefaultAsync(a => a.Username == currentUsername);

            if (account == null)
            {
                return NotFound();
            }
            else
            {
                ViewBag.ProfileImg = "~/img/" + account.ProfileImg;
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
            var activity = await _db.Activity
                            .Include(a => a.Account)
                            .FirstOrDefaultAsync(a => a.activity_id == id);

            if (activity == null)
            {
                return NotFound();
            }

            activity.ClosingDate = DateTime.Now;
            activity.ClosingTime = TimeSpan.FromTicks(DateTime.Now.TimeOfDay.Ticks);
            activity.StatusClosing = true;

            var notification = new NotificationModel
            {
                NotiType = "PostClosed",
                Message = $"{activity.Account.Username} has closed and created chat group the {activity.Title} post.",
                CreateAt = DateTime.Now,
                ActivityId = activity.activity_id
            };

            _db.Notification.Add(notification);
            await _db.SaveChangesAsync();

            var participantIds = await _db.JoinActivity
                .Where(ja => ja.activity_id == id)
                .Select(ja => ja.account_id)
                .ToListAsync();

            // create group chat
            var chatGroup = new ChatGroupModel
            {
                activity_id = activity.activity_id
            };

            _db.ChatGroup.Add(chatGroup);
            await _db.SaveChangesAsync();

            // add members to ChatGroupMember

            var ownerChatGroupMember = new ChatGroupMemberModel
            {
                chatgroup_id = chatGroup.chatgroup_id,
                account_id = activity.Account.account_id
            };
            _db.ChatGroupMember.Add(ownerChatGroupMember);

            foreach (var participantId in participantIds.Distinct())
            {
                var chatGroupMember = new ChatGroupMemberModel
                {
                    chatgroup_id = chatGroup.chatgroup_id,
                    account_id = participantId
                };

                _db.ChatGroupMember.Add(chatGroupMember);
            }

            await _db.SaveChangesAsync();

            // send noti to all member
            foreach (var participantId in participantIds.Distinct())
            {
                var notiRecipient = new NotiRecipientModel
                {
                    NotiId = notification.NotiId,
                    AccountId = participantId
                };

                _db.NotiRecipient.Add(notiRecipient);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("MyPostPage", "MyPost");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            var activity = await _db.Activity
                            .Include(a => a.Account)
                            .FirstOrDefaultAsync(a => a.activity_id == id);

            if (activity == null)
            {
                return NotFound();
            }

            string activityTitle = activity.Title;
            string ownerUsername = activity.Account.Username;

            var notification = new NotificationModel
            {
                NotiType = "PostDeleted",
                Message = $"{ownerUsername} has deleted the {activity.Title} post.",
                CreateAt = DateTime.Now,
                ActivityId = activity.activity_id
            };

            _db.Notification.Add(notification);
            await _db.SaveChangesAsync();

            // check if a chat group exsits
            var chatGroup = await _db.ChatGroup
                .FirstOrDefaultAsync(cg => cg.activity_id == activity.activity_id);

            NotificationModel groupNotification = null;

            if (chatGroup != null)
            {
                groupNotification = new NotificationModel
                {
                    NotiType = "GroupChatDeleted",
                    Message = $"{ownerUsername} has deleted the group chat {activity.Title}.",
                    CreateAt = DateTime.Now,
                    ActivityId = activity.activity_id
                };

                _db.Notification.Add(groupNotification);
                await _db.SaveChangesAsync();

                _db.ChatGroup.Remove(chatGroup);
            }

            var participantIds = await _db.JoinActivity
                .Where(ja => ja.activity_id == id)
                .Select(ja => ja.account_id)
                .ToListAsync();

            foreach (var participantId in participantIds.Distinct())
            {
                var notiRecipient = new NotiRecipientModel
                {
                    NotiId = notification.NotiId,
                    AccountId = participantId
                };

                _db.NotiRecipient.Add(notiRecipient);

                if (groupNotification != null)
                {
                    var groupNotiRecipient = new NotiRecipientModel
                    {
                        NotiId = groupNotification.NotiId,
                        AccountId = participantId
                    };
                    _db.NotiRecipient.Add(groupNotiRecipient);
                }
            }

            var notifications = await _db.Notification
                .Where(n => n.ActivityId == activity.activity_id)
                .ToListAsync();

            if (notifications.Any())
            {
                foreach (var noti in notifications)
                {
                    noti.ActivityId = null;
                }
            }

            var comments = await _db.Comment
                .Where(c => c.activity_id == id)
                .ToListAsync();

            if (comments.Any())
            {
                _db.Comment.RemoveRange(comments);
            }

            var joinActivities = await _db.JoinActivity
                .Where(j => j.activity_id == id)
                .ToListAsync();

            if (joinActivities.Any())
            {
                _db.JoinActivity.RemoveRange(joinActivities);
            }

            _db.Activity.Remove(activity);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Error deleting: {ex.InnerException?.Message ?? ex.Message}");
                return StatusCode(500, "Internal server error");
            }

            return RedirectToAction("MyPostPage", "MyPost");
        }

        [HttpPost]
        public async Task<IActionResult> UnJoin(int activityId)
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            var account = await _db.Account.FirstOrDefaultAsync(a => a.Username == currentUsername);

            var activity = await _db.Activity.FindAsync(activityId);
            if (activity != null)
            {
                activity.MemberJoinedCount--;
                _db.Activity.Update(activity);
            }

            if (activity.MemberJoinedCount < activity.MemberCount && activity.StatusClosing)
            {
                activity.StatusClosing = false;
                _db.Activity.Update(activity);
            }

            var unjoinAccountId = account.account_id;
            var ownerAccountId = activity.account_id;

            var participantIds = await _db.JoinActivity
                        .Where(ja => ja.activity_id == activityId)
                        .Select(ja => ja.account_id)
                        .ToListAsync();

            var recipients = participantIds
                        .Where(id => id != unjoinAccountId)
                        .Concat(new[] { ownerAccountId })
                        .Distinct();

            var notification = new NotificationModel
            {
                NotiType = "UserUnjoined",
                Message = $"{currentUsername} has unjoined the {activity.Title} activity.",
                CreateAt = DateTime.Now,
                ActivityId = activity.activity_id
            };
            _db.Notification.Add(notification);
            await _db.SaveChangesAsync();

            foreach (var recipientId in recipients)
            {
                var notiRecipient = new NotiRecipientModel
                {
                    NotiId = notification.NotiId,
                    AccountId = recipientId
                };

                _db.NotiRecipient.Add(notiRecipient);
            }
            await _db.SaveChangesAsync();

            // remove joinActivity
            var joinActivity = await _db.JoinActivity
                        .FirstOrDefaultAsync(j => j.activity_id == activityId && j.account_id == account.account_id);

            if (joinActivity != null)
            {
                _db.JoinActivity.Remove(joinActivity);
                await _db.SaveChangesAsync();
            }

            // check chat group before unjoin
            var chatGroup = await _db.ChatGroup
                        .FirstOrDefaultAsync(cg => cg.activity_id == activity.activity_id);

            if (chatGroup != null)
            {
                var chatGroupMember = await _db.ChatGroupMember
                    .FirstOrDefaultAsync(cgm => cgm.chatgroup_id == chatGroup.chatgroup_id && cgm.account_id == account.account_id);

                if (chatGroupMember != null)
                {
                    _db.ChatGroupMember.Remove(chatGroupMember);

                    var groupNotification = new NotificationModel
                    {
                        NotiType = "GroupLeft",
                        Message = $"{currentUsername} has left the {activity.Title} group.",
                        CreateAt = DateTime.Now,
                        ActivityId = activity.activity_id
                    };

                    _db.Notification.Add(groupNotification);
                    await _db.SaveChangesAsync();

                    foreach (var recipientId in recipients)
                    {
                        var groupNotiRecipient = new NotiRecipientModel
                        {
                            NotiId = groupNotification.NotiId,
                            AccountId = recipientId
                        };
                        _db.NotiRecipient.Add(groupNotiRecipient);
                    }
                    await _db.SaveChangesAsync();
                }
            }

            return RedirectToAction("MyPostPage", "MyPost");
        }
    }
}