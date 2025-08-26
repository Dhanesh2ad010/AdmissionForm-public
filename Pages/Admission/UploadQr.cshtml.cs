using AdmissionForm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AdmissionForm.Pages.Admission
{
    public class UploadQrModel : PageModel
    {
        private readonly QrCodeService _qrCodeService;

        public Dictionary<string, string> UploadUrls { get; private set; } = new();
        public Dictionary<string, string> QrImagesBase64 { get; private set; } = new();

        public UploadQrModel(QrCodeService qrCodeService)
        {
            _qrCodeService = qrCodeService;
        }

        public void OnGet()
        {
            var types = new[] { "student", "father", "mother", "signature" };
            var baseUrl = $"{Request.Scheme}://{Request.Host}/Admission/UploadViaQr?type=";

            foreach (var type in types)
            {
                var url = $"{baseUrl}{type}";

                UploadUrls[type] = url;

                var qrBytes = _qrCodeService.GenerateQrCode(url);
                var base64 = Convert.ToBase64String(qrBytes);
                QrImagesBase64[type] = $"data:image/png;base64,{base64}";
            }
        }
    }
}
