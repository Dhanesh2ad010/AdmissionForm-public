using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AdmissionForm.Pages.Admission
{
    public class UploadSuccessModel : PageModel
    {
        public string FileName { get; set; } = "";
        public string PreviewUrl { get; set; } = "";

        public void OnGet()
        {
            FileName = TempData["UploadedFileName"]?.ToString() ?? "your image";
            PreviewUrl = TempData["PreviewUrl"]?.ToString() ?? "";
        }
    }

}
