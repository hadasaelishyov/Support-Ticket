using Backend.Models;

namespace Backend.Services
{
    public class LocalFileStorageService: IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] AllowedContentTypes =
        {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

        public LocalFileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<TicketImage?> SaveImageAsync(IFormFile? image)
        {
            if (image == null || image.Length == 0)
            {
                return null;
            }

            if (!AllowedContentTypes.Contains(image.ContentType))
            {
                throw new InvalidOperationException("Only JPEG, PNG and WEBP images are allowed.");
            }

            var uploadsDirectory = Path.Combine(
                _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                "uploads"
            );

            if (!Directory.Exists(uploadsDirectory))
            {
                Directory.CreateDirectory(uploadsDirectory);
            }

            var fileExtension = Path.GetExtension(image.FileName);
            var safeFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsDirectory, safeFileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return new TicketImage
            {
                FileName = safeFileName,
                OriginalFileName = image.FileName,
                ContentType = image.ContentType,
                RelativePath = $"/uploads/{safeFileName}"
            };
        }
    }
}
