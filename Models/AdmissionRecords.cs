using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using Org.BouncyCastle.Utilities;

namespace AdmissionForm.Models
{
    public class AdmissionRecords
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Admission No")]
        public string? AdmissionNo { get; set; } = null;
        [Display(Name = "Admission For")]
        [Required(ErrorMessage = "Admission For is required.")]
        [StringLength(255, ErrorMessage = "Admission For cannot be longer than 255 characters.")]
        public string AdmissionFor { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] AdmissionForOptions => new[]
        {
            new SelectListItem("I Year", "I Year"),
            new SelectListItem("Direct II Year", "Direct II Year"),
        };
        [Display(Name = "Quota")]
        [Required(ErrorMessage = "Quota is required.")]
        [StringLength(255, ErrorMessage = "Quota cannot be longer than 255 characters.")]
        public string Quota { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] QuotaOptions => new[]
        {
            new SelectListItem("GOVERNMENT QUOTA", "GOVERNMENT QUOTA"),
            new SelectListItem("MANAGEMENT QUOTA", "MANAGEMENT QUOTA"),
          
        };
       
        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required.")]
        [StringLength(255, ErrorMessage = "Department cannot be longer than 255 characters.")]
        public string Department { get; set; } = string.Empty;



        [Display(Name = "Mode")]
        [Required(ErrorMessage = "Mode is required.")]
        [StringLength(255, ErrorMessage = "Mode cannot be longer than 255 characters.")]
        public string Mode { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] ModeOptions => new[]
        {
            new SelectListItem("Transport", "Transport"),
            new SelectListItem("Hostel", "Hostel"),
        };
        [Display(Name = "Certificate Status")]
        public bool CertificateStatus { get; set; } = false;

        [Display(Name = "Certificate Verification Date")]
        [DataType(DataType.Date)]
        public DateTime? CertificateVerificationDate { get; set; }

        [Display(Name = "Admission Round")]
        public string? Round { get; set; }
        [NotMapped]
        public SelectListItem[] ROUND_CHOICES = {
            new SelectListItem("Special Reservation", "Special Reservation"),
            new SelectListItem("Round 1", "Round 1"),
            new SelectListItem("Round1 Upward", "Round1 Upward"),
            new SelectListItem("Round 2", "Round 2"),
            new SelectListItem("Round 2 Upward", "Round 2 Upward"),
            new SelectListItem("Round 3", "Round 3"),
            new SelectListItem("Round 3 Upward", "Round 3 Upward"),
            new SelectListItem("Supplementary Counseling", "Supplementary Counseling"),
            new SelectListItem("SCA to SC Counseling", "SCA to SC Counseling")
        };

        [Display(Name = "Round Admitted Category")]
        public string? AdmittedCategory { get; set; }
        public SelectListItem[] CATEGORY_CHOICES = {
            new SelectListItem("General Academic", "General Academic"),
            new SelectListItem("General Govt 7.5%", "General Govt 7.5%"),
            new SelectListItem("Govt 7.5% DA", "Govt 7.5% DA"),
            new SelectListItem("Govt 7.5% Ex-Servicemen", "Govt 7.5% Ex-Servicemen"),
            new SelectListItem("Govt 7.5% Sports", "Govt 7.5% Sports"),
            new SelectListItem("General DA", "General DA"),
            new SelectListItem("General Ex-Servicemen", "General Ex-Servicemen"),
            new SelectListItem("General Sports", "General Sports"),
            new SelectListItem("General Vocational", "General Vocational")
        };

        [Display(Name = "12th Group Code")]
        [StringLength(100)]
        public string? GroupCode { get; set; }

        [Display(Name = "Seat Allotted Category")]
        public string? AllottedCommunity { get; set; }
        public SelectListItem[] COMMUNITY_CHOICES = {
            new  SelectListItem("OC", "OC"),
            new SelectListItem("BC", "BC"),
            new SelectListItem("BCM", "BCM"),
            new SelectListItem("MBC", "MBC"),
            new SelectListItem("SC", "SC"),
            new SelectListItem("SCA", "SCA"),
            new SelectListItem("ST", "ST"),
            new SelectListItem("OC Voational", "OC Vocational"),
            new SelectListItem("BC Vocational", "BC Vocational"),
            new SelectListItem("BCM Vocational", "BCM Vocational"),
            new SelectListItem("MBC Vocational", "MBC Vocational"),
            new SelectListItem("SC Vocational", "SC Vocational"),
            new SelectListItem("SCA Vocational", "SCA Vocational"),
            new SelectListItem("ST Vocational", "ST Vocational"),
            new SelectListItem("GOVT OC", "GOVT OC"),
            new SelectListItem("GOVT BC", "GOVT BC"),
            new SelectListItem("GOVT BCM", "GOVT BCM"),
            new SelectListItem("GOVT MBC", "GOVT MBC"),
            new SelectListItem("GOVT SC", "GOVT SC"),
            new SelectListItem("GOVT SCA", "GOVT SCA"),
            new SelectListItem("GOVT ST", "GOVT ST"),
            new SelectListItem("GOVT OC Vocational", "GOVT OC Vocational"),
            new SelectListItem("GOVT BC Vocational", "GOVT BC Vocational"),
            new SelectListItem("GOVT BCM Vocational", "GOVT BCM Vocational"),
            new SelectListItem("GOVT MBC Vocational", "GOVT MBC Vocational"),
            new SelectListItem("GOVT SC Vocational", "GOVT SC Vocational"),
            new SelectListItem("GOVT SCA Vocational", "GOVT SCA Vocational"),
            new SelectListItem("GOVT ST Vocational", "GOVT ST Vocational")
        };
        public int PersonalDetailsId { get; set; }
        [ForeignKey("PersonalDetailsId")]
        public PersonalDetails? PersonalDetails { get; set; }
        public int AcademicDetailsId { get; set; }
        [ForeignKey("AcademicDetailsId")]
        public AcademicDetails? AcademicDetails { get; set; }

        public int? SchoolDetailsId { get; set; }
        [ForeignKey("SchoolDetailsId")]
        public SchoolDetails? SchoolDetails { get; set; }
        public int? TransportDetailsId { get; set; }
        [ForeignKey("TransportDetailsId")]
        public TransportDetails? TransportDetails { get; set; }

       
    }
}