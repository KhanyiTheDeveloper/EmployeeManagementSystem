using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        //All Employees with their Department
        public async Task<IActionResult> Index()
        {
            var employee = await _context.Employees
                            .Include(e => e.Department)
                            .Where(e => e.IsActive)
                            .ToListAsync();


            return View(employee);
        }
        //Search for employees according to department
        public async Task<IActionResult> Search(string query)
        {
            var filteredEmployeesByDepartment = await _context.Employees
                                                .Include(e => e.Department)
                                                .Where(e => e.Department.Name.Contains(query) && e.IsActive == true)
                                                .ToListAsync();

            return View("Index", filteredEmployeesByDepartment); // or your search view if it's separate
        }

        //Add New Employee
        public IActionResult AddEmployee()
        {
            ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(), "DepartmentId", "Name");
            return View();
        }

        //POST: Add New Employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmployee(Employee employee)
        {
            try
            {
                employee.IsActive = true;
                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "You added a new employee successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. " +
                    "Try again, and if the problem persists, " +
                    "see your system administrator.");
            }

            //Repopulate dropdown if model is invalid
            ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(), "DepartmentId", "Name", employee.DepartmentId);
            return View(employee);
        }

        //Edit Employee
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(), "DepartmentId", "Name", employee.DepartmentId);
            return View(employee);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId)
                return NotFound();

            try
            {
                employee.IsActive = true;
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["UpdateMessage"] = "You updated an employee successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.EmployeeId == id))
                    return NotFound();
                else
                    throw;
            }

        }

        //Soft Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                            .Include(e => e.Department)
                            .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if(employee != null)
            {
                employee.IsActive = false; //this part performs the soft delete
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["DeleteMessage"] = "You deleted an employee successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        //Get employees over a specific age
        public async Task<IActionResult> GetCertainAge()
        {
            var employee = await _context.Employees
                            .Where(e => e.Age >= 30 && e.IsActive == true)
                            .ToListAsync();

            return View(employee);
        }
    }
}
