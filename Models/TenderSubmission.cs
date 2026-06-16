using TenderManagementAPI.Models.Enums;
namespace TenderManagementAPI.Models
{
    public class TenderSubmission
    {
        public int Id { get; set; }
        public int TenderDocumentId { get; set; }
        public int UserId { get; set; }
        public string TenderTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public decimal TenderValue { get; set; }
        public SubmissionStatus Status { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
