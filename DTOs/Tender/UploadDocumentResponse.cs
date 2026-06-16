namespace TenderManagementAPI.DTOs.Tender
{
    public class UploadDocumentResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }
    }
}
