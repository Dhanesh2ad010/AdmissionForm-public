using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class SeatAllottedCategory
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }
}
