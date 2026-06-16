using TenderManagementAPI.Models.Enums;
namespace TenderManagementAPI.DTOs.Submission
{
    public class SubmissionDetailsResponse
    {
        public int Id { get; set; }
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
        public TenderDocumentDto TenderDocument { get; set; } = null!;
        public SignatureDto? Signature { get; set; }
        public List<SupportingImageDto> SupportingImages { get; set; } = new();
    }
    public class TenderDocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
    public class SignatureDto
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateTime SignedAt { get; set; }
    }
    public class SupportingImageDto
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}
