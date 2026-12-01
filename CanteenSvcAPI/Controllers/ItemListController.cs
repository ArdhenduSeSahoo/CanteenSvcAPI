using CanteenSvcAPI.Models;
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Services;
using CanteenSvcAPI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CanteenSvcAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "3")]
    public class ItemListController : ControllerBase
    {
        private readonly FoodListingService foodListingService;
        private readonly CartService cartService;
        private readonly UtilityServices utilityServices;
        private readonly ILogger<ItemListController> logger;

        public ItemListController(FoodListingService foodListingService, CartService cartService, UtilityServices utilityServices, ILogger<ItemListController> logger)
        {
            this.foodListingService = foodListingService;
            this.cartService = cartService;
            this.utilityServices = utilityServices;
            this.logger = logger;
        }

        // GET api/<ItemListController>/5
        [HttpGet]
        public async Task<IActionResult> Get(string UserId, int FoodType, string? UserSelectedDayFull, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(UserId) || FoodType < 1)
            {
                return BadRequest("UserSelectedDayFull cannot be null or empty.");
            }

            ItemListDetailsDTO itemListDetailsDTO = new ItemListDetailsDTO();
            itemListDetailsDTO.totalCountForSelectedDay = 0;
            itemListDetailsDTO.foods = new List<FoodDTO>();
            itemListDetailsDTO.CartItemCount = 0;
            itemListDetailsDTO.showAddBtn = false;
            try
            {
                FoodTypeEnum foodType = FoodTypeEnum.Breakfast;
                int FoodDisableTime = CustomDataConstants.BreakfastTimeHour;
                switch (FoodType)
                {
                    case 1:
                        foodType = FoodTypeEnum.Breakfast; FoodDisableTime = CustomDataConstants.BreakfastTimeHour; break;
                    case 2:
                        foodType = FoodTypeEnum.Lunch; FoodDisableTime = CustomDataConstants.LunchTimeHour; break;
                    case 3:
                        foodType = FoodTypeEnum.Snacks; FoodDisableTime = CustomDataConstants.SnacksTimeHour; break;
                    case 4:
                        foodType = FoodTypeEnum.QuickFood; FoodDisableTime = CustomDataConstants.DinnerTimeHour; break;
                    case 5:
                        foodType = FoodTypeEnum.Dinner; FoodDisableTime = CustomDataConstants.DinnerTimeHour; break;
                    default:
                        foodType = FoodTypeEnum.Breakfast;
                        break;
                }
                List<DaysOfWeekModel> daysOfWeek = utilityServices.GetDaysOfWeek(hourBeforeDisable: FoodDisableTime);
                if (string.IsNullOrEmpty(UserSelectedDayFull))
                {
                    var firstActiveDay = utilityServices.getFirstActiveDate(daysOfWeek);
                    UserSelectedDayFull = firstActiveDay?.DateFull;
                }
                SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(UserId: UserId, UserSelectedDayFull: UserSelectedDayFull);

                // quick food will always hide add button as it is not needed to add quick food in cart, it will directly place order without adding in cart and also it is available for all days and time so no need to check active day for quick food
                if (foodType != FoodTypeEnum.QuickFood)
                {
                    var selectedDate = daysOfWeek.Where(d => d.DateShort == sessionDataModel.UserSelectedDay).FirstOrDefault();
                    if (selectedDate != null)
                    {
                        itemListDetailsDTO.showAddBtn = selectedDate.IsActiveDay;
                    }
                }




                await cartService.CheckOutOfOrderInCart(
                                                                    UserID: sessionDataModel.UserIdOrZero,
                                                                    cancellationToken: cancellationToken
                                                                    );

                //var foodOrderByUser = await foodListingService.GetCartFoodOrdersByUser(
                //                                                    sessionDataModel.UserIdOrZero,
                //                                                    FoodType,
                //                                                    sessionDataModel.UserSelectedDateOrNow,
                //                                                    cancellationToken
                //                                                    );

                var foodDetailsAll = await foodListingService.GetAllFoodList(
                                                                    foodType: foodType,
                                                                    cancellationToken: cancellationToken,
                                                                    userSelected_dateTime: sessionDataModel.UserSelectedDateOrNow,
                                                                    UserID: sessionDataModel.UserIdOrZero
                                                                    );

                //if (FoodDisableTime >= DateTime.Now.Hour)
                //{
                //    breakFastPageDataModel.showAddBtn = true;
                //}
                //var cartItemCount = await foodListingService.GetCartItemCount(
                //                                                    sessionDataModel.UserIdOrZero,
                //                                                    cancellationToken
                //                                                    );
                itemListDetailsDTO.totalCountForSelectedDay = foodDetailsAll.Sum(fo => fo.FoodCountInCart);
                itemListDetailsDTO.foods = foodDetailsAll;
                itemListDetailsDTO.CartItemCount = 0; //cartItemCount.TotalCartCount;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in BreakFastItemsController Index method: {Message}", ex.Message);
                return StatusCode(500, "An error occurred while processing your request.");
            }

            return Ok(itemListDetailsDTO);
        }

        // POST api/<ItemListController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<ItemListController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<ItemListController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}

        [HttpGet("GetDashboardData")]
        public async Task<IActionResult> GetDashboardData(int userId, CancellationToken cancellationToken)
        {
            EmployeeDashboardViewDataModel employeeDashboardViewDataModel = new EmployeeDashboardViewDataModel();

            try
            {
                SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(userId.ToString());
                var breakfastFoods = await foodListingService.GetTodayFoodNames((int)FoodTypeEnum.Breakfast, cancellationToken);
                var lunchFoods = await foodListingService.GetTodayFoodNames((int)FoodTypeEnum.Lunch, cancellationToken);
                var snacksFoods = await foodListingService.GetTodayFoodNames((int)FoodTypeEnum.Snacks, cancellationToken);
                var dinnerFoods = await foodListingService.GetTodayFoodNames((int)FoodTypeEnum.Dinner, cancellationToken);
                var myorderBreakfast = await foodListingService.GetMyOrderTodayFoodNames((int)FoodTypeEnum.Breakfast, sessionDataModel.UserIdOrZero, cancellationToken);
                var myorderLunch = await foodListingService.GetMyOrderTodayFoodNames((int)FoodTypeEnum.Lunch, sessionDataModel.UserIdOrZero, cancellationToken);
                var myorderSnacks = await foodListingService.GetMyOrderTodayFoodNames((int)FoodTypeEnum.Snacks, sessionDataModel.UserIdOrZero, cancellationToken);
                var myorderDinner = await foodListingService.GetMyOrderTodayFoodNames((int)FoodTypeEnum.Dinner, sessionDataModel.UserIdOrZero, cancellationToken);


                //employeeDashboardViewDataModel.UserName = sessionDataModel.UserName;
                //employeeDashboardViewDataModel.UserId = sessionDataModel.UserId;
                //employeeDashboardViewDataModel.CartItemCount = await foodListingService.GetCartItemCount(sessionDataModel.UserIdOrZero, cancellationToken);
                var quote = await foodListingService.GetQuoteOfDay(cancellationToken);
                employeeDashboardViewDataModel.Quote = quote?.QuoteText ?? "";
                employeeDashboardViewDataModel.QuoteAuthor = quote?.Author ?? "";
                employeeDashboardViewDataModel.BreakfastFoods = breakfastFoods;
                employeeDashboardViewDataModel.LunchFoods = lunchFoods;
                employeeDashboardViewDataModel.SnacksFoods = snacksFoods;//snacksFoods
                employeeDashboardViewDataModel.DinnerFoods = dinnerFoods;

                employeeDashboardViewDataModel.MyOrderBreakfastFoods = myorderBreakfast;//
                employeeDashboardViewDataModel.MyOrderLunchFoods = myorderLunch;
                employeeDashboardViewDataModel.MyOrderSnacksFoods = myorderSnacks;
                employeeDashboardViewDataModel.MyOrderDinnerFoods = myorderDinner;

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "DashboardControler Index " + ex.Message);
            }

            return Ok(employeeDashboardViewDataModel);
        }

        [HttpPost("SubmitFeedBack")]
        public async Task<IActionResult> SubmitFeedBack(FeedbackSubmitDTO feedbackSubmitDTO)
        {
            try
            {
                SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(feedbackSubmitDTO.EmpId);
                //if (!string.IsNullOrEmpty(feedbackSubmitDTO.Feedback))
                {
                    await foodListingService.SubmitEmployeeFeedbacks(sessionDataModel.UserIdOrZero, feedbackSubmitDTO.Feedback, feedbackSubmitDTO.EmpName);
                    return Ok("Thank you for your feedback!");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
            //if (ModelState.IsValid)
            //{
            //    string userIdStr = HttpContext.Session.GetString(SessionConstants.UserId);

            //    if (!string.IsNullOrEmpty(userIdStr) && int.TryParse(userIdStr, out int userId))
            //    {
            //        model.EmployID = userIdStr;



            //        TempData["SuccessMessage"] = "Thank you for your feedback!";
            //        return RedirectToAction("Submit");
            //    }
            //    else
            //    {

            //        TempData["ErrorMessage"] = "User session has expired. Please log in again.";
            //        return RedirectToAction("Login", "Account"); // or wherever appropriate
            //    }
            //}
            return Ok();
        }

    }
}
