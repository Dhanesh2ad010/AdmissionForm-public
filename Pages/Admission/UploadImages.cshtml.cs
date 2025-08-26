using AdmissionForm.Models;
using AdmissionForm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AdmissionForm.Pages.Admission
{
    // Pages/UploadImages.cshtml.cs
    
    public class UploadImagesModel : PageModel
    {
        private readonly IAdmissionSessionService? _sessionService;
        [BindProperty(SupportsGet = true)]
        public string Token { get; set; } = "";

        [BindProperty]
        public IFormFile ProfilePhoto { get; set; } = null!;
        [BindProperty]
        public IFormFile FatherPhoto { get; set; } = null!;
        [BindProperty]
        public IFormFile MotherPhoto { get; set; } = null!;
        [BindProperty]
        public IFormFile Signature { get; set; } = null!;

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet([FromServices] ILinkTokenService tokenService)
        {
            var (ok, _, error) = tokenService.ValidateToken(Token);
            if (!ok)
            {
                ErrorMessage = $"Invalid or expired link: {error}";
                return Page();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(
            [FromServices] ILinkTokenService tokenService,
            [FromServices] IImageService imageService,
            [FromServices] IAdmissionSessionService _sessionService)
        {
   
            var (ok, aadhaar, error) = tokenService.ValidateToken(Token);
            if (!ok)
            {
                ErrorMessage = $"Invalid or expired link: {error}";
                return Page();
            }

            var session = _sessionService.Load();
          

            if (ProfilePhoto is { Length: > 0 })
                session.PersonalDetails.ProfilePhotoPath = await imageService.UploadAsync(ProfilePhoto, $"{DateTime.Now.Year}/{session.PersonalDetails.AadhaarNumber}");
 
            if (FatherPhoto is { Length: > 0 })
                session.PersonalDetails.FatherProfilePhotoPath = await imageService.UploadAsync(FatherPhoto, $"{DateTime.Now.Year}/{session.PersonalDetails.AadhaarNumber}");
          
            if (MotherPhoto is { Length: > 0 })
               
                session.PersonalDetails.MotherProfilePhotoPath = await imageService.UploadAsync(MotherPhoto, $"{DateTime.Now.Year}/{session.PersonalDetails.AadhaarNumber}");

            if (Signature is { Length: > 0 })
                session.PersonalDetails.SignaturePath = await imageService.UploadAsync(Signature, $"{DateTime.Now.Year}/{session.PersonalDetails.AadhaarNumber}");

            _sessionService.Save(session);
            return RedirectToPage("UploadSuccess", new { Token });
        }
    }
}
