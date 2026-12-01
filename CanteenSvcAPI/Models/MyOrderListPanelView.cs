
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Utility;

namespace CanteenSvcAPI.Models
{
    public class MyOrderListPanelViewModel
    {
        public string PanelTitle { get; set; }
        public List<FoodOrderDto> FoodOrders { get; set; }
        //public List<EmployeeOrderDetail> FoodOrders { get; set; }
        public FoodTypeEnum FoodType { get; set; }
        public bool ShowAllOrder { get; set; }
    }
}
