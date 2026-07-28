using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Required]
        [StringLength(200, ErrorMessage ="Can't be more than 200 characters")]
        public string Name { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
