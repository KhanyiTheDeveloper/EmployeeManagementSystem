using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        [StringLength(100, ErrorMessage ="Can't have more than a 100 characters")]
        public string FirstName { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Can't have more than a 100 characters")]
        public string LastName { get; set; }
        [Required]
        public int Age { get; set; }

        [Required]
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        //For the soft delete
        public bool IsActive { get; set; }
        //Navigation property
        public virtual Department Department { get; set; }

    }
}
