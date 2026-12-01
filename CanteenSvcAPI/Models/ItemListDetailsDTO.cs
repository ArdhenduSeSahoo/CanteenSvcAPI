namespace CanteenSvcAPI.Models
{
    public class ItemListDetailsDTO
    {
        public int totalCountForSelectedDay { get; set; }
        public List<FoodDTO> foods { get; set; } = new List<FoodDTO>();
        public bool showAddBtn { get; set; } = false;
        public int CartItemCount { get; set; } = 0;

    }
}
