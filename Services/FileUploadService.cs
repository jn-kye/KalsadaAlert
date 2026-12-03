namespace KalsadaAlert.Services
{
    public class FileUploadService(IWebHostEnvironment env)
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public async Task<(bool Success, string? PhotoPath, string? ErrorMessage)> SavePhotoAsync(IFormFile? file)
        {
            if (file is null || file.Length == 0)
                return (false, null, "Please upload a photo of the hazard.");

            if (file.Length > MaxFileSizeBytes)
                return (false, null, "Photo size must not exceed 5 MB.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
                return (false, null, "Only .jpg, .jpeg, .png, and .webp image files are allowed.");

            if (!await HasValidImageSignatureAsync(file, extension))
                return (false, null, "The uploaded file is not a valid image.");

            var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return (true, $"/uploads/{fileName}", null);
        }

        public void DeletePhoto(string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
                return;

            var fileName = Path.GetFileName(photoPath);
            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var fullPath = Path.Combine(env.WebRootPath, "uploads", fileName);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private static async Task<bool> HasValidImageSignatureAsync(IFormFile file, string extension)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

            return extension switch
            {
                ".jpg" or ".jpeg" => bytesRead >= 3
                    && header[0] == 0xFF
                    && header[1] == 0xD8
                    && header[2] == 0xFF,

                ".png" => bytesRead >= 8
                    && header[0] == 0x89
                    && header[1] == 0x50
                    && header[2] == 0x4E
                    && header[3] == 0x47
                    && header[4] == 0x0D
                    && header[5] == 0x0A
                    && header[6] == 0x1A
                    && header[7] == 0x0A,

                ".webp" => bytesRead >= 12
                    && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                    && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,

                _ => false
            };
        }
    }
}
