namespace CanteenSvcAPI.Utility
{
    public class EnumNameValues
    {
    }

    public enum FoodTypeEnum
    {
        Breakfast = 1,
        Lunch = 2,
        Snacks = 3,
        QuickFood = 4,
        Dinner = 5,
    }

    public enum CartFoodOutDateEnum
    {
        InOrder = 0,
        OutOfOrder = 1,
    }
    public enum OrderCompleteStatusEnum
    {
        Pending = 0,
        Complete = 1
    }
    public enum EmployTypeEnum
    {
        Admin = 1,
        CanteenStaf = 2,
        Employee = 3,
        Committee_Members = 4,
    }
}
