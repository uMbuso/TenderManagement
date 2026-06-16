namespace TenderManagementAPI.DTOs.Submission
{
    public class SubmissionUpdateDto
    {
        public string TenderTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public decimal TenderValue { get; set; }
        public string? Notes { get; set; }
    }
}
