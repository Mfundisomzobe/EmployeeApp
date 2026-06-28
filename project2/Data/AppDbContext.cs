using Microsoft.EntityFrameworkCore;
using project2.Models;

namespace project2.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options): base (options)
        {
            
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "Information Technology",
                    IsActive = true
                },
                 new Department
                 {
                     DepartmentId = 2,
                     DepartmentName = "Human Resource",
                     IsActive = true
                 }


                );
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    EmployeeName = "Mfundiso Mzobe",
                    Age = 23,
                    DepartmentId = 1,
                    IsActive = true
                },
                 new Employee
                 {
                     EmployeeId = 2,
                     EmployeeName = "Jackie Chan",
                     Age = 44,
                     DepartmentId = 2,
                     IsActive = true
                 }
                );


        }
    }
}
