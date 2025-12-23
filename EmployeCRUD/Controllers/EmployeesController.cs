using EmployeCRUD.DAO;
using EmployeCRUD.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;




namespace EmployeCRUD.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {
        private readonly EmployeeDao _db;

        public EmployeesController(EmployeeDao db)
        {
            _db = db;
        }

        // GET: /Employees
        public IActionResult Index()
        {
            var list = _db.GetAllEmployees();
            return View(list);
        }

        // GET: /Employees/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee e)
        {
            if (!ModelState.IsValid) return View(e);

            _db.InsertEmployee(e);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Employees/Edit/5
        public IActionResult Edit(int id)
        {
            var emp = _db.GetEmployeeById(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee e)
        {
            if (!ModelState.IsValid) return View(e);

            _db.UpdateEmployee(e);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Employees/Delete/5
        public IActionResult Delete(int id)
        {
            var emp = _db.GetEmployeeById(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: /Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.DeleteEmployee(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
