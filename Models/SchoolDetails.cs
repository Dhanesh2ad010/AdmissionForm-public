using AdmissionForm.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AdmissionForm.Models
{
    public class SchoolDetails
    {
        [Key]
        public int ID { get; set; }
        [Display(Name ="6th School Name")]
        public string SchoolName6th { get; set; } = string.Empty;
        [Display(Name = "6th School Type")]
        public string SchoolType6th { get; set; } = string.Empty;

        [Display(Name = "6th School Category")]
        public string SchoolCategory6th { get; set; } = string.Empty;

        [Display(Name = "6th School Medium")]
        public string SchoolMedium6th { get; set; } = string.Empty;

        [Display(Name = "6th Passing Year")]
        public string PassingYear6th { get; set; } = string.Empty;

        [Display(Name = "7th School Name")]
        public string SchoolName7th { get; set; } = string.Empty;

        [Display(Name = "7th School Type")]
        public string SchoolType7th { get; set; } = string.Empty;

        [Display(Name = "7th School Category")]
        public string SchoolCategory7th { get; set; } = string.Empty;

        [Display(Name = "7th School Medium")]
        public string SchoolMedium7th { get; set; } = string.Empty;

        [Display(Name = "7th Passing Year")]
        public string PassingYear7th { get; set; } = string.Empty;

        [Display(Name = "8th School Name")]
        public string SchoolName8th { get; set; } = string.Empty;

        [Display(Name = "8th School Category")]
        public string SchoolCategory8th { get; set; } = string.Empty;

        [Display(Name = "8th School Type")]
        public string SchoolType8th { get; set; } = string.Empty;

        [Display(Name = "8th School Medium")]
        public string SchoolMedium8th { get; set; } = string.Empty;

        [Display(Name = "8th Passing Year")]
        public string PassingYear8th { get; set; } = string.Empty;

        [Display(Name = "9th School Name")]
        public string SchoolName9th { get; set; } = string.Empty;

        [Display(Name = "9th School Type")]
        public string SchoolType9th { get; set; } = string.Empty;

        [Display(Name = "9th School Category")]
        public string SchoolCategory9th { get; set; } = string.Empty;

        [Display(Name = "9th School Medium")]
        public string SchoolMedium9th { get; set; } = string.Empty;

        [Display(Name = "9th Passing Year")]
        public string PassingYear9th { get; set; } = string.Empty;
        [Display(Name = "TPS Eligibility")]
        public bool TPSEligibility { get; set; } = false;
        [Display(Name = "PP SchoolName")]
        public bool PPSchoolName { get; set; } = false;
        public int? SSLCDetailsId { get; set; }
        [ForeignKey("SSLCDetailsId")]
        public SSLCDetails? SSLCDetails { get; set; }
        public int? HSCDetailsId { get; set; }
        [ForeignKey("HSCDetailsId")]
        public HSCDetails? HSCDetails { get; set; }
        public int? DiplomoDetailsId { get; set; }
        [ForeignKey("DiplomoDetailsId")]
        public DiplomoDetails? DiplomoDetails { get; set; }
        public int AdmissionRecordsId { get; set; }
        public AdmissionRecords? AdmissionRecords { get; set; }
        [NotMapped]
        public SelectListItem[] SchoolTypes => new[]
        {
            new SelectListItem("State Board", "State Board"),
            new SelectListItem("CBSE", "CBSE"),
            new SelectListItem("ICSE","ICSE")

        };
        [NotMapped]
        public SelectListItem[] SchoolStudiedin => new[] 
        {
            new SelectListItem("Tamil Nadu","Tamil Nadu"),
            new SelectListItem("Kerala","Kerala"),
            new SelectListItem("Karnataka","Karnataka"),
            new SelectListItem("Andhra Pradesh","Andhra Pradesh"),
            new SelectListItem("Others","Others")
        };
        [NotMapped]
        public SelectListItem[] SchoolMediumofStudy => new[]
        {
            new SelectListItem("English","English"),
            new SelectListItem("Tamil","Tamil")
        };
        [NotMapped]
        public SelectListItem[] SchoolCategory => new[]
        {
            new SelectListItem("Government","Government"),
            new SelectListItem("Aided","Aided"),
            new SelectListItem("Private", "Private"),
            new SelectListItem("Others", "Others")
        };
        [NotMapped]
        [Display(Name ="12th Education Qualification")]
        public SelectListItem[] EducationQualificationoption => new[]
        {
            new SelectListItem("Academic", "HSC(Academic)"),
            new SelectListItem("Vocational", "HSC(Vocational)"),
        };
        [Display(Name ="Qualification")]
        public string Qualification = "None" ;
        [NotMapped]
        public SelectListItem[] QualificationOptions => new[]
        {
            new SelectListItem("Select","None",true),
            new SelectListItem("Diploma Regular","Diploma Regular"),
            new SelectListItem("Diploma Lateral Entry","Diploma Lateral Entry")
        };
        [NotMapped]
        public SelectListItem[] ACaElectiveOptions => new[]
        {
            new SelectListItem("Computer Science","Computer Science"),
            new SelectListItem("Biology","Biology")
        };
        [NotMapped]
        public SelectListItem[] VocElectiveOptions => new[]
        {
            new SelectListItem("Mathematics","Mathematics"),
            new SelectListItem("Physics","Physics")
        };

        [NotMapped]
        public List<SelectListItem>? Schools { get; set; }

        public async Task LoadSchoolsAsync(SchoolRecords service)
        {
            Schools = await service.GetSchoolAsync();
        }


    }

}