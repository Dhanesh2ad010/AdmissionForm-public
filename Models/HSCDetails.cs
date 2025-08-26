using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AdmissionForm.Models
{
    public class HSCDetails
    {
        [Key]
        public int ID { get; set; }
        [Display(Name = "11th School Name")]
        public string? SchoolName11th { get; set; } = string.Empty;

        [Display(Name = "11th School Type")]
        public string? SchoolType11th { get; set; } = string.Empty;

        [Display(Name = "11th School Category")]
        public string? SchoolCategory11th { get; set; } = string.Empty;

        [Display(Name = "11th School Medium")]
        public string? SchoolMedium11th { get; set; } = string.Empty;

        [Display(Name = "11th Passing Year")]
        public string? PassingYear11th { get; set; } = string.Empty;

        [Display(Name = "11th School Place")]
        public string? PlaceofSchool11th { get; set; } = string.Empty;

        [Display(Name = "12th School Name")]
        public string? SchoolName12th { get; set; } = string.Empty;

        [Display(Name = "12th School Type")]
        public string? SchoolType12th { get; set; } = string.Empty;

        [Display(Name = "12th School Category")]
        public string? SchoolCategory12th { get; set; } = string.Empty;

        [Display(Name = "12th School Medium")]
        public string? SchoolMedium12th { get; set; } = string.Empty;

        [Display(Name = "12th Passing Year")]
        public string? PassingYear12th { get; set; } = string.Empty;

        [Display(Name = "12th School Place")]
        public string? PlaceofSchool12th { get; set; } = string.Empty;

        [Display(Name = "12th Roll Number")]
        public string? RollNumber12th { get; set; } = string.Empty;

        [Display(Name = "12th Register Number")]
        public string? RegisterNumber12th { get; set; } = string.Empty;

        [Display(Name = "12th Marksheet Number")]
        public string? MarkSheetNumber12th { get; set; } = string.Empty;
        [Display(Name = "12th std Studied in")]
        public string? Studiedin12th { get; set; } = string.Empty;

        [Display(Name = "12th Education Qualification")]
        public string? EducationQualification12th { get; set; } = string.Empty;

        // Academic Stream Marks
        [Display(Name = "12th Academic - Language Mark")]
        public string? TwelfthStdAcaLanguageMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - English Mark")]
        public string? TwelfthStdAcaEnglishMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Mathematics Mark")]
        public string? TwelfthStdAcaMathematicsMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Physics Mark")]
        public string? TwelfthStdAcaPhysicsMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Chemistry Mark")]
        public string? TwelfthStdAcaChemistryMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Elective Name")]
       
        public string? TwelfthStdAcaElectiveName { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Elective Mark")]
        public string? TwelfthStdAcaElectiveMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Total Marks")]
        public string? TwelfthStdAcaTotalMarks { get; set; } = string.Empty;

        [Display(Name = "12th Academic - Cut Off Mark")]
        public string? TwelfthStdAcaCutOffMark { get; set; } = string.Empty;

        [Display(Name = "12th Academic - PCM Average")]
        public string? TwelfthStdAcaPCMAverage { get; set; } = string.Empty;

        // Vocational Stream Marks
        [Display(Name = "12th Vocational - Language Mark")]
        public string? TwelfthStdVocLanguageMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - English Mark")]
        public string? TwelfthStdVocEnglishMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Chemistry Mark")]
        public string? TwelfthStdVocChemistryMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Math/Physics Name")]
        public string? TwelfthStdVocMathematicsOrPhysicsName { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Math/Physics Mark")]
        public string? TwelfthStdVocMathematicsOrPhysicsMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Theory Name")]
        public string? TwelfthStdVocVocationalTheoryName { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Theory Mark")]
        public string? TwelfthStdVocVocationalTheoryMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Practical Mark")]
        public string? TwelfthStdVocPracticalMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Total Marks")]
        public string? TwelfthStdVocTotalMarks { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - Cut Off Mark")]
        public string? TwelfthStdVocCutOffMark { get; set; } = string.Empty;

        [Display(Name = "12th Vocational - PCM Average")]
        public string? TwelfthStdVocPCMAverage { get; set; } = string.Empty;
        public int SchoolDetailsId { get; set; }
    
        public SchoolDetails? SchoolDetails { get; set; }
    }
}