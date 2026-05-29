using Home_Simulation_3.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_3.Controllers
{
   
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(x => x.Position)
                .Where(x => !x.IsDeleted)
                .ToList();

            return View(employees);
        }

        public IActionResult Details(int id)
        {
            var employee = _context.Employees
                .Include(x => x.Position)
                .FirstOrDefault(x => x.Id == id);

            return View(employee);
        }
    }
}