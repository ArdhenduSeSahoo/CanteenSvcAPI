using CanteenSvcAPI.CanteenRepository.Models;

namespace CanteenSvcAPI.Models
{
    public class CartItemListPanelViewDataModel
    {
        public string panelTitle { get; set; } = "";
        public List<EmployeeCart> employeeCarts { get; set; }
    }
}
