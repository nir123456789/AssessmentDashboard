using AssessmentDashboard.Data;
using AssessmentDashboard.Models;
using AssessmentDashboard.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace AssessmentDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;
        private readonly ICsvImporter _importer;
        public HomeController(ILogger<HomeController> logger, AppDbContext db, ICsvImporter importer)
        {
            _logger = logger;
            _db = db;
            _importer = importer;
        }
        [HttpGet]
        public IActionResult UploadCSV()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            //ViewBag.UserName = TempData["AccessToken"];
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            //var latest = await _db.AssessmentRecords
            //.OrderByDescending(r => r.Date)
            //.Take(100)
            //.ToListAsync();
            return View(/*latest*/);
        }
        [HttpPost]
        public async Task<IActionResult> UploadCSV(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["Error"] = "CSV file select karo.";
                return RedirectToAction("Index");
            }


            using var stream = csvFile.OpenReadStream();
            var count = await _importer.ImportAsync(stream);
            TempData["Message"] = $"{count} records imported.";
            return RedirectToAction("Index");
        }
        //[HttpGet]
        //public async Task<IActionResult> DashboardData()
        //{
        //    var avgByAssessment = await _db.AssessmentRecords
        //    .GroupBy(r => r.AssessmentName)
        //    .Select(g => new { Assessment = g.Key, Average = g.Average(x => x.Percentage) })
        //    .ToListAsync();


        //    var topStudents = await _db.AssessmentRecords
        //    .GroupBy(r => new { r.StudentId, r.StudentName })
        //    .Select(g => new { StudentId = g.Key.StudentId, StudentName = g.Key.StudentName, Avg = g.Average(x => x.Percentage) })
        //    .OrderByDescending(x => x.Avg)
        //    .Take(10)
        //    .ToListAsync();


        //    return Json(new { avgByAssessment, topStudents });
        //}
        [HttpGet]
        public async Task<IActionResult> DashboardData()
        {
            // Fetch all records first (only needed columns)
            var records = await _db.AssessmentRecords
                .Select(r => new
                {
                    r.AssessmentName,
                    r.StudentName,
                    r.Score,
                    r.MaxScore,
                    Percentage = r.MaxScore > 0 ? (r.Score * 100.0 / r.MaxScore) : 0
                })
                .ToListAsync();

            // Now perform GroupBy and Average in memory
            var avgByAssessment = records
                .GroupBy(r => r.AssessmentName)
                .Select(g => new
                {
                    Assessment = g.Key,
                    Average = g.Average(x => x.Percentage)
                })
                .ToList();

            var topStudents = records
                .GroupBy(r => r.StudentName)
                .Select(g => new
                {
                    Name = g.Key,
                    Avg = g.Average(x => x.Percentage)
                })
                .OrderByDescending(x => x.Avg)
                .Take(5)
                .ToList();

            return Json(new { avgByAssessment, topStudents });
        }


        public IActionResult DownloadSampleCSV()
        {
            var csv = "StudentName,StudentId,Class,AssessmentName,Score,MaxScore,Date";
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", "Sample.csv");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
