using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public class Department
    {
        [Required]
        public int DepartmentId { get; set; }
        [Required (ErrorMessage ="The  Department Name is required")]
        public string DepartmentName {  get; set; }
        [Required]
        public bool IsActive {  get; set; }

        public ICollection<Employee> Employee { get; set; }
    }
}
