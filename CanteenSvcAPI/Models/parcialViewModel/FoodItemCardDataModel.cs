using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models.parcialViewModel
{
    public class FoodItemCardDataModel
    {
        public FoodDetails Food { get; set; }
        public bool ShowAddToCartButton { get; set; } = true;
    }
}
