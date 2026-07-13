using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project2.Models
{
    public class Employee
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "The  Employee Name is required")]
        public string EmployeeName { get; set; } = null!;

        [Required(ErrorMessage = "Employee age is required")]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
        public int Age { get; set; }

        [Required(ErrorMessage = "The  Department  Name is required")]
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        public virtual Department Department { get; set; }
    }
}
