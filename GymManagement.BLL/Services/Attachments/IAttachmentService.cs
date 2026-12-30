using GymManagement.BLL.Common;

namespace GymManagement.BLL.Services.Attachments
{
    public interface IAttachmentService
    {
        Task<Result<string?>> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        (Stream stream, string contentType)? GetFile(string fileName, string folderName);
        Result Delete(string fileName, string folderName);
    }
}
