namespace AdmissionForm.Services
{
    public interface IImageService
    {
        Task<string> UploadAsync(IFormFile file, string folder);
        string GetImageUrl(string filePath);
    }

}
