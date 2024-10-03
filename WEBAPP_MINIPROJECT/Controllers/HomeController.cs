using System.Diagnostics;
using WEBAPP_MINIPROJECT.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Text.Json;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Xml;
using Microsoft.Extensions.Logging;
using WEBAPP_MINIPROJECT.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Forms;
using System;
using WEBAPP_MINIPROJECT.Migrations;
using WEBAPP_MINIPROJECT.Models;
using Microsoft.Identity.Client;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly DatabaseContext _db;

        public HomeController(ILogger<HomeController> logger, IWebHostEnvironment env, DatabaseContext db)
        {
            _logger = logger;
            _env = env;
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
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

        [HttpGet]
        [Route("Home/GetAccountId")]
        public IActionResult GetAccountId()
        {
            var accountId = HttpContext.Session.GetInt32("AccountId");
            if (accountId.HasValue)
            {
                return Json(new { accountId = accountId.Value });
            }

            return NotFound();
        }

        [HttpGet]
        [Route("Home/Myget")]
        public async Task<IActionResult> MyGetPost()
        {
            var activities = await _db.Activity
                .Include(a => a.Account)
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
                    MemberJoinedCount = a.MemberJoinedCount,
                    StatusClosing = a.StatusClosing
                })
                .ToListAsync();
            return Json(new { activities });
        }

        [HttpGet]
        public IActionResult GetComments(int activity_id)
        {
            var comments = _db.Comment
                .Where(c => c.activity_id == activity_id)
                .Select(c => new
                {
                    c.comment_txt,
                    c.create_at,
                    c.Account.Username,
                    c.Account.ProfileImg
                }).ToList();

            return Json(new { comments });
        }

        [HttpPost]
        [Route("Home/CheckOwner")]
        public async Task<IActionResult> CheckPostOwner([FromBody] ActivityModel request)
        {
            var activity = await _db.Activity.FindAsync(request.activity_id);
            if (activity == null)
            {
                return NotFound(new { message = "Activity not found" });
            }
            if (activity.account_id == request.account_id)
            {
                return Ok(new { checkOwner = true });
            }
            return Ok(new { checkOwner = false });
        }

        [HttpPost]
        [Route("Home/JoinedMaximum")]
        public async Task<IActionResult> JoinedMaximumCount([FromBody] ActivityModel request)
        {
            var MaxActivity = await _db.Activity
                .FirstOrDefaultAsync(j => j.activity_id == request.activity_id && j.MemberCount == j.MemberJoinedCount);


            if (MaxActivity != null)
            {
                return Ok(new { JoinedMax = true });
            }

            return Ok(new { JoinedMax = false });
        }

        [HttpPost]
        [Route("Home/CheckStatusClosed")]
        public async Task<IActionResult> CheckStatusClosedPost([FromBody] ActivityModel request)
        {
            var StatusClosing = await _db.Activity
                .FirstOrDefaultAsync(j => j.activity_id == request.activity_id && j.StatusClosing == true);

            if (StatusClosing != null)
            {
                return Ok(new { StatusClosed = true });
            }

            return Ok(new { StatusClosed = false });
        }

        [HttpPost]
        [Route("Home/Joined/Check")]
        public async Task<IActionResult> CheckJoinedActivity([FromBody] JoinActivityRequest request)
        {
            var joinActivity = await _db.JoinActivity
                .FirstOrDefaultAsync(j => j.activity_id == request.activity_id && j.account_id == request.account_id);


            if (joinActivity != null)
            {
                return Ok(new { hasJoined = true });
            }

            return Ok(new { hasJoined = false });
        }

        [HttpPost]
        [Route("Home/Joined")]
        public async Task<IActionResult> JoinedActivity([FromBody] JoinActivityRequest request)
        {
            Console.WriteLine("Joined action called");

            try
            {
                var activityId = request.activity_id;
                var accountId = request.account_id;

                var joinActivity = await _db.JoinActivity
                    .FirstOrDefaultAsync(j => j.activity_id == activityId && j.account_id == accountId);

                if (joinActivity != null)
                {
                    return BadRequest("You have already joined this activity.");
                }

                var Joined = new JoinActivityModel
                {
                    activity_id = activityId,
                    account_id = accountId,
                };

                _db.JoinActivity.Add(Joined);
                await _db.SaveChangesAsync();

                var activity = await _db.Activity
                    .Include(a => a.Account)
                    .FirstOrDefaultAsync(a => a.activity_id == activityId);

                if (activity != null)
                {
                    activity.MemberJoinedCount++;
                    _db.Activity.Update(activity);
                    await _db.SaveChangesAsync();

                    if (activity.MemberJoinedCount >= activity.MemberCount)
                    {
                        activity.StatusClosing = true;
                        _db.Activity.Update(activity);
                        await _db.SaveChangesAsync();
                    }

                    var joiningAccount = await _db.Account.FindAsync(accountId);
                    var joiningUsername = joiningAccount?.Username;

                    var notification = new NotificationModel
                    {
                        NotiType = "JoinedActivity",
                        Message = $"{joiningUsername} has joined the {activity.Title} post.",
                        CreateAt = DateTime.Now,
                        ActivityId = activity.activity_id
                    };

                    _db.Notification.Add(notification);
                    await _db.SaveChangesAsync();

                    var notiId = notification.NotiId;

                    var participantIds = await _db.JoinActivity
                        .Where(j => j.activity_id == activityId)
                        .Select(j => j.account_id)
                        .ToListAsync();

                    var chatGroup = await _db.ChatGroup.FirstOrDefaultAsync(cg => cg.activity_id == activityId);

                    // if activity have chat group
                    if (activity.ChatGroup != null)
                    {
                        var chatGroupMember = new ChatGroupMemberModel
                        {
                            chatgroup_id = chatGroup.chatgroup_id,
                            account_id = accountId
                        };

                        _db.ChatGroupMember.Add(chatGroupMember);
                        await _db.SaveChangesAsync();

                        var chatGroupNotification = new NotificationModel
                        {
                            NotiType = "GroupJoined",
                            Message = $"{joiningUsername} has joined the {activity.Title} chat group.",
                            CreateAt = DateTime.Now,
                            ActivityId = activity.activity_id
                        };

                        _db.Notification.Add(chatGroupNotification);
                        await _db.SaveChangesAsync();

                        var groupParticipantIds = await _db.ChatGroupMember
                            .Where(c => c.chatgroup_id == chatGroup.chatgroup_id)
                            .Select(c => c.account_id)
                            .ToListAsync();

                        foreach (var participantId in groupParticipantIds.Distinct().Where(id => id != accountId))
                        {
                            var notiRecipient = new NotiRecipientModel
                            {
                                NotiId = chatGroupNotification.NotiId,
                                AccountId = participantId
                            };

                            _db.NotiRecipient.Add(notiRecipient);
                        }
                        await _db.SaveChangesAsync();
                    }

                    // if memberJoinedMax -> create chat group                   
                    if (chatGroup == null && activity.MemberJoinedCount == activity.MemberCount)
                    {
                        chatGroup = new ChatGroupModel
                        {
                            activity_id = activity.activity_id
                        };

                        _db.ChatGroup.Add(chatGroup);
                        await _db.SaveChangesAsync();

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

                        var notificationCreateGroup = new NotificationModel
                        {
                            NotiType = "CreateGroup",
                            Message = $"The {activity.Title} post is now full with members and a chat group has been created!",
                            CreateAt = DateTime.Now,
                            ActivityId = activity.activity_id
                        };

                        _db.Notification.Add(notificationCreateGroup);
                        await _db.SaveChangesAsync();

                        var groupParticipantIds = await _db.ChatGroupMember
                            .Where(c => c.chatgroup_id == chatGroup.chatgroup_id)
                            .Select(c => c.account_id)
                            .ToListAsync();

                        foreach (var participantId in groupParticipantIds.Distinct())
                        {
                            var notiRecipient = new NotiRecipientModel
                            {
                                NotiId = notificationCreateGroup.NotiId,
                                AccountId = participantId
                            };

                            _db.NotiRecipient.Add(notiRecipient);
                        }
                        await _db.SaveChangesAsync();
                    }

                    participantIds.Add(activity.Account.account_id);

                    foreach (var participantId in participantIds.Distinct().Where(id => id != accountId))
                    {
                        var notiRecipient = new NotiRecipientModel
                        {
                            NotiId = notiId,
                            AccountId = participantId
                        };

                        _db.NotiRecipient.Add(notiRecipient);
                    }
                    await _db.SaveChangesAsync();
                }

                return Ok(joinActivity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        [Route("Home/Selected")]
        public IActionResult SelectedBar([FromBody] string activityType)
        {
            var activities = _db.Activity.Where(a => a.ActivityType == activityType).ToList();
            return Json(activities);
        }

        [HttpPost]
        public IActionResult AddComment([FromBody] CommentRequest request)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(request.commentText))
                {
                    var comment = new CommentModel
                    {
                        activity_id = request.activityId,
                        comment_txt = request.commentText,
                        create_at = DateTime.Now,
                        commenter_id = request.commenterId,
                    };

                    _db.Comment.Add(comment);
                    _db.SaveChanges();

                    var activityData = _db.Activity
                       .Where(a => a.activity_id == request.activityId)
                       .Select(a => new
                       {
                           a.account_id,
                           a.Title
                       })
                       .FirstOrDefault();

                    var commenterUsername = _db.Account
                        .Where(a => a.account_id == request.commenterId)
                        .Select(a => a.Username)
                        .FirstOrDefault();

                    if (activityData != null && commenterUsername != null && activityData.account_id != request.commenterId)
                    {
                        var notification = new NotificationModel
                        {
                            NotiType = "Comment",
                            Message = $"{commenterUsername} commented on your {activityData.Title} post.",
                            CreateAt = DateTime.Now,
                            ActivityId = request.activityId
                        };

                        _db.Notification.Add(notification);
                        _db.SaveChanges();

                        var notiRecipient = new NotiRecipientModel
                        {
                            NotiId = notification.NotiId,
                            AccountId = activityData.account_id
                        };

                        _db.NotiRecipient.Add(notiRecipient);
                        _db.SaveChanges();
                    }

                    return Ok(comment);
                }

                var errorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(string.Join(", ", errorMessage));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("Home/Myposts")]
        public async Task<IActionResult> MyPost([FromBody] ActivityRequest request)
        {
            if (request == null || !ModelState.IsValid)
            {
                var errorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(string.Join(", ", errorMessage));
            }

            var activity = new ActivityModel
            {
                Title = request.Title,
                Detail = request.Detail,
                ActivityDate = request.ActivityDate,
                ActivityTime = request.ActivityTime,
                ClosingDate = request.ClosingDate,
                ClosingTime = request.ClosingTime,
                MemberCount = request.MemberCount,
                MemberJoinedCount = request.MemberJoinedCount,
                ActivityType = request.ActivityType,
                StatusClosing = request.StatusClosing,
                account_id = request.account_id
            };

            _db.Activity.Add(activity);
            await _db.SaveChangesAsync();

            return Ok(activity);
        }

        [HttpGet]
        public async Task<IActionResult> GetActivityIdByGroupId(int groupId)
        {
            var activity = await _db.ChatGroup
                .Where(cg => cg.chatgroup_id == groupId)
                .Select(cg => new { activity_id = cg.activity_id })
                .FirstOrDefaultAsync();

            if (activity == null)
            {
                return NotFound("Group not found.");
            }

            return Ok(new { activity_id = activity.activity_id });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}