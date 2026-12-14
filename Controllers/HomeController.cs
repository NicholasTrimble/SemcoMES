using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;

namespace SemcoMes.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.PtjQueued = await _db.JobOrders.CountAsync(j => j.PlantCode == "PTJ" && j.AssignedWorkCellId == null && !j.IsCompleted);
            ViewBag.PtjActive = await _db.JobOrders.CountAsync(j => j.PlantCode == "PTJ" && j.AssignedWorkCellId != null && !j.IsCompleted);
            ViewBag.PtjAndons = await _db.AndonAlerts.CountAsync(a => a.PlantCode == "PTJ" && !a.IsResolved);
            ViewBag.PtjCells = await _db.WorkCells.CountAsync(c => c.ProductionLine!.Plant!.Code == "PTJ");

            ViewBag.MorQueued = await _db.JobOrders.CountAsync(j => j.PlantCode == "MOR" && j.AssignedWorkCellId == null && !j.IsCompleted);
            ViewBag.MorActive = await _db.JobOrders.CountAsync(j => j.PlantCode == "MOR" && j.AssignedWorkCellId != null && !j.IsCompleted);
            ViewBag.MorAndons = await _db.AndonAlerts.CountAsync(a => a.PlantCode == "MOR" && !a.IsResolved);
            ViewBag.MorCells = await _db.WorkCells.CountAsync(c => c.ProductionLine!.Plant!.Code == "MOR");

            ViewBag.RecentJobs = await _db.JobOrders
                .Include(j => j.AssignedWorkCell)
                .Include(j => j.CurrentOperation)
                .Where(j => !j.IsCompleted)
                .OrderByDescending(j => j.Id)
                .Take(8)
                .ToListAsync();

            return View();
        }
    }
}