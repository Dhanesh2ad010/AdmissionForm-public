using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace AdmissionForm.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _env;

        public ImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> UploadAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            const long maxFileSize = 1 * 500 * 1024; // 1 MB

            if (file.Length > maxFileSize)
            {
                // Compress image until it's under 1MB
                using var image = await Image.LoadAsync(file.OpenReadStream());

                int quality = 90;
                byte[] imageBytes;

                do
                {
                    using var ms = new MemoryStream();
                    var encoder = new JpegEncoder { Quality = quality };
                    await image.SaveAsync(ms, encoder);
                    imageBytes = ms.ToArray();
                    quality -= 5; // reduce quality gradually
                }
                while (imageBytes.Length > maxFileSize && quality > 10);

                await File.WriteAllBytesAsync(filePath, imageBytes);
            }
            else
            {
                using var stream = new FileStream(filePath, FileMode.OpenOrCreate);
                await file.CopyToAsync(stream);
            }

            return Path.Combine("uploads", folder, fileName).Replace("\\", "/");
        }

        public string GetImageUrl(string filePath)
        {
            return "/" + filePath;
        }
    }
}
