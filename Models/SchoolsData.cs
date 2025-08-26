using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class SchoolData
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}