using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Hubs;
using SemcoMes.Models;
using SemcoMes.Services;

namespace SemcoMes.Controllers
{
    public class PlantController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<ShopFloorHub> _hub;
        private readonly EpicorSyncService _epicor;

        public PlantController(ApplicationDbContext db, IHubContext<ShopFloorHub> hub, EpicorSyncService epicor)
        {
            _db = db;
            _hub = hub;
            _epicor = epicor;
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
            var job = await _db.JobOrders.Include(j => j.BomItems).FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null) return NotFound();

            // Pull fresh Epicor Operations & BOMs if none are attached yet
            if (!job.BomItems.Any())
            {
                try
                {
                    await _epicor.HydrateJobOperationsAndBomAsync(job.Id);
                }
                catch
                {
                    // Allow dispatch to proceed if testing offline or with local dummy jobs
                }
            }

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

        // GET: /Plant/EpicorJobs?plantCode=PTJ
        public async Task<IActionResult> EpicorJobs(string plantCode = "PTJ")
        {
            plantCode = plantCode.ToUpper();
            ViewBag.PlantCode = plantCode;

            try
            {
                var availableJobs = await _epicor.FetchAvailableEpicorJobsAsync(plantCode);
                return View(availableJobs);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Could not reach Epicor BAQ service: {ex.Message}";
                return View(new List<EpicorJobDto>());
            }
        }

        // POST: /Plant/ImportEpicorJob
        [HttpPost]
        public async Task<IActionResult> ImportEpicorJob(string plantCode, SemcoMes.Services.EpicorJobDto job)
        {
            try
            {
                bool added = await _epicor.ImportJobFromDtoAsync(plantCode, job);
                if (added)
                    TempData["Message"] = $"Pulled Job {job.JobHead_JobNum} into {plantCode} Supervisor Dispatch Queue.";
                else
                    TempData["Error"] = $"Job {job.JobHead_JobNum} is already in the queue or invalid.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to pull Job {job.JobHead_JobNum}: {ex.Message}";
            }

            return RedirectToAction(nameof(Dashboard), new { plantCode });
        }

        // POST: Supervisor removes a job from the local MES queue/floor
        [HttpPost]
        public async Task<IActionResult> DeleteJob(int jobId)
        {
            var job = await _db.JobOrders
                .Include(j => j.BomItems)
                .FirstOrDefaultAsync(j => j.Id == jobId);

            if (job == null) return NotFound();

            string plantCode = job.PlantCode;
            string jobNum = job.JobNum;

            _db.JobBomItems.RemoveRange(job.BomItems);
            _db.JobOrders.Remove(job);
            await _db.SaveChangesAsync();

            await _hub.Clients.Group(plantCode).SendAsync("BoardUpdated", $"Job {jobNum} removed.");
            TempData["Message"] = $"Removed Job {jobNum} from {plantCode}.";
            return RedirectToAction(nameof(Dashboard), new { plantCode });
        }


    }
}