namespace CanteenSvcAPI.Models.DTO
{
    public class CartDetilaShortDTO
    {
        public int TotalCartCount { get; set; } = 0;
        public List<string> FoodNames { get; set; } = new List<string>();
    }
}
