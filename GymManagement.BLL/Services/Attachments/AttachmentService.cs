using GymManagement.BLL.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymManagement.BLL.Services.Attachments
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxAttachmentSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".png", ".jpeg", ".jpg"];

        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead)
                return Result<string?>.Fail("Invalid file stream");

            if (fileStream.Length == 0)
                return Result<string?>.Fail("File is empty");

            if (fileStream.Length > MaxAttachmentSize)
                return Result<string?>.Fail($"Attachment size exceeds {MaxAttachmentSize / (1024 * 1024)} MB");

            var fileExtension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(fileExtension) ||
                !AllowedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
            {
                return Result<string?>.Fail($"Extension '{fileExtension}' is not allowed");
            }

            var uploadsFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);

            var storedFileName = $"{Guid.NewGuid()}{fileExtension.ToLowerInvariant()}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(stream, ct);
                return Result<string?>.Ok(storedFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload file {FileName}", fileName);
                return Result<string?>.Fail($"Failed to upload file {fileName}");
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            var safeFileName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, safeFileName);
            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => null
            };

            if (contentType is null) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, contentType);
        }

        public Result Delete(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return Result.Validation("Invalid file name or folder");

            var safeFileName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(_env.ContentRootPath, folderName, safeFileName);

            try
            {
                if (!File.Exists(fullPath))
                    return Result.NotFound($"File {safeFileName} not found");

                File.Delete(fullPath);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete attachment {FilePath}", fullPath);
                return Result.Fail($"Failed to delete attachment {safeFileName}");
            }
        }
    }
}
