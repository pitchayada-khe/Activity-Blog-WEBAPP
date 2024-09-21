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
            var activities = _db.Activity
                             .Select(a => new
                             {
                                 a.activity_id,
                                 a.account_id,
                                 a.Title,
                                 a.Detail,
                                 ActivityDate = a.ActivityDate.ToString("yyyy-MM-dd"),
                                 ActivityTime = a.ActivityTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                                 ClosingDate = a.ClosingDate.Value.ToString("yyyy-MM-dd"),
                                 ClosingTime = a.ClosingTime.Value.ToString("hh:mm:ss"),
                                 a.MemberCount,
                                 a.ActivityType,
                                 a.MemberJoinedCount,
                                 a.CreateAt
                             })
                             .ToList();

            return Json(new { activities });
        }

        [HttpPost]
        [Route("Home/Myposts")]
        public async Task<IActionResult> MyPost([FromBody] ActivityModel req)
        {
            _logger.LogInformation("Received data: {@RequestData}", req);

            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(string.Join(", ", errorMessage));
            }

            if (req == null)
            {
                _logger.LogWarning("Received null data");
                return BadRequest("Data is null");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest("!ModelState.IsValid");
            }

            _db.Activity.Add(req);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Data saved successfully");
            return Json(req);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
