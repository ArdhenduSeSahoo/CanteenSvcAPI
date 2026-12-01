using CanteenSvcAPI.CanteenRepository.Models;
using System.ComponentModel.DataAnnotations;

namespace CanteenSvcAPI.Models
{
    public class FoodDetails
    {
        public FoodDTO Food { get; set; } = new FoodDTO();
        //public int FoodCountInCart { get; set; }
    }

    public class FoodDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal EmployeePrice { get; set; }
        public decimal SubsidyPrice { get; set; }
        public int FoodTypeId { get; set; }
        public FoodType FoodType { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string? ImageUrl { get; set; }
        public double Rating { get; set; }
        public int? UserRateGiven { get; set; }
        public bool? IsVegFood { get; set; }
        public int FoodCountInCart { get; set; }
        public int FoodInCartID { get; set; }
    }
}
