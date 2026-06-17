using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project2.Data;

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
            var employees = await _db.Employees.Include(e => e.Department)
                                         .Where(e => e.IsActive == true).
                                         ToListAsync();
            return View(employees);
        }


    }
}
