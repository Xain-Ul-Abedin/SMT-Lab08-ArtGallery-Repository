namespace ArtGalleryRazorRepository.Data
{
    public class ArtworkImageService
    {
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public ArtworkImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                throw new InvalidOperationException("Unsupported image format. Allowed: .jpg, .jpeg, .png, .webp");

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("Image file size exceeds the 5 MB limit.");

            string folder = Path.Combine(_env.WebRootPath, "images", "artworks");
            Directory.CreateDirectory(folder);

            string uniqueName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(folder, uniqueName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/artworks/{uniqueName}";
        }

        public void DeleteImage(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string trimmed = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            string fullPath = Path.Combine(_env.WebRootPath, trimmed);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
