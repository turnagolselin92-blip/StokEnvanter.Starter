using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokEnvanter.Starter.Data;

namespace StokEnvanter.Starter.Controllers
{
    public class StokMovementsController : Controller
    {
        private readonly InventoryDbContext _context;

        public StokMovementsController(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var movements = await _context.StockMovements
                .Include(sm => sm.Product)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();

            return View(movements);
        }
    }
}