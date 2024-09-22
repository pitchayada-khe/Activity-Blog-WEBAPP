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

        private string GetProfileImgByUsername(string username)
        {
            var account = _db.Account.FirstOrDefault(u => u.Username == username);
            return "~/img/" + account.ProfileImg;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var accountId = HttpContext.Session.GetInt32("AccountId");
            if (accountId.HasValue)
            {
                return Json(new { accountId = accountId.Value });
            }

            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                ViewBag.Username = username;
                ViewBag.ProfileImg = GetProfileImgByUsername(username);
            }
            else
            {
                return RedirectToAction("Login", "Account");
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
            try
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
                        MemberJoinedCount = a.MemberJoinedCount
                    })
                    .ToListAsync();

                Console.WriteLine(activities);
                return Json(new { activities });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching activities.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Route("Home/Myposts")]
        public async Task<IActionResult> MyPost([FromBody] ActivityModel req)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(string.Join(", ", errorMessage));
            }

            _db.Activity.Add(req);
            await _db.SaveChangesAsync();
            return Json(req);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}