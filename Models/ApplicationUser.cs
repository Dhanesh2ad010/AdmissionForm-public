using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdmissionForm.Models
{
    [Index(nameof(EmployeeID), IsUnique = true)]

    public class ApplicationUser:IdentityUser
    {

        [Required]
        
        [Display(Name = "Employee ID")]
        public string? EmployeeID { get; set; }
        
 
        [Required]
        public Roles? Roles { get; set; }
        
        [Required]
        public Departments? Departments { get; set; }
        public bool Is_active { get; set; } = true;
    }
}