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
                .Select(c => new {
                    c.comment_txt,
                    c.create_at,
                    c.Account.Username,
                    c.Account.ProfileImg
                }).ToList();

            return Json(new { comments });
        }

        [HttpPost]
        public IActionResult AddComment([FromBody] CommentRequest request)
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

                return Ok(comment); 
            }

            var errorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return BadRequest(string.Join(", ", errorMessage));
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


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}