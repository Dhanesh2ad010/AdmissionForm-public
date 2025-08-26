
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices.Swift;
using System.Threading.Tasks;
using AdmissionForm.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdmissionForm.Models
{

    public class PersonalDetails
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(255, ErrorMessage = "Name cannot be longer than 255 characters.")]
        public string Name { get; set; } = string.Empty;
        [Display(Name = "Date of Birth")]
        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }
        [Display(Name = "Gender")]
        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(50, ErrorMessage = "Gender cannot be longer than 50 characters.")]
        public string Gender { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] GenderOptions => new[]
        {

            new SelectListItem("Male", "Male"),
            new SelectListItem("Female", "Female"),
            new SelectListItem("Other", "Other")
        };
        [Display(Name = "Age")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
        [Required(ErrorMessage = "Age is required.")]
        public int Age { get; set; } = 0;
        [Display(Name = "Nationality")]
        [Required(ErrorMessage = "Nationality is required.")]
        [StringLength(100, ErrorMessage = "Nationality cannot be longer than 100 characters.")]
        public string Nationality { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] NationalityOptions => new[]
        {
            new SelectListItem("Indian", "Indian"),
            new SelectListItem("Others", "Others"),

        };
        [Display(Name = "Religion")]
        [Required(ErrorMessage = "Religion is required.")]
        [StringLength(100, ErrorMessage = "Religion cannot be longer than 100 characters.")]
        public string Religion { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] ReligionOptions => new[]
        {
            new SelectListItem("Hindu", "Hindu"),
            new SelectListItem("Muslim", "Muslim"),
            new SelectListItem("Christian", "Christian"),
            new SelectListItem("Jain", "Jain"),
            new SelectListItem("Buddhist", "Buddhist"),
            new SelectListItem("Other", "Other")
        };
        [Display(Name = "Caste")]
        [Required(ErrorMessage = "Caste is required.")]
        [StringLength(100, ErrorMessage = "Caste cannot be longer than 100 characters.")]
        public string Caste { get; set; } = string.Empty;
        [Display(Name = " Mother Tongue")]
        [Required(ErrorMessage = "Mother Tongue is required.")]
        [StringLength(100, ErrorMessage = "Mother Tongue cannot be longer than 100 characters.")]
        public string MotherTongue { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] MotherTongueOptions => new[]
        {
            new SelectListItem("Tamil", "Tamil"),
            new SelectListItem("Kannada", "Kannada"),
            new SelectListItem("Telugu", "Telugu"),
            new SelectListItem("Malayalam", "Malayalam"),
            new SelectListItem("Hindi", "Hindi"),
            new SelectListItem("Other", "Other")
        };
        [Display(Name = "Nativity")]
        [Required(ErrorMessage = "Nativity is required.")]
        [StringLength(100, ErrorMessage = "Nativity cannot be longer than 100 characters.")]
        public string Nativity { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] NativityOptions => new[]
        {
            new SelectListItem("TAMIL NADU", "TAMIL NADU"),
            new SelectListItem("KARNATAKA", "KARNATAKA"),
            new SelectListItem("KERALA", "KERALA"),
            new SelectListItem("ANDHRA PRADESH", "ANDHRA PRADESH"),
            new SelectListItem("TELANGANA", "TELANGANA"),
            new SelectListItem("OTHER STATE", "OTHER STATE"),
        };
        [Display(Name = "Personal Mobile No")]
        [Required(ErrorMessage = "Personal Mobile No is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Personal Mobile No must be a 10-digit number.")]
        [StringLength(10, ErrorMessage = "Personal Mobile No cannot be longer than 10 digits.")]
        public string PersonalMobileNo { get; set; } = string.Empty;
        [Display(Name = "Personal Email ID")]
        [Required(ErrorMessage = "Personal Email ID is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(255, ErrorMessage = "Personal Email ID cannot be longer than 255 characters.")]
        public string PersonalEmailID { get; set; } = string.Empty;
        [Display(Name = "Father Name")]
        [StringLength(255, ErrorMessage = "Father Name cannot be longer than 255 characters.")]
        public string? FatherName { get; set; } = string.Empty;
        [Display(Name = "Father Mobile No")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Father Mobile No must be a 10-digit number.")]
        [StringLength(10, ErrorMessage = "Father Mobile No cannot be longer than 10 digits.")]
        public string? FatherMobileNo { get; set; } = string.Empty;
        [Display(Name = "Mother Name")]
        [StringLength(255, ErrorMessage = "Mother Name cannot be longer than 255 characters.")]
        public string? MotherName { get; set; } = string.Empty;
        [Display(Name = "Mother Mobile No")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mother Mobile No must be a 10-digit number.")]
        [StringLength(10, ErrorMessage = "Mother Mobile No cannot be longer than 10 digits.")]
        public string? MotherMobileNo { get; set; } = string.Empty;
        [Display(Name = "Guardian Name")]
        public string? GuardianName { get; set; } = string.Empty;
        [Display(Name = "Guardian Mobile No")]
        public string? GuardianMobileNo { get; set; } = string.Empty;
        [Display(Name = "Community")]
        [Required(ErrorMessage = "Community is required.")]
        [StringLength(100, ErrorMessage = "Community cannot be longer than 100 characters.")]
        public string Community { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] CommunityOptions => new[]
        {
            new SelectListItem("BC", "BC"),
            new SelectListItem("MBC", "MBC"),
            new SelectListItem("SC", "SC"),
            new SelectListItem("ST", "ST"),
            new SelectListItem("OC", "OC"),
            new SelectListItem("BCM", "BCM"),
            new SelectListItem("SCA", "SCA"),
            new SelectListItem("DNC", "DNC"),
        };
        [Display(Name = "Community Number")]
        [Required(ErrorMessage = "Community Number is required.")]
        [StringLength(50, ErrorMessage = "Community Number cannot be longer than 50 characters.")]
        public string CommunityNumber { get; set; } = string.Empty;
        [Display(Name = "Aadhaar Number")]
        [Required(ErrorMessage = "Aadhaar Number is required.")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar Number must be a 12-digit number.")]
        [StringLength(12, ErrorMessage = "Aadhaar Number cannot be longer than 12 digits.")]
        public string AadhaarNumber { get; set; } = string.Empty;
        [Display(Name = "Roll Number")]
        public string? RollNumber { get; set; } = string.Empty;
        [Display(Name = "Registeration Number")]
        public string? RegisterationNumber { get; set; } = string.Empty;
        [NotMapped]
        public List<SelectListItem>? Districts { get; set; }

        public void LoadDistricts(DistrictService service)
        {
            Districts = service.GetDistricts();

        }
        [NotMapped]
        public List<SelectListItem>? Taluk { get; set; }

        public void LoadTaluk(TalukService service)
        {
            Taluk = service.GetTaluk();
        }


        [Display(Name = "Permanent Address No")]
        [Required(ErrorMessage = "Permanent Address No is required.")]
        [StringLength(50, ErrorMessage = "Permanent Address No cannot be longer than 50 characters.")]
        public string PermanentAddressNo { get; set; } = string.Empty;
        [Display(Name = "Permanent Address Street")]
        [Required(ErrorMessage = "Permanent Address Street is required.")]
        [StringLength(255, ErrorMessage = "Permanent Address Street cannot be longer than 255 characters.")]
        public string PermanentAddressStreet { get; set; } = string.Empty;
        [Display(Name = "Permanent Address Location")]
        [Required(ErrorMessage = "Permanent Address Location is required.")]
        [StringLength(255, ErrorMessage = "Permanent Address Location cannot be longer than 255 characters.")]
        public string PermanentAddressLocation { get; set; } = string.Empty;
        [Display(Name = "Permanent Address Pincode")]
        [Required(ErrorMessage = "Permanent Address Pincode is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Permanent Address Pincode must be a 6-digit number.")]
        [StringLength(6, ErrorMessage = "Permanent Address Pincode cannot be longer than 6 digits.")]
        public string PermanentAddressPincode { get; set; } = string.Empty;
        [Display(Name = "Permanent Address Taluk")]
        [Required(ErrorMessage = "Permanent Address Taluk is required.")]
        [StringLength(100, ErrorMessage = "Permanent Address Taluk cannot be longer than 100 characters.")]
        public string PermanentAddressTaluk { get; set; } = string.Empty;
        [Display(Name = "Permanent Address District")]
        [Required(ErrorMessage = "Permanent Address District is required.")]
        [StringLength(100, ErrorMessage = "Permanent Address District cannot be longer than 100 characters.")]
        public string PermanentAddressDistrict { get; set; } = string.Empty;
        [Display(Name = "Permanent Address State")]
        [Required(ErrorMessage = "Permanent Address State is required.")]
        [StringLength(100, ErrorMessage = "Permanent Address State cannot be longer than 100 characters.")]
        public string PermanentAddressState { get; set; } = string.Empty;
        [NotMapped]
        public SelectListItem[] StateOptions => new[]
        {
            new SelectListItem("Tamil Nadu", "Tamil Nadu"),
            new SelectListItem("Karnataka", "Karnataka"),
            new SelectListItem("Kerala", "Kerala"),
            new SelectListItem("Andhra Pradesh", "Andhra Pradesh"),
            new SelectListItem("Telangana", "Telangana"),
            new SelectListItem("Others", "Others")
        };
        [Display(Name = "Communication Address No")]
        [Required(ErrorMessage = "Communication Address No is required.")]
        [StringLength(50, ErrorMessage = "Communication Address No cannot be longer than 50 characters.")]
        public string CommunicationAddressNo { get; set; } = string.Empty;
        [Display(Name = "Communication Address Street")]
        [Required(ErrorMessage = "Communication Address Street is required.")]
        [StringLength(255, ErrorMessage = "Communication Address Street cannot be longer than 255 characters.")]
        public string CommunicationAddressStreet { get; set; } = string.Empty;
        [Display(Name = "Communication Address Location")]
        [Required(ErrorMessage = "Communication Address Location is required.")]
        [StringLength(255, ErrorMessage = "Communication Address Location cannot be longer than 255 characters.")]
        public string CommunicationAddressLocation { get; set; } = string.Empty;
        [Display(Name = "Communication Address Pincode")]
        [Required(ErrorMessage = "Communication Address Pincode is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Communication Address Pincode must be a 6-digit number.")]
        [StringLength(6, ErrorMessage = "Communication Address Pincode cannot be longer than 6 digits.")]
        public string CommunicationAddressPincode { get; set; } = string.Empty;
        [Display(Name = "Communication Address Taluk")]
        [Required(ErrorMessage = "Communication Address Taluk is required.")]
        [StringLength(100, ErrorMessage = "Communication Address Taluk cannot be longer than 100 characters.")]
        public string CommunicationAddressTaluk { get; set; } = string.Empty;
        [Display(Name = "Communication Address District")]
        [Required(ErrorMessage = "Communication Address District is required.")]
        [StringLength(100, ErrorMessage = "Communication Address District cannot be longer than 100 characters.")]
        public string CommunicationAddressDistrict { get; set; } = string.Empty;
        [Display(Name = "Communication Address State")]
        [Required(ErrorMessage = "Communication Address State is required.")]
        [StringLength(100, ErrorMessage = "Communication Address State cannot be longer than 100 characters.")]
        public string CommunicationAddressState { get; set; } = string.Empty;

        [Display(Name = "Profile Photo Path")]
        public string? ProfilePhotoPath { get; set; }


        [Display(Name = "Father Profile Photo Path")]
        public string? FatherProfilePhotoPath { get; set; }


        [Display(Name = "Mother Profile Photo Path")]
        public string? MotherProfilePhotoPath { get; set; }


        [Display(Name = "Signature Path")]
        public string? SignaturePath { get; set; }


        [NotMapped]
        [Display(Name = "Profile Photo")]
        public IFormFile? ProfilePhotoFile { get; set; }

        [NotMapped]
        [Display(Name = "Father Profile Photo")]
        public IFormFile? FatherProfilePhotoFile { get; set; }

        [NotMapped]
        [Display(Name = "Mother Profile Photo")]
        public IFormFile? MotherProfilePhotoFile { get; set; }

        [NotMapped]
        [Display(Name = "Signature")]
        public IFormFile? SignatureFile { get; set; }


        [Display(Name = "EMIS ID")]
        [Required(ErrorMessage = "EMIS ID is required.")]
        [StringLength(50, ErrorMessage = "EMIS ID cannot be longer than 50 characters.")]
        public string EMISID { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int AdmissionRecordsId { get; set; }
        public AdmissionRecords? AdmissionRecords { get; set; }

        public interface IImageService
        {
            Task<string> UploadAsync(IFormFile file, string folder);
            string GetImageUrl(string filePath);
        }

        // Constructor-style initializer

    }
}

