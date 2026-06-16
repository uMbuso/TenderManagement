namespace TenderManagementAPI.DTOs.Submission
{
    public class AutoSaveDto
    {
        public string? TenderTitle { get; set; }
        public string? CompanyName { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
        public decimal? TenderValue { get; set; }
        public string? Notes { get; set; }
    }
}
