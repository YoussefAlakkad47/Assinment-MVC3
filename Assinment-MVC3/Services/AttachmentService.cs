namespace Assinment_MVC3.Services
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

        public async Task<string?> UploadAsync(Stream? stream, string? fileName, string folder, CancellationToken cancellationToken = default)
        {
            if (stream is null || !stream.CanRead)
            {
                _logger.LogWarning("Rejected upload because the stream is missing.");
                return null;
            }

            if (stream.CanSeek && stream.Length == 0)
            {
                _logger.LogWarning("Rejected upload {FileName} because it is empty.", fileName);
                return null;
            }

            if (stream.CanSeek && stream.Length > MaxFileSize)
            {
                _logger.LogWarning("Rejected upload {FileName} because it is larger than 5 MB.", fileName);
                return null;
            }

            var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Rejected upload {FileName} because .{Extension} is not allowed.", fileName, extension);
                return null;
            }

            var storedName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(GetFolderPath(folder), storedName);

            try
            {
                Directory.CreateDirectory(GetFolderPath(folder));
                await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await stream.CopyToAsync(output, cancellationToken);
                return storedName;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to store {FileName}.", fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }

                return null;
            }
        }

        public bool Delete(string? storedName, string folder)
        {
            if (string.IsNullOrWhiteSpace(storedName) || string.IsNullOrWhiteSpace(folder))
            {
                return false;
            }

            var safeName = Path.GetFileName(storedName);
            if (string.IsNullOrEmpty(safeName))
            {
                return false;
            }

            var fullPath = Path.Combine(GetFolderPath(folder), safeName);
            if (!File.Exists(fullPath))
            {
                return false;
            }

            try
            {
                File.Delete(fullPath);
                return true;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to delete {FileName}.", safeName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string? storedName, string folder)
        {
            if (string.IsNullOrWhiteSpace(storedName) || string.IsNullOrWhiteSpace(folder))
            {
                return null;
            }

            var safeName = Path.GetFileName(storedName);
            if (string.IsNullOrEmpty(safeName))
            {
                return null;
            }

            var fullPath = Path.Combine(GetFolderPath(folder), safeName);
            if (!File.Exists(fullPath))
            {
                return null;
            }

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, ContentType(safeName));
        }

        private string GetFolderPath(string folder)
        {
            var safeFolder = Path.GetFileName(folder.Trim());
            return Path.Combine(_environment.ContentRootPath, safeFolder);
        }

        private static string ContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }
    }
}
