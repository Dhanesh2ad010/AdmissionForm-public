using System.ComponentModel.DataAnnotations;
namespace AdmissionForm.Models
{
    public class RoundAdmittedCategory
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }
}
