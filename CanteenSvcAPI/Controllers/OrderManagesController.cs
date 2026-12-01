using CanteenSvcAPI.Models;
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Services;
using CanteenSvcAPI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace CanteenSvcAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "3")]
    public class OrderManagesController : ControllerBase
    {
        private readonly UtilityServices utilityServices;
        private readonly FoodListingService foodListingService;
        private readonly OrderingService orderingService;
        private readonly ILogger<OrderManagesController> logger;
        private readonly OrderDataCaching orderDataCaching;

        public OrderManagesController(UtilityServices utilityServices, FoodListingService foodListingService, OrderingService orderingService, ILogger<OrderManagesController> logger, OrderDataCaching orderDataCaching)
        {
            this.utilityServices = utilityServices;
            this.foodListingService = foodListingService;
            this.orderingService = orderingService;
            this.logger = logger;
            this.orderDataCaching = orderDataCaching;
        }
        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders(string userId, CancellationToken cancellationToken, bool? ShowAllOrder = null)
        {
            MyOrderViewDataModel myOrderViewDataModel = new MyOrderViewDataModel();
            //myOrderViewDataModel.ShowAllOrder = ShowAllOrder;
            try
            {

                SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(UserId: userId);
                //DateTime snacks_dateTime = DateTime.Now.Date;

                List<FoodOrderDto> _snacksorders = new List<FoodOrderDto>();
                List<FoodOrderDto> _dinnerorders = new List<FoodOrderDto>();
                List<FoodOrderDto> _lunchorders = new List<FoodOrderDto>();
                List<FoodOrderDto> _breakfastorders = new List<FoodOrderDto>();
                bool cameFromOtherPage = false;
                if (ShowAllOrder == null)
                {
                    ShowAllOrder = false;
                    cameFromOtherPage = true;
                }

                if (ShowAllOrder ?? false)
                {
                    _snacksorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Snacks,
                                                                cancellationToken
                                                                );
                }
                else
                {

                    _snacksorders = await foodListingService.GetFoodOrdersToday(sessionDataModel.UserIdOrZero,
                                                                    FoodTypeEnum.Snacks,
                                                                    cancellationToken
                                                                    );

                }

                //////////////////////////////////////////////////////////////

                if (ShowAllOrder ?? false)
                {
                    _lunchorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Lunch,
                                                                cancellationToken
                                                                );
                }
                else
                {

                    _lunchorders = await foodListingService.GetFoodOrdersToday(sessionDataModel.UserIdOrZero,
                                                                    FoodTypeEnum.Lunch,
                                                                    cancellationToken
                                                                    );
                }

                ////////////////////////////////////////////////////////////
                if (ShowAllOrder ?? false)
                {
                    _breakfastorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Breakfast,
                                                                cancellationToken
                                                                );
                }
                else
                {

                    _breakfastorders = await foodListingService.GetFoodOrdersToday(sessionDataModel.UserIdOrZero,
                                                                    FoodTypeEnum.Breakfast,
                                                                    cancellationToken
                                                                    );
                }
                ////////////////////////////////////////////////////////////
                if (ShowAllOrder ?? false)
                {
                    _dinnerorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Dinner,
                                                                cancellationToken
                                                                );
                }
                else
                {

                    _dinnerorders = await foodListingService.GetFoodOrdersToday(sessionDataModel.UserIdOrZero,
                                                                    FoodTypeEnum.Dinner,
                                                                    cancellationToken
                                                                    );
                }
                //if today order are not available then get all orders
                if ((_snacksorders.Count == 0 && _breakfastorders.Count == 0 && _lunchorders.Count == 0) && cameFromOtherPage)
                {
                    _snacksorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                    FoodTypeEnum.Snacks,
                                                                    cancellationToken
                                                                    );
                    _lunchorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Lunch,
                                                                cancellationToken
                                                                );
                    _breakfastorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Breakfast,
                                                                cancellationToken
                                                                );
                    _dinnerorders = await foodListingService.GetFoodOrdersAll(sessionDataModel.UserIdOrZero,
                                                                FoodTypeEnum.Dinner,
                                                                cancellationToken
                                                                );
                    ShowAllOrder = true;
                }
                myOrderViewDataModel.ShowAllOrder = ShowAllOrder;
                myOrderViewDataModel.BreakFastFoodOrders = _breakfastorders;
                myOrderViewDataModel.SnacksFoodOrders = _snacksorders;
                myOrderViewDataModel.LunchFoodOrders = _lunchorders;
                myOrderViewDataModel.DinnerFoodOrders = _dinnerorders;
                //myOrderViewDataModel.CartItemCount = await foodListingService.GetCartItemCount(
                //                                           utilityServices.getSessionUserId(HttpContext.Session) ?? 0,
                //                                           cancellationToken
                //                                           );

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return Ok(myOrderViewDataModel);
        }
        [HttpGet("CancelOrder")]
        public async Task<IResult> cancelOrder(string userId, string OrderId, CancellationToken cancellationToken)
        {
            //var req = await HttpContext.Request.Bod();
            var result = new { isDeleted = "no" };
            try
            {
                SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(UserId: userId);
                await orderingService.RemoveFoodOrder(
                   OrderId,
                   sessionDataModel,
                   cancellationToken
                   );
                orderDataCaching.OrderCacheDataDictionary.TryRemove(OrderId, out _);
                result = new { isDeleted = "ok" };
            }
            catch (Exception ex)
            {
                result = new { isDeleted = "no" };
            }
            return Results.Ok(result);
        }

        [HttpGet("GetOrderHistory")]
        public async Task<IResult> GetOrderHistory(string userId, CancellationToken cancellationToken)
        {
            SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(UserId: userId);
            OrderHistoryPageDataModel myOrderViewDataModel = new OrderHistoryPageDataModel();
            myOrderViewDataModel.BreakFastFoodOrders = new List<FoodOrderDto>();
            myOrderViewDataModel.LunchFoodOrders = new List<FoodOrderDto>();
            myOrderViewDataModel.SnaksFoodOrders = new List<FoodOrderDto>();
            myOrderViewDataModel.DinnerFoodOrders = new List<FoodOrderDto>();
            try
            {

                //myOrderViewDataModel.SnaksFoodOrders = await orderingService.getOrderHistoryList((int)FoodTypeEnum.Snacks,
                //    sessionDataModel.UserIdOrZero
                //    );
                //////////////////////////////////////////////////////////////

                //myOrderViewDataModel.LunchFoodOrders = await orderingService.getOrderHistoryList((int)FoodTypeEnum.Lunch,
                //    sessionDataModel.UserIdOrZero
                //    );
                //////////////////////////////////////////////////////////////

                //myOrderViewDataModel.BreakFastFoodOrders = await orderingService.getOrderHistoryList((int)FoodTypeEnum.Breakfast,
                //    sessionDataModel.UserIdOrZero
                //    );
                //////////////////////////////////////////////////////////////

                //myOrderViewDataModel.DinnerFoodOrders = await orderingService.getOrderHistoryList((int)FoodTypeEnum.Dinner,
                //    sessionDataModel.UserIdOrZero
                //    );
                myOrderViewDataModel.AllFoodOrders = await orderingService.getOrderHistoryList(
                    sessionDataModel.UserIdOrZero
                    );
                //but it will give all food not just snacks
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "orderHistoryControler");
            }
            return Results.Ok(myOrderViewDataModel);
        }

        [HttpGet("addReview")]
        public async Task<IActionResult> addReview(int rating, string? review, string orderId, int userId)
        {

            try
            {
                if (rating > 0 || !string.IsNullOrEmpty(orderId))
                {
                    SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(UserId: userId.ToString());
                    await orderingService.addReview(sessionDataModel, (orderId), rating, review);
                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "orderHistoryControler add review");
            }
            return Ok("Thank you for your feedback!");
        }

    }
}
