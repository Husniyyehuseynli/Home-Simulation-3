
using Microsoft.EntityFrameworkCore;
using Home_Simulation_3.DAL;
using Home_Simulation_3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_Simulation_3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _context;

        public PositionController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var positions = _context.Positions
                .Where(x => !x.IsDeleted)
                .ToList();

            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Position position)
        {
            if (!ModelState.IsValid)
                return View();

            _context.Positions.Add(position);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var position = _context.Positions
                .FirstOrDefault(x => x.Id == id);

            position.IsDeleted = true;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}