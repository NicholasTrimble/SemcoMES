using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache _cache;
        private readonly SafetySyncService _safety;
        private readonly SafetyEmailBackgroundService _safetyEmail;

        public PlantController(
            ApplicationDbContext db,
            IHubContext<ShopFloorHub> hub,
            EpicorSyncService epicor,
            IMemoryCache cache,
            SafetySyncService safety,
            SafetyEmailBackgroundService safetyEmail)
        {
            _db = db;
            _hub = hub;
            _epicor = epicor;
            _cache = cache;
            _safety = safety;
            _safetyEmail = safetyEmail;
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

        // GET: /Plant/Andons?plantCode=PTJ
        public async Task<IActionResult> Andons(string plantCode = "PTJ")
        {
            plantCode = plantCode.ToUpper();
            var plant = await _db.Plants
                .Include(p => p.Lines)
                    .ThenInclude(l => l.Cells)
                .Include(p => p.Lines)
                    .ThenInclude(l => l.Operations)
                .FirstOrDefaultAsync(p => p.Code == plantCode);

            if (plant == null) return NotFound();

            ViewBag.ActiveAndons = await _db.AndonAlerts
                .Where(a => a.PlantCode == plantCode && !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            ViewBag.AndonLogs = await _db.AndonAlerts
                .Where(a => a.PlantCode == plantCode && a.IsResolved)
                .OrderByDescending(a => a.ResolvedAt ?? a.CreatedAt)
                .Take(100)
                .ToListAsync();

            return View(plant);
        }

        // POST: Supervisor logs root-cause reason and shuts off an active Andon
        [HttpPost]
        public async Task<IActionResult> ResolveAndon(int alertId, string? resolutionReason, string? returnTo = null)
        {
            var alert = await _db.AndonAlerts.FindAsync(alertId);
            if (alert != null)
            {
                alert.IsResolved = true;
                alert.ResolutionReason = string.IsNullOrWhiteSpace(resolutionReason)
                    ? alert.Reason
                    : resolutionReason.Trim();
                alert.ResolvedAt = DateTime.UtcNow;
                alert.ResolvedBy = User.Identity?.Name ?? "Supervisor";

                await _db.SaveChangesAsync();
                await _hub.Clients.Group(alert.PlantCode).SendAsync("AndonResolved", alert.Id);
                TempData["Message"] = $"Andon shut off for {alert.CellName} ({alert.OpCode}) — Logged: {alert.ResolutionReason}";

                if (returnTo == "Andons")
                    return RedirectToAction(nameof(Andons), new { plantCode = alert.PlantCode });

                return RedirectToAction(nameof(Dashboard), new { plantCode = alert.PlantCode });
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // POST: Delete a single Andon log entry (e.g., test alerts)
        [HttpPost]
        public async Task<IActionResult> DeleteAndon(int alertId)
        {
            var alert = await _db.AndonAlerts.FindAsync(alertId);
            if (alert == null) return NotFound();

            string plantCode = alert.PlantCode;
            _db.AndonAlerts.Remove(alert);
            await _db.SaveChangesAsync();

            await _hub.Clients.Group(plantCode).SendAsync("AndonResolved", alertId);
            TempData["Message"] = $"Deleted Andon record for {alert.CellName} ({alert.OpCode}).";
            return RedirectToAction(nameof(Andons), new { plantCode });
        }

        // POST: Clear all resolved Andon logs for a plant
        [HttpPost]
        public async Task<IActionResult> ClearResolvedAndonLogs(string plantCode)
        {
            plantCode = plantCode.ToUpper();
            var resolved = await _db.AndonAlerts
                .Where(a => a.PlantCode == plantCode && a.IsResolved)
                .ToListAsync();

            if (resolved.Any())
            {
                _db.AndonAlerts.RemoveRange(resolved);
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Cleared {resolved.Count} resolved Andon log(s) for {plantCode}.";
            }

            return RedirectToAction(nameof(Andons), new { plantCode });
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

        // GET: /Plant/ActiveCycles?plantCode=PTJ
        public async Task<IActionResult> ActiveCycles(string plantCode = "PTJ")
        {
            plantCode = plantCode.ToUpper();
            if (plantCode != "PTJ")
            {
                TempData["Message"] = "Live Active Cycle tracking is currently configured for PTJ only.";
                return RedirectToAction(nameof(Dashboard), new { plantCode });
            }

            if (!_cache.TryGetValue(ActiveCycleBackgroundService.PtjCacheKey, out List<ActiveCycleSlotViewModel>? slots) || slots == null)
            {
                slots = await _epicor.FetchPtjActiveCyclesAsync();
                _cache.Set(ActiveCycleBackgroundService.PtjCacheKey, slots, TimeSpan.FromMinutes(10));
                _cache.Set(ActiveCycleBackgroundService.PtjCacheKey + "_UPDATED", DateTime.Now);
            }

            ViewBag.LastUpdated = _cache.Get<DateTime?>(ActiveCycleBackgroundService.PtjCacheKey + "_UPDATED") ?? DateTime.Now;
            return View(slots);
        }

        // GET: /Plant/GetActiveCyclesJson (used by live 2-min poll)
        [HttpGet]
        public async Task<IActionResult> GetActiveCyclesJson()
        {
            if (!_cache.TryGetValue(ActiveCycleBackgroundService.PtjCacheKey, out List<ActiveCycleSlotViewModel>? slots) || slots == null)
            {
                slots = await _epicor.FetchPtjActiveCyclesAsync();
                _cache.Set(ActiveCycleBackgroundService.PtjCacheKey, slots, TimeSpan.FromMinutes(10));
                _cache.Set(ActiveCycleBackgroundService.PtjCacheKey + "_UPDATED", DateTime.Now);
            }

            var updated = _cache.Get<DateTime?>(ActiveCycleBackgroundService.PtjCacheKey + "_UPDATED") ?? DateTime.Now;
            return Json(new { updated = updated.ToString("hh:mm:ss tt"), slots });
        }

        // GET: /Plant/Safety?plantCode=PTJ
        public async Task<IActionResult> Safety(string plantCode = "PTJ")
        {
            plantCode = plantCode.ToUpper();
            ViewBag.PlantCode = plantCode;

            var query = _db.SafetyIncidents.AsQueryable();
            if (plantCode != "ALL")
                query = query.Where(s => s.PlantCode == plantCode);

            var incidents = await query
                .OrderByDescending(s => s.DateOccurred)
                .ThenByDescending(s => s.IncidentNumber)
                .ToListAsync();

            return View(incidents);
        }

        // POST: /Plant/UploadSafetyCsv
        [HttpPost]
        public async Task<IActionResult> UploadSafetyCsv(IFormFile csvFile, string plantCode = "PTJ")
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["Error"] = "Please select a valid Safety_Incidents.csv file.";
                return RedirectToAction(nameof(Safety), new { plantCode });
            }

            try
            {
                using var stream = csvFile.OpenReadStream();
                var (inserted, updated) = await _safety.ImportCsvStreamAsync(stream);
                TempData["Message"] = $"Safety CSV synced: {inserted} new incident(s) added, {updated} existing record(s) updated.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"CSV import failed: {ex.Message}";
            }

            return RedirectToAction(nameof(Safety), new { plantCode });
        }

        // POST: /Plant/SyncSafetyEmail
        [HttpPost]
        public async Task<IActionResult> SyncSafetyEmail(string plantCode = "PTJ")
        {
            try
            {
                var (emails, inserted, updated, seenFiles) = await _safetyEmail.CheckInboxAsync();
                if (emails == 0)
                {
                    string foundInfo = seenFiles.Any()
                        ? $"Found unread attachments named: {string.Join(", ", seenFiles)} (expected a .csv containing 'safety')."
                        : "Found 0 unread attachments in Inbox.";
                    TempData["Error"] = $"Connected to inbox, but imported 0 files. {foundInfo}";
                }
                else
                {
                    TempData["Message"] = $"Email sync complete ({emails} email): {inserted} inserted, {updated} updated.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"IMAP Email Sync Failed: {ex.Message}";
            }

            return RedirectToAction(nameof(Safety), new { plantCode });
        }



    }
}