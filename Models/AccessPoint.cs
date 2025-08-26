using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class AccessPoint
    {
        [Key]
        public int ID { get; set; }

        public string Action { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        public int PageGroupID { get; set; }
        public PageGroup PageGroup { get; set; } = null!;

        public ICollection<RoleAccessPoint> RoleAccessPoints { get; set; } = new List<RoleAccessPoint>();
    }
}