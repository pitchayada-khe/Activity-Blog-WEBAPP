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
        [Route("Home/Myget")]
        public async Task<IActionResult> MyGetPost()
        {
            var activities = _db.Activities
                             .Select(a => new
                             {
                                 a.ActivityId,
                                 a.account_id,
                                 Username = a.Account.Username, 
                                 a.Title,
                                 a.Detail,
                                 ActivityDate = a.ActivityDate.ToString("yyyy-MM-dd"),
                                 ActivityTime = a.ActivityTime.ToString("HH:mm:ss"),
                                 ClosingDate = a.ClosingDate.HasValue ? a.ClosingDate.Value.ToString("yyyy-MM-dd") : null,
                                 ClosingTime = a.ClosingTime.HasValue ? a.ClosingTime.Value.ToString("HH:mm:ss") : null,
                                 a.MemberCount,
                                 a.ActivityType
                             })
                             .ToList();

            return Json(new { activities });
        }

        [HttpPost]
        [Route("Home/Myposts")]
        public async Task<IActionResult> MyPost([FromBody] ActivityModel req)
        {
            // Get the path to the JSON file
            string filePath = Path.Combine(_env.WebRootPath, "json", "mypost.json");

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            ActivityWrapper activityWrapper;

            // Check if the file exists
            if (System.IO.File.Exists(filePath))
            {
                // Read and deserialize existing JSON file content
                string jsonString = await System.IO.File.ReadAllTextAsync(filePath);
                activityWrapper = JsonSerializer.Deserialize<ActivityWrapper>(jsonString);

                // Initialize Activities list if it is null
                if (activityWrapper?.Activities == null)
                {
                    activityWrapper.Activities = new List<ActivityModel>();
                }
            }
            else
            {
                // Initialize a new ActivityWrapper if the file doesn't exist
                activityWrapper = new ActivityWrapper
                {
                    Activities = new List<ActivityModel>()
                };
            }

            // Add the new event to the list
            activityWrapper.Activities.Add(req);

            // Serialize the updated list back to JSON
            string updatedJsonString = JsonSerializer.Serialize(activityWrapper, new JsonSerializerOptions { WriteIndented = true });

            // Write the updated JSON data to the file asynchronously
            await System.IO.File.WriteAllTextAsync(filePath, updatedJsonString);

            // Return the updated JSON as a response
            return Json(activityWrapper);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
