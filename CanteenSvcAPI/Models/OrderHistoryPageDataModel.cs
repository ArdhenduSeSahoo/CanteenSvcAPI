using CanteenSvcAPI.CanteenRepository.Models;
using CanteenSvcAPI.Models.DTO;

namespace CanteenSvcAPI.Models
{
    public class OrderHistoryPageDataModel : LayoutViewDataModel
    {
        public List<FoodOrderDto> AllFoodOrders { get; set; }
        public List<FoodOrderDto> BreakFastFoodOrders { get; set; }
        public List<FoodOrderDto> LunchFoodOrders { get; set; }
        public List<FoodOrderDto> SnaksFoodOrders { get; set; }
        public List<FoodOrderDto> DinnerFoodOrders { get; set; }
    }
}
