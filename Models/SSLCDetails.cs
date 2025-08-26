using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
namespace AdmissionForm.Models
{
    public class SSLCDetails
    {
        [Key]
        public int ID { get; set; }
        [Display(Name = "10th School Name")]
        public string SchoolName { get; set; } = string.Empty;

        [Display(Name = "10th School Type")]
        public string SchoolType { get; set; } = string.Empty;

        [Display(Name = "10th Place of School")]
        public string PlaceofSchool { get; set; } = string.Empty;

        [Display(Name = "10th School Category")]
        public string SchoolCategory { get; set; } = string.Empty;

        [Display(Name = "10th School Medium")]
        public string SchoolMedium { get; set; } = string.Empty;

        [Display(Name = "10th Passing Year")]
        public string PassingYear { get; set; } = string.Empty;

        [Display(Name = "10th Roll Number")]
        public string RollNumber { get; set; } = string.Empty;

        [Display(Name = "10th Register Number")]
        public string RegisterNumber { get; set; } = string.Empty;

        [Display(Name = "10th Mark Sheet Number")]
        public string MarkSheetNumber { get; set; } = string.Empty;

        [Display(Name = "10th Studied In")]
        public string StudiedIn { get; set; } = string.Empty;


        [Display(Name = "Language")]
        public string? Language { get; set; } = "Language";

        [Display(Name = "Language Obtained Marks")]
        public string? LanguageObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "Language Marks")]
        public string? LanguageMarks { get; set; } = string.Empty;

        [Display(Name = "English")]

        public string English { get; set; } = "English";

        [Display(Name = "English Obtained Marks")]
        public string EnglishObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "English Marks")]
        public string EnglishMarks { get; set; } = string.Empty;

        [Display(Name = "Mathematics")]
        public string Mathematics { get; set; } = "Mathematics";

        [Display(Name = "Mathematics Obtained Marks")]    
        public string MathematicsObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "Mathematics Marks")]
        public string MathematicsMarks { get; set; } = string.Empty;

        [Display(Name = "Science")]
        public string Science { get; set; } = "Science";

        [Display(Name = "Science Obtained Marks")]
        public string ScienceObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "Science Marks")]
        public string ScienceMarks { get; set; } = string.Empty;

        [Display(Name = "Social Science")]
        public string SocialScience { get; set; } = "Social Science";

        [Display(Name = "Social Science Obtained Marks")]
        public string SocialScienceObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "Social Science Marks")]
        public string SocialScienceMarks { get; set; } = string.Empty;

        [Display(Name = "Other Subject")]
        public string? OtherSubject { get; set; } = string.Empty;

        [Display(Name = "Other Subject Obtained Marks")]
        public string? OtherSubjectObtainedMarks { get; set; } = string.Empty;

        [Display(Name = "Other Subject Marks")]
        public string? OtherSubjectMarks { get; set; } = string.Empty;

        [Display(Name = "Total Marks")]
        public string TotalMarks { get; set; } = string.Empty;

        [Display(Name = "Obtained Marks")]
        public string ObtainedMarks { get; set; } = string.Empty;
        public int SchoolDetailsId { get; set; }
        public SchoolDetails? SchoolDetails { get; set; }
    }

}