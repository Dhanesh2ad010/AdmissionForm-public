using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class RoleAccessPoint
    {
        [Key]
        public int ID { get; set; }
        public int RoleId { get; set; }
        public Roles Role { get; set; } = null!;

        public int AccessPointId { get; set; }
        public AccessPoint AccessPoint { get; set; } = null!;
    }
}