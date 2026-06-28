using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project2.Data;
using project2.Models;

namespace project2.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly AppDbContext _db;
        public DepartmentController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            var departments = await _db.Departments.Where(p => p.IsActive == true)
                                                   .ToListAsync();
                                                   
            return View(departments);
        }

        //Get:CReate Department

        public async Task<IActionResult> Create()
        {
            return View();
        }

        //Post: Create

        public async Task<IActionResult> Create(Department obj)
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

            return View(obj);
        }

        //Get:Edit

        public async Task<IActionResult> Edit(int? id)
        {
            if(id==null)
                return NotFound();

            var departmentFrmDb = await _db.Departments.FindAsync(id);
            if (departmentFrmDb == null)
                return NotFound();

            return View(departmentFrmDb);
        }

        //Post: Edit 

        public async Task<IActionResult> Edit(int? id, Department dep)
        {
            if (id!=null || id!=dep.DepartmentId)
                return NotFound();
            try
            {
                _db.Update(dep);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            catch (DbUpdateException)
            {
                if (!_db.Departments.Any(d => d.DepartmentId == id))
                    return NotFound();
                else
                    throw;
            }

            return View();
        }

        //Get:Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) 
                return NotFound();
            var departmentFrmDb = await _db.Departments.FirstOrDefaultAsync(d=>d.DepartmentId == id);
            if (departmentFrmDb == null)
                return NotFound();

            return View(departmentFrmDb);
        }

        //Post: HardDelete
        public async Task<IActionResult> HardDelete(int id)
        {
            var departments = await _db.Departments.FindAsync(id);
            if (departments != null)
            {
                _db.Departments.Remove(departments);
                await _db.SaveChangesAsync();

            }
            return RedirectToAction(nameof(Index));
        }
        //Post: SoftDelete
        public async Task<IActionResult> SoftDelete(int id)
        {
            var departments = await _db.Departments.FindAsync(id);
            if (departments != null)
            {
                departments.IsActive = false;
                _db.Update(departments);
                await _db.SaveChangesAsync();

            }
            return RedirectToAction(nameof(Index));
        }
    }
}
