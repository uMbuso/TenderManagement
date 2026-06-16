using TenderManagementAPI.DTOs.Dashboard; using TenderManagementAPI.Models.Enums; using TenderManagementAPI.Repositories.Interfaces;
namespace TenderManagementAPI.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ISubmissionRepository _repo;
        public DashboardService(ISubmissionRepository repo) => _repo = repo;
        public async Task<DashboardResponse> GetDashboardStatsAsync(int userId)
        {
            var counts = await _repo.GetStatusCountsForUserAsync(userId);
            return new DashboardResponse
            {
                DraftCount = counts.GetValueOrDefault(SubmissionStatus.Draft),
                InProgressCount = counts.GetValueOrDefault(SubmissionStatus.InProgress),
                SubmittedCount = counts.GetValueOrDefault(SubmissionStatus.Submitted),
                ApprovedCount = counts.GetValueOrDefault(SubmissionStatus.Approved),
                RejectedCount = counts.GetValueOrDefault(SubmissionStatus.Rejected),
                TotalSubmissions = counts.Values.Sum()
            };
        }
    }
    public interface IDashboardService { Task<DashboardResponse> GetDashboardStatsAsync(int userId); }
}
