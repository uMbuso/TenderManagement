using TenderManagementAPI.Models; using TenderManagementAPI.Models.Enums;
namespace TenderManagementAPI.Repositories.Interfaces
{
    public interface ISubmissionRepository
    {
        Task<TenderSubmission> CreateAsync(TenderSubmission submission);
        Task<TenderSubmission?> GetByIdAsync(int id);
        Task<TenderSubmission?> GetByIdAndUserAsync(int id, int userId);
        Task<bool> UpdateAsync(TenderSubmission submission);
        Task<bool> UpdateStatusAsync(int id, SubmissionStatus status, DateTime? submittedAt = null);
        Task<bool> SoftDeleteAsync(int id);
        Task<IEnumerable<TenderSubmission>> GetUserDraftsAsync(int userId);
        Task<IEnumerable<TenderSubmission>> GetUserCompletedAsync(int userId);
        Task<int> AddSupportingImageAsync(SupportingImage image);
        Task<IEnumerable<SupportingImage>> GetSupportingImagesAsync(int submissionId);
        Task<Signature?> GetSignatureAsync(int submissionId);
        Task<int> AddSignatureAsync(Signature signature);
        Task<bool> HasSignatureAsync(int submissionId);
        Task LogActivityAsync(UserActivity activity);
        Task<Dictionary<SubmissionStatus, int>> GetStatusCountsForUserAsync(int userId);
        Task<IEnumerable<TenderSubmission>> GetFilteredSubmissionsAsync(int userId, SubmissionStatus? status, string? search, int page, int pageSize);
        Task<int> GetFilteredCountAsync(int userId, SubmissionStatus? status, string? search);
    }
}
