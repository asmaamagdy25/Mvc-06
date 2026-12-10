using GymManagement.Services.Interfaces;

namespace GymManagement.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

        private readonly IWebHostEnvironment _env;

        public AttachmentService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxFileSize) return null;

            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension)) return null;

            var uploadsFolderPath = GetFolderPath(folderName);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var fileFullPath = Path.Combine(uploadsFolderPath, storedFileName);

            using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await fileStream.CopyToAsync(fs, ct);

            return storedFileName;
        }

        public bool Delete(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder)) return false;

            var safeName = Path.GetFileName(fileName);
            var filePath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(filePath)) return false;

            File.Delete(filePath);
            return true;
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder)) return null;

            var safeName = Path.GetFileName(fileName);
            var filePath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(filePath)) return null;

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, GetContentType(Path.GetExtension(safeName)));
        }

        private string GetFolderPath(string folderName)
        {
            var folderPath = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(folderPath);

            return folderPath;
        }

        private static string GetContentType(string extension) => extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}
