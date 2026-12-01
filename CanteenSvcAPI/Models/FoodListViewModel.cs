using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class FoodListViewModel
    {
        public string SearchTerm { get; set; }
        public List<Food> Foods { get; set; }
    }
}
