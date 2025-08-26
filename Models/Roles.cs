using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
public class Roles
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }

        public ICollection<RolePageGroup> RolePageGroups { get; set; } = new List<RolePageGroup>();
        public ICollection<RoleAccessPoint> RoleAccessPoints { get; set; } = new List<RoleAccessPoint>();
    }
}