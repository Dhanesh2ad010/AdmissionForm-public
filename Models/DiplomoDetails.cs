using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdmissionForm.Models
{
    public class DiplomoDetails
    {
        [Key]
        public int ID { get; set; }

        [StringLength(100)]
        [Display(Name = "Name of the Polytechnic College")]
        public string? NameOfThePolytechnicCollege { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Polytechnic College Place")]

        public string? PolytechnicCollegePlace { get; set; } = string.Empty;



        [StringLength(50)]
        [Display(Name = "Medium of Study")]
        public string? MediumOfStudy { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Year of Passing")]
        public string? YearOfPassing { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Diploma RegisterNo")]
        public string? DiplomaRegisterNo { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Diploma CertificateNo")]
        public string? DiplomaCertificateNo { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Diploma Studied In")]
        public string? DiplomaStudiedIn { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name= "Semester 1 Total Mark")]
        public string? Sem1TotalMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name= "Semester 1 Obtain Mark")]
        public string? Sem1ObtainMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 2 Total Mark")]
        public string? Sem2TotalMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 2 Obtain Mark")]
        public string? Sem2ObtainMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 3 Total Mark")]
        public string? Sem3TotalMark { get; set; } = string.Empty;

        [StringLength(5)]
        [Display(Name = "Semester 3 Obtain Mark")]
        public string? Sem3ObtainMark { get; set; } = string.Empty;

        [StringLength(5)]
        [Display(Name= "Semester 4 Total Mark")]
        public string? Sem4TotalMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 4 Obtain Mark")]
        public string? Sem4ObtainMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 5 Total Mark")]
        public string? Sem5TotalMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 5 Obtain Mark")]
        public string? Sem5ObtainMark { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Semester 6 Total Mark")]
        public string? Sem6TotalMark { get; set; } = string.Empty;

        [StringLength(5)]
        [Display(Name = "Semester 6 Obtain Mark")]
        public string? Sem6ObtainMark { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Total Percentage")]
        public string? TotalPercentages { get; set; } = string.Empty;

        [StringLength(5)]
        [Display(Name = "Diploma Total Mark")]
        public string? DiplomaTotalMark { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Diploma Obtain Mark")]
        public string? DiplomaObtainMark { get; set; }

        public int SchoolDetailsId { get; set; }

        public SchoolDetails? SchoolDetails { get; set; }
    }
}