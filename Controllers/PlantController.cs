using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Hubs;
using SemcoMes.Models;

namespace SemcoMes.Controllers
{
    public class PlantController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<ShopFloorHub> _hub;

        public PlantController(ApplicationDbContext db, IHubContext<ShopFloorHub> hub)
        {
            _db = db;
            _hub = hub;
        }

        // GET: /Plant/Dashboard?plantCode=PTJ
        public async Task<IActionResult> Dashboard(string plantCode = "PTJ")
        {
            var plant = await _db.Plants
                .Include(p => p.Lines).ThenInclude(l => l.Cells)
                .Include(p => p.Lines).ThenInclude(l => l.Operations)
                .FirstOrDefaultAsync(p => p.Code == plantCode.ToUpper());

            if (plant == null) return NotFound();

            ViewBag.UnassignedJobs = await _db.JobOrders
                .Where(j => j.PlantCode == plant.Code && j.AssignedWorkCellId == null && !j.IsCompleted)
                .ToListAsync();

            ViewBag.ActiveJobs = await _db.JobOrders
                .Include(j => j.AssignedWorkCell)
                .Include(j => j.CurrentOperation)
                .Where(j => j.PlantCode == plant.Code && j.AssignedWorkCellId != null && !j.IsCompleted)
                .ToListAsync();

            ViewBag.ActiveAndons = await _db.AndonAlerts
                .Where(a => a.PlantCode == plant.Code && !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(plant);
        }

        // POST: Supervisor dispatches an Epicor job to a Cell/Stall & Operation
        [HttpPost]
        public async Task<IActionResult> DispatchJob(int jobId, int cellId, int operationId)
        {
            var job = await _db.JobOrders.FindAsync(jobId);
            if (job == null) return NotFound();

            job.AssignedWorkCellId = cellId;
            job.CurrentOperationId = operationId;
            job.CurrentStepNumber = 1;
            await _db.SaveChangesAsync();

            await _hub.Clients.Group(job.PlantCode).SendAsync("BoardUpdated", $"Job {job.JobNum} dispatched to floor.");
            return RedirectToAction(nameof(Dashboard), new { plantCode = job.PlantCode });
        }

        // POST: Supervisor resolves an Andon Alert
        [HttpPost]
        public async Task<IActionResult> ResolveAndon(int alertId)
        {
            var alert = await _db.AndonAlerts.FindAsync(alertId);
            if (alert != null)
            {
                alert.IsResolved = true;
                await _db.SaveChangesAsync();
                await _hub.Clients.Group(alert.PlantCode).SendAsync("AndonResolved", alert.Id);
            }
            return Ok();
        }

        // GET: /Plant/Operations?plantCode=PTJ (Drill-down: Line -> Stall -> Op)
        public async Task<IActionResult> Operations(string plantCode = "PTJ")
        {
            var plant = await _db.Plants
                .Include(p => p.Lines).ThenInclude(l => l.Cells)
                .Include(p => p.Lines).ThenInclude(l => l.Operations.OrderBy(o => o.SequenceOrder))
                .FirstOrDefaultAsync(p => p.Code == plantCode.ToUpper());

            if (plant == null) return NotFound();
            return View(plant);
        }
    }
}