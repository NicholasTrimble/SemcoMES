using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemcoMes.Data;

namespace SemcoMes.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Routing()
        {
            var ops = await _db.OperationDefinitions
                .Include(o => o.ProductionLine).ThenInclude(l => l!.Plant)
                .OrderBy(o => o.ProductionLine!.Plant!.Code)
                .ThenBy(o => o.ProductionLineId)
                .ThenBy(o => o.SequenceOrder)
                .ToListAsync();
            return View(ops);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSequence(int opId, int newSequenceOrder)
        {
            var op = await _db.OperationDefinitions.FindAsync(opId);
            if (op != null)
            {
                op.SequenceOrder = newSequenceOrder;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Routing));
        }
    }
}