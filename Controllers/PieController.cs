using DessertWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DessertWeb.Controllers
{
    public class PieController : Controller
    {
        private readonly AppDbContext _context;

        public PieController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> List()
        {
            var pies = await _context.Pies
                .AsNoTracking()
                .OrderBy(p => p.PieId)
                .ToListAsync();

            return View(pies);
        }

        public async Task<IActionResult> Details(int id)
        {
            var pie = await _context.Pies
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PieId == id);

            if (pie == null)
            {
                return NotFound();
            }

            return View(pie);
        }
    }
}