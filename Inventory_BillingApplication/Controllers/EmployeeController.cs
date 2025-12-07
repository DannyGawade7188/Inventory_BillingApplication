using Inventory_BillingApplication.Data;
using Inventory_BillingApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_BillingApplication.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var emp = _context.Employees.Find(id);

            if (emp == null)
                return NotFound();

            return View(emp);
        }

        [HttpPost]
        public IActionResult Update(Employee emp)
        {
          

            _context.Employees.Update(emp);
            _context.SaveChanges();

            TempData["success"] = "Employee updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
            {
                TempData["error"] = "Employee not found!";
                return RedirectToAction("Index");
            }

            _context.Employees.Remove(emp);
            _context.SaveChanges();

            TempData["success"] = "Employee deleted!";
            return RedirectToAction("Index");
        }



    }
}
