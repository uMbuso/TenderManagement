using Microsoft.AspNetCore.Http; using TenderManagementAPI.DTOs.Tender; using TenderManagementAPI.Models; using TenderManagementAPI.Repositories.Interfaces; using TenderManagementAPI.Services.Interfaces;
namespace TenderManagementAPI.Services
{
    public class TenderService : ITenderService
    {
        private readonly ITenderRepository _tenderRepo; private readonly IFileStorageService _fileStorage; private readonly ISubmissionRepository _activityRepo;
        public TenderService(ITenderRepository tr, IFileStorageService fs, ISubmissionRepository ar) { _tenderRepo = tr; _fileStorage = fs; _activityRepo = ar; }
        public async Task<UploadDocumentResponse> UploadDocumentAsync(IFormFile file, int userId)
        {
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf") throw new ArgumentException("Only PDF files");
            if (file.Length > 10 * 1024 * 1024) throw new ArgumentException("Max 10MB");
            var fileName = await _fileStorage.SaveFileAsync(file, "documents");
            var doc = new TenderDocument { FileName = fileName, OriginalFileName = file.FileName, FilePath = Path.Combine("documents", fileName), UploadedBy = userId, UploadedAt = DateTime.UtcNow };
            var created = await _tenderRepo.CreateDocumentAsync(doc);
            await _activityRepo.LogActivityAsync(new UserActivity { UserId = userId, Action = "UploadDocument", Details = $"Uploaded {file.FileName}", CreatedAt = DateTime.UtcNow });
            return new UploadDocumentResponse { Id = created.Id, FileName = created.OriginalFileName, UploadedAt = created.UploadedAt };
        }
    }
    public interface ITenderService { Task<UploadDocumentResponse> UploadDocumentAsync(IFormFile file, int userId); }
}
