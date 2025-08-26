using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdmissionForm.Models
{
    public class AcademicDetails
    {
        [Key]
        public int ID { get; set; }

        [StringLength(100)]
        [Display(Name = "Counselling Application No")]
        public string? CounsellingApplicationNo { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "GQ Admission Number")]
        public string? GQAdmissionNumber { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Counselling General Rank")]
        public string? CounsellingGeneralRank { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Scholar Ship")]
        public string? ScholarShip { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "First Graduate CertificateNo")]
        public string? FirstGraduateCertificateNo { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "GovPer")]
        public string? GovPer { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Occupation { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Job Details")]
        public string JobDetails { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Family Annual income of Parent/Guardian\r\n(As per income Certificate)")]
        public string AnnualIncome { get; set; } = string.Empty;

    

   
        [Required]
        [StringLength(100)]
        [Display(Name = "Name of the Bank")]
        public string NameOfTheBank { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Branch Name of the Bank")]
        public string BranchNameOfTheBank { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Branch Code No")]
        public string? BranchCodeNo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string IFSC { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MICR { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Account Holder Name")]
        public string AccountHolderName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Account No")]
        public string AccountNo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "How did you Know about college?")]
        public string How { get; set; } = string.Empty;
        [StringLength(50)]
        [Display(Name = "Admission Category")]
        public string? AdmissionCategory { get; set; } = string.Empty;


        [Required]
        public DateTime DateAdmission { get; set; } = DateTime.Now;


        [StringLength(50)]
        public string? AcademicYear { get; set; } = DateTime.Now.Year.ToString();
        public int AdmissionRecordsId { get; set; }
        public AdmissionRecords? AdmissionRecords { get; set; }
    }
}