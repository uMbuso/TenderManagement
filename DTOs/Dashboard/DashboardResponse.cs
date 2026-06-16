namespace TenderManagementAPI.DTOs.Dashboard
{
    public class DashboardResponse
    {
        public int DraftCount { get; set; }
        public int InProgressCount { get; set; }
        public int SubmittedCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int TotalSubmissions { get; set; }
    }
}
