using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class RolePageGroup
    {
        [Key]
        public int ID { get; set; }
        public int RoleId { get; set; }
        public Roles Role { get; set; } = null!;

        public int PageGroupId { get; set; }
        public PageGroup PageGroup { get; set; } = null!;
    }
}