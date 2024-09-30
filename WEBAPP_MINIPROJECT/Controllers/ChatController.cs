using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using WEBAPP_MINIPROJECT.Database;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Controllers
{
    public class ChatController : Controller
    {
        private readonly DatabaseContext _db;

        public ChatController(DatabaseContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> chatSection()
        {
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> ChatPage()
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

            var img = _db.Account.FirstOrDefault(u => u.Username == currentUsername);

            if (img != null)
            {
                ViewBag.ProfileImg = "~/img/" + img.ProfileImg;
            }

            var currentAccount = await _db.Account
                .FirstOrDefaultAsync(a => a.Username == currentUsername);

            if (currentAccount == null)
            {
                return NotFound();
            }

            var chatGroups = await _db.ChatGroupMember
                .Where(cgm => cgm.account_id == currentAccount.account_id)
                .Select(cgm => new ChatGroupViewModel
                {
                    GroupID = cgm.ChatGroup.chatgroup_id,
                    GroupImg = cgm.ChatGroup.Activity.Account.ProfileImg,
                    GroupName = cgm.ChatGroup.Activity.Title
                })
                .ToListAsync();

            return View(chatGroups);
        }

        [HttpGet]
        [Route("Home/getMessage")]
        public async Task<IActionResult> GetChatMessages(int chatGroupId)
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            var currentAccount = await _db.Account
                .FirstOrDefaultAsync(a => a.Username == currentUsername);

            var chatGroupInfo = await _db.ChatGroup
                .Where(g => g.chatgroup_id == chatGroupId)
                .Select(g => new
                {
                    GroupID = chatGroupId,
                    GroupName = g.Activity.Title,
                    GroupImg = g.Activity.Account.ProfileImg
                })
                .FirstOrDefaultAsync();

            if (chatGroupInfo == null)
            {
                return NotFound();
            }

            var chatMessages = await _db.ChatMessage
                .Where(cm => cm.chatgroup_id == chatGroupId)
                .Include(cm => cm.Account)
                .Select(cm => new ChatMessageViewModel
                {
                    ProfileImg = "/img/" + cm.Account.ProfileImg,
                    Username = cm.Account.Username,
                    Message = cm.message,
                    Timestamp = cm.timestamp,
                    IsCurrentUser = cm.Account.Username == currentUsername
                })
                .ToListAsync();

            return Json(new
            {
                GroupID = chatGroupInfo.GroupID,
                GroupName = chatGroupInfo.GroupName,
                GroupImg = chatGroupInfo.GroupImg,
                Messages = chatMessages
            });
        }

        [HttpGet]
        [Route("Home/getGroupMembers")]
        public IActionResult GetGroupMembers(int groupId)
        {
            var activityId = _db.ChatGroup
                .Where(g => g.chatgroup_id == groupId)
                .Select(g => g.activity_id)
                .FirstOrDefault();

            if (activityId == 0)
            {
                return Json(new { message = "Group not found or no associated activity." });
            }

            var members = _db.JoinActivity
                .Where(ja => ja.activity_id == activityId)
                .Select(ja => new
                {
                    ja.Account.account_id,
                    ja.Account.Username,
                    ja.Account.ProfileImg
                })
                .ToList();

            var postOwner = _db.Activity
                .Where(a => a.activity_id == activityId)
                .Select(a => new
                {
                    a.Account.account_id,
                    a.Account.Username,
                    a.Account.ProfileImg
                })
                .FirstOrDefault();

            if (postOwner != null)
            {
                var ownerExists = members.Any(m => m.account_id == postOwner.account_id);
                if (!ownerExists)
                {
                    members.Insert(0, postOwner);
                }
            }

            return Json(members);
        }

        [HttpGet]
        [Route("Home/GetAvailableMembers")]
        public IActionResult GetAvailableMembers(int groupId)
        {
            var activityId = _db.ChatGroup
                .Where(g => g.chatgroup_id == groupId)
                .Select(g => g.activity_id)
                .FirstOrDefault();

            if (activityId == 0)
            {
                return Json(new { message = "Group not found or no associated activity." });
            }

            var joinedAccounts = _db.JoinActivity
                .Where(ja => ja.activity_id == activityId)
                .Select(ja => ja.account_id)
                .ToList();

            var postOwner = _db.Activity
                .Where(a => a.activity_id == activityId)
                .Select(a => a.account_id)
                .FirstOrDefault();

            if (postOwner != 0)
            {
                joinedAccounts.Add(postOwner);
            }

            var availableMembers = _db.Account
                .Where(a => !joinedAccounts.Contains(a.account_id))
                .Select(a => new
                {
                    a.account_id,
                    a.Username,
                    a.ProfileImg
                })
                .ToList();

            return Json(availableMembers);
        }

        [HttpPost]
        [Route("Home/SendMessage")]
        public JsonResult SendMessage(int groupId, string message)
        {
            try
            {
                var currentUsername = HttpContext.Session.GetString("Username");
                var currentAccount = _db.Account.FirstOrDefault(a => a.Username == currentUsername);
                int accountId = currentAccount?.account_id ?? 0;

                if (accountId == 0)
                {
                    return Json(new { success = false, error = "User not found." });
                }

                var chatMessage = new ChatMessageModel
                {
                    chatgroup_id = groupId, 
                    message = message,
                    timestamp = DateTime.Now,
                    account_id = accountId 
                };

                _db.ChatMessage.Add(chatMessage);
                _db.SaveChanges();

                var chatMessageViewModel = new ChatMessageViewModel
                {
                    ProfileImg = "/img/" + currentAccount.ProfileImg,
                    Username = currentUsername,
                    Message = chatMessage.message,
                    Timestamp = chatMessage.timestamp,
                    IsCurrentUser = true
                };

                return Json(new
                {
                    success = true,
                    Message = chatMessageViewModel.Message,
                    Timestamp = chatMessageViewModel.Timestamp,
                    Username = chatMessageViewModel.Username,
                    ProfileImg = chatMessageViewModel.ProfileImg
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

    }
}