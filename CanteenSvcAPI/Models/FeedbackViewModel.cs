using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class FeedbackViewModel
    {
        public List<FoodFeedbackDTO> foodOrders { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }

    public class FoodFeedbackDTO
    {
        public string FoodName { get; set; } = string.Empty;
        public string Feedback { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public DateTime FeedbackDate { get; set; }
    }
}
