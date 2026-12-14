using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;
using SemcoMes.Hubs;
using SemcoMes.Models;

namespace SemcoMes.Controllers
{
    public class OperatorController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<ShopFloorHub> _hub;
        private readonly IHttpClientFactory _http;

        public OperatorController(ApplicationDbContext db, IHubContext<ShopFloorHub> hub, IHttpClientFactory http)
        {
            _db = db;
            _hub = hub;
            _http = http;
        }

        // GET: /Operator/Execute?cellId=1&opId=1
        public async Task<IActionResult> Execute(int cellId, int opId)
        {
            var cell = await _db.WorkCells.Include(c => c.ProductionLine).ThenInclude(l => l!.Plant)
                .FirstOrDefaultAsync(c => c.Id == cellId);
            var op = await _db.OperationDefinitions.Include(o => o.Steps.OrderBy(s => s.StepNumber))
                .FirstOrDefaultAsync(o => o.Id == opId);

            if (cell == null || op == null) return NotFound();

            var activeJob = await _db.JobOrders
                .Include(j => j.BomItems)
                .FirstOrDefaultAsync(j => j.AssignedWorkCellId == cellId && j.CurrentOperationId == opId && !j.IsCompleted);

            ViewBag.Cell = cell;
            ViewBag.Operation = op;
            ViewBag.OpBom = activeJob?.BomItems.Where(b => b.TargetOpCode == op.OpCode).ToList() ?? new List<JobBomItem>();

            return View(activeJob);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStep(int jobId, int delta)
        {
            var job = await _db.JobOrders.Include(j => j.CurrentOperation).ThenInclude(o => o!.Steps)
                .FirstOrDefaultAsync(j => j.Id == jobId);
            if (job?.CurrentOperation == null) return NotFound();

            int maxSteps = job.CurrentOperation.Steps.Count;
            job.CurrentStepNumber = Math.Clamp(job.CurrentStepNumber + delta, 1, Math.Max(1, maxSteps));
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Execute), new { cellId = job.AssignedWorkCellId, opId = job.CurrentOperationId });
        }

        // Completes current Operation and passes job to next SequenceOrder in the line
        [HttpPost]
        public async Task<IActionResult> CompleteOperation(int jobId)
        {
            var job = await _db.JobOrders.Include(j => j.CurrentOperation)
                .FirstOrDefaultAsync(j => j.Id == jobId);
            if (job?.CurrentOperation == null) return NotFound();

            int currentCellId = job.AssignedWorkCellId!.Value;
            int currentOpId = job.CurrentOperationId!.Value;

            var nextOp = await _db.OperationDefinitions
                .Where(o => o.ProductionLineId == job.CurrentOperation.ProductionLineId
                         && o.SequenceOrder > job.CurrentOperation.SequenceOrder)
                .OrderBy(o => o.SequenceOrder)
                .FirstOrDefaultAsync();

            if (nextOp != null)
            {
                job.CurrentOperationId = nextOp.Id;
                job.CurrentStepNumber = 1;
                await _hub.Clients.Group(job.PlantCode).SendAsync("BoardUpdated", $"Job {job.JobNum} moved to {nextOp.OpCode}.");
            }
            else
            {
                job.IsCompleted = true;
                await _hub.Clients.Group(job.PlantCode).SendAsync("BoardUpdated", $"Job {job.JobNum} completed final operation!");
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Execute), new { cellId = currentCellId, opId = currentOpId });
        }

        [HttpPost]
        public async Task<IActionResult> TriggerAndon(string plantCode, string cellName, string opCode, string jobNum, string reason)
        {
            var alert = new AndonAlert
            {
                PlantCode = plantCode,
                CellName = cellName,
                OpCode = opCode,
                JobNum = jobNum,
                Reason = string.IsNullOrWhiteSpace(reason) ? "Operator Assistance Requested" : reason
            };

            _db.AndonAlerts.Add(alert);
            await _db.SaveChangesAsync();

            await _hub.Clients.Group(plantCode).SendAsync("AndonTriggered", alert);
            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> PrintLabel(int opId, string jobNum, string partNum)
        {
            var op = await _db.OperationDefinitions.FindAsync(opId);
            if (op == null || string.IsNullOrWhiteSpace(op.BarTenderTemplateUrl))
                return BadRequest("No BarTender URL configured for this operation.");

            // Fires HTTP POST/GET to BarTender Integration Service
            var client = _http.CreateClient();
            var targetUrl = $"{op.BarTenderTemplateUrl}?JobNum={Uri.EscapeDataString(jobNum)}&PartNum={Uri.EscapeDataString(partNum)}";

            // Uncomment when connected to live BarTender server:
            // await client.GetAsync(targetUrl);

            return Ok(new { success = true, url = targetUrl });
        }
    }
}