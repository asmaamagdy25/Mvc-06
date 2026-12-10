using GymManagement.Services.Interfaces;

namespace GymManagement.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> UploadAsync(Stream stream, string fileName, string folder, CancellationToken ct = default)
        {
            if (stream is null || !stream.CanRead || stream.Length == 0)
            {
                _logger.LogWarning("Upload rejected: empty file {FileName}", fileName);
                return null;
            }

            if (stream.Length > MaxFileSize)
            {
                _logger.LogWarning("Upload rejected: {FileName} is bigger than 5 MB", fileName);
                return null;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Upload rejected: {Extension} is not an allowed extension", extension);
                return null;
            }

            var folderPath = GetFolderPath(folder);
            Directory.CreateDirectory(folderPath);

            var newFileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(folderPath, newFileName);

            try
            {
                using var fileStream = new FileStream(filePath, FileMode.CreateNew);
                await stream.CopyToAsync(fileStream, ct);
                return newFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed for {FileName}", fileName);
                return null;
            }
        }

        private string GetFolderPath(string folder) => Path.Combine(_environment.ContentRootPath, folder);

        public bool Delete(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder)) return false;

            var safeName = Path.GetFileName(fileName);
            var filePath = Path.Combine(GetFolderPath(folder), safeName);

            try
            {
                if (!File.Exists(filePath)) return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete failed for {FileName}", safeName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder)) return null;

            var safeName = Path.GetFileName(fileName);
            var filePath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(filePath)) return null;

            try
            {
                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return (stream, GetContentType(Path.GetExtension(safeName).ToLowerInvariant()));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reading {FileName} failed", safeName);
                return null;
            }
        }

        private static string GetContentType(string extension) => extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}
