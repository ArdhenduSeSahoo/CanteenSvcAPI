namespace CanteenSvcAPI.Models.DTO
{
    public class FeedbackSubmitDTO
    {
        public string EmpId { get; set; }
        public string? Feedback { get; set; }
        public string? EmpName { get; set; } = string.Empty;

    }
}
