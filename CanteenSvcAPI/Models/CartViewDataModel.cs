using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class CartViewDataModel : LayoutViewDataModel
    {
        public List<CartItemDTO> BreakFastFoodOrders { get; set; } = new List<CartItemDTO>();
        public List<CartItemDTO> LunchFoodOrders { get; set; } = new List<CartItemDTO>();
        public List<CartItemDTO> SnacksFoodOrders { get; set; } = new List<CartItemDTO>();
        public List<CartItemDTO> DinnerFoodOrders { get; set; } = new List<CartItemDTO>();
        public List<CartItemDTO> OutOfStockOrders { get; set; } = new List<CartItemDTO>();
        public List<CartItemInOrder> CartItemInOrders { get; set; } = new List<CartItemInOrder>();
        public List<CartItemInOrder> MaxCartItemInOrders { get; set; } = new List<CartItemInOrder>();
    }

    public class CartItemDTO
    {
        public int Id { get; set; }
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public string FoodImageURL { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal EmployeePrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int OutDateStatus { get; set; } // 0: not deleted, 1: it will deleted
        public DateTime OrderDate { get; set; }

    }

    public class CartItemInOrder
    {
        public string ItemName { get; set; }
        public DateTime OrderDate { get; set; }
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public Food? Food { get; set; }
        public List<FoodOrder?> FoodOrders { get; set; }
    }
}
