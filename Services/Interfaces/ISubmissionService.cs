using Microsoft.AspNetCore.Http;
using TenderManagementAPI.DTOs.Common;
using TenderManagementAPI.DTOs.Submission;
using TenderManagementAPI.Models.Enums;

namespace TenderManagementAPI.Services.Interfaces
{
    public interface ISubmissionService
    {
        Task<SubmissionResponseDto> CreateDraftAsync(SubmissionCreateDto dto, int userId);
        Task<SubmissionResponseDto> UpdateAsync(int id, SubmissionUpdateDto dto, int userId);
        Task<SubmissionResponseDto> AutoSaveAsync(int id, AutoSaveDto dto, int userId);
        Task<SubmissionDetailsResponse> GetByIdAsync(int id, int userId);
        Task<bool> SubmitAsync(int id, int userId);
        Task<bool> DeleteAsync(int id, int userId);
        Task<IEnumerable<SubmissionResponseDto>> GetUserDraftsAsync(int userId);
        Task<IEnumerable<SubmissionResponseDto>> GetUserCompletedAsync(int userId);

        Task<IEnumerable<string>> UploadImagesAsync(int submissionId, List<IFormFile> files, int userId);
        Task<string> UploadSignatureAsync(int submissionId, IFormFile file, int userId);

        Task<byte[]> ExportToPdfAsync(int submissionId, int userId);

        Task<(IEnumerable<SubmissionResponseDto> Items, int TotalCount)> GetFilteredSubmissionsAsync(
            int userId, SubmissionStatus? status, string? search, PaginationParams pagination);
    }
}