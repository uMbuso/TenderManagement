namespace TenderManagementAPI.Models
{
    public class Signature
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public int SignedBy { get; set; }
        public DateTime SignedAt { get; set; }
    }
}
