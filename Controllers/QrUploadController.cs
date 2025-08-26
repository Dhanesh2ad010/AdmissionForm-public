using Microsoft.AspNetCore.Mvc;
using AdmissionForm.Services;


namespace AdmissionForm.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class QrUploadController : ControllerBase
    {
        private readonly IImageService _imageService;
        private readonly IAdmissionSessionService _sessionService;

        public QrUploadController(IImageService imageService, IAdmissionSessionService sessionService)
        {
            _imageService = imageService;
            _sessionService = sessionService;
        }

        [HttpPost("{type}")]
        public async Task<IActionResult> UploadViaQr(string type, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var path = await _imageService.UploadAsync(file, "students");

            var sessionModel = _sessionService.Load();
            switch (type.ToLower())
            {
                case "student":
                    sessionModel.PersonalDetails.ProfilePhotoPath = path;
                    break;
                case "father":
                    sessionModel.PersonalDetails.FatherProfilePhotoPath = path;
                    break;
                case "mother":
                    sessionModel.PersonalDetails.MotherProfilePhotoPath = path;
                    break;
                case "signature":
                    sessionModel.PersonalDetails.SignaturePath = path;
                    break;
                default:
                    return BadRequest("Invalid type.");
            }

            _sessionService.Save(sessionModel);
            return Ok(new { success = true, path });
        }
    }

}
