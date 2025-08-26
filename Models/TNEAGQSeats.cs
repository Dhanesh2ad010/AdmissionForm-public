using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class TNEAGQSeats
    {
        [Key]
        public int ID { get; set; }
        public string Department { get; set; } = string.Empty;
        public int GQSeats { get; set; } = 0;
        public string AcademicYear { get; set; } = string.Empty;
    }
}