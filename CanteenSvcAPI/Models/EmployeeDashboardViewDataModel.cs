using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class EmployeeDashboardViewDataModel : LayoutViewDataModel
    {
        public List<string> BreakfastFoods { get; set; } = new List<string>();
        public List<string> LunchFoods { get; set; } = new List<string>();
        public List<string> SnacksFoods { get; set; } = new List<string>();
        public List<string> DinnerFoods { get; set; } = new List<string>();
        public List<string> MyOrderBreakfastFoods { get; set; } = new List<string>();
        public List<string> MyOrderLunchFoods { get; set; } = new List<string>();
        public List<string> MyOrderSnacksFoods { get; set; } = new List<string>();
        public List<string> MyOrderDinnerFoods { get; set; } = new List<string>();
        public string Quote { get; set; } = string.Empty;
        public string QuoteAuthor { get; set; } = string.Empty;
        //public List<FoodDetails> Foods { get; set; } = new List<FoodDetails>();
    }
    public class BotAssistantViewDataModel : LayoutViewDataModel
    {

    }
}
