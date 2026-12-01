using CanteenSvcAPI.CanteenRepository.Models;
using CanteenSvcAPI.Models.DTO;

namespace CanteenSvcAPI.Models
{
    public class MyOrderViewDataModel : LayoutViewDataModel
    {
        public List<FoodOrderDto> BreakFastFoodOrders { get; set; } = new List<FoodOrderDto>();
        public List<FoodOrderDto> LunchFoodOrders { get; set; } = new List<FoodOrderDto>();
        public List<FoodOrderDto> SnacksFoodOrders { get; set; } = new List<FoodOrderDto>();
        public List<FoodOrderDto> DinnerFoodOrders { get; set; } = new List<FoodOrderDto>();
        public bool? ShowAllOrder { get; set; } = false;
    }
}
