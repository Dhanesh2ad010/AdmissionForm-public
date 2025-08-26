using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class PageGroup
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<AccessPoint> AccessPoints { get; set; } = new List<AccessPoint>();
        public ICollection<RolePageGroup> RolePageGroups { get; set; } = new List<RolePageGroup>();
        
    }
}