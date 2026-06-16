namespace TenderManagementAPI.Models
{
    public class SupportingImage
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}
