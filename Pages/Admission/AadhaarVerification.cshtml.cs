using AdmissionForm.Data;
using AdmissionForm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Pages.Admission
{
    public class AadhaarVerificationModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AadhaarVerificationModel(ApplicationDbContext context)
        {
            _context = context;
        }
        [BindProperty]
        [Required(ErrorMessage = "Aadhaar number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar number must be 12 digits")]
        public string AadhaarNumber { get; set; }
        public List<AdmissionRecords> VerifyAadhaar {  get; set; }

        public void OnGet() { 
        
        }

        public IActionResult OnPost(
            )
        {
            if (!ModelState.IsValid)
            {
                
                return Page();
            }
            string normalizedAadhaar = AadhaarNumber?.Trim();

            // Check across all admission records
            bool exists = _context.AdmissionRecords
                .Any(r => r.PersonalDetails != null &&
                          r.PersonalDetails.AadhaarNumber == normalizedAadhaar);

            if (exists)
            {
                ModelState.AddModelError("AadhaarNumber", "This Aadhaar number is already registered.");
                return Page();
            }


            if (exists)
            {
                ModelState.AddModelError("AadhaarNumber", "This Aadhaar number is already registered.");
                return Page();
            }

            // TODO: Add Aadhaar verification logic here
            return RedirectToPage("./Create", new { aadhaar = AadhaarNumber });
        }
    }
}