using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project2.Data;
using project2.Models;

namespace project2.Controllers
{
    

    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        public EmployeeController(AppDbContext db)
        {
            _db = db;
            
        }

        
        public async Task<IActionResult> Index()
        {
            var employees = await _db.Employees.Include(p => p.Department)
                                                .Where(p => p.IsActive == true)
                                                .ToListAsync();
            return View(employees);
        }

        //Get:Create
        public async Task<IActionResult> Create()
        {
            ViewBag.DepartmentList = new SelectList(_db.Departments.ToList(), "DepartmentId", "DepartmentName");
            return View();
        }



        //Post: Create
        [HttpPost]
        public async Task<IActionResult> Create(Employee obj)
        {
            try
            {
               
                    _db.Add(obj);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes");
            }
            ViewBag.DepartmentList= new SelectList(_db.Departments.ToList(),
                                                   "DepartmentId","DepartmentName",
                                                   obj.DepartmentId);
            return View(obj);
        }

        //Get:Edit

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var employeeFromDb = await _db.Employees.FindAsync(id);

            if(employeeFromDb== null)
                return NotFound();

            ViewBag.DepartmentList = new SelectList(_db.Departments.ToList(),
                                                  "DepartmentId", "DepartmentName",
                                                employeeFromDb.DepartmentId);

            return View(employeeFromDb);
        }
        //Post:Edit
        [HttpPost]
         public async Task<IActionResult> Edit(int?id,Employee obj)
        {
            if(id != obj.EmployeeId)
                return NotFound();

            try
            {
                _db.Update(obj);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                if (!_db.Employees.Any(p => p.EmployeeId == id))
                    return NotFound();
                else
                    throw;
            }
            ViewBag.DepartmentList = new SelectList(_db.Departments.ToList(),
                                      "DepartmentId", "DepartmentName",
                                    obj.DepartmentId);

            return View(obj);
        }

        //GET: Delete

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var employeeFrmDb = await _db.Employees.Include(p=>p.Department)
                                                   .FirstOrDefaultAsync(p=>p.EmployeeId== id);

            if(employeeFrmDb == null)
                return NotFound();
            return View(employeeFrmDb);

        }
        //Post: Hard Delete
        [HttpPost]
        public async Task<IActionResult> HardDelete(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if(employee != null)
            {
                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if(employee != null)
            {
                employee.IsActive = false;
                _db.Update(employee);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
                
        }


       
    }
}
