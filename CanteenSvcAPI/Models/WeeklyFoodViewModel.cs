using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class WeeklyFoodViewModel
    {

        public List<WeeklyFoodList> weekly1_FoodLists { get; set; } = new List<WeeklyFoodList>();
        public string Week1StartDate { get; set; } = string.Empty;
        public string Week1EndDate { get; set; } = string.Empty;

        public List<WeeklyFoodList> weekly2_FoodLists { get; set; } = new List<WeeklyFoodList>();
        public string Week2StartDate { get; set; } = string.Empty;
        public string Week2EndDate { get; set; } = string.Empty;

        public List<WeeklyFoodList> weekly3_FoodLists { get; set; } = new List<WeeklyFoodList>();
        public string Week3StartDate { get; set; } = string.Empty;
        public string Week3EndDate { get; set; } = string.Empty;

        public List<WeeklyFoodList> weekly4_FoodLists { get; set; } = new List<WeeklyFoodList>();
        public string Week4StartDate { get; set; } = string.Empty;
        public string Week4EndDate { get; set; } = string.Empty;

        public List<WeeklyFoodList> weekly5_FoodLists { get; set; } = new List<WeeklyFoodList>();
        public string Week5StartDate { get; set; } = string.Empty;
        public string Week5EndDate { get; set; } = string.Empty;

    }
    public class WeeklyFoodList
    {
        public string DayOfWeek { get; set; } = string.Empty;
        public List<FoodForReport> BreakfastFoods { get; set; } = new List<FoodForReport>();
        public List<FoodForReport> LunchFoods { get; set; } = new List<FoodForReport>();
        public List<FoodForReport> SnacksFoods { get; set; } = new List<FoodForReport>();
        public List<FoodForReport> DinnerFoods { get; set; } = new List<FoodForReport>();
        public List<FoodForReport> QuickFoods { get; set; } = new List<FoodForReport>();
    }

    public class FoodForReport
    {
        public int FoodID { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
