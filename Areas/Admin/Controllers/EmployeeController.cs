using Home_Simulation_3.DAL;
using Home_Simulation_3.Models;
using Home_Simulation_3.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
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

        public IActionResult Create()
        {
            ViewBag.Positions = new SelectList(
                _context.Positions,
                "Id",
                "Name");

            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEmployeeVM vm)
        {
            ViewBag.Positions = new SelectList(
                _context.Positions,
                "Id",
                "Name");

            if (!ModelState.IsValid)
                return View();

            Employee employee = new Employee()
            {
                Name = vm.Name,
                FullAdress = vm.FullAdress,
                ImageUrl = vm.ImageUrl,
                PositionId = vm.PositionId
            };

            _context.Employees.Add(employee);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var employee = _context.Employees
                .FirstOrDefault(x => x.Id == id);

            employee.IsDeleted = true;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}