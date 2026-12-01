using CanteenSvcAPI.CanteenRepository.Models;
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
    public class CartManageController : ControllerBase
    {
        private readonly CartService cartService;
        private readonly UtilityServices _utilityServices;
        private readonly FoodListingService _foodListingService;
        private readonly ILogger<CartManageController> logger;
        public CartManageController(CartService cartService, UtilityServices utilityServices, ILogger<CartManageController> logger, FoodListingService foodListingService)
        {
            this.cartService = cartService;
            this._utilityServices = utilityServices;
            this.logger = logger;
            _foodListingService = foodListingService;
        }

        [HttpGet("GetCartList")]
        public async Task<IResult> GetCartList(int userId, CancellationToken cancellationToken)
        {
            CartViewDataModel cartViewDataModel = new CartViewDataModel();
            try
            {
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId.ToString());
                await cartService.CheckOutOfOrderInCart(
                                                                UserID: sessionDataModel.UserIdOrZero,
                                                                cancellationToken: cancellationToken
                                                                );
                var breakfastCart = await cartService.getCartList((int)FoodTypeEnum.Breakfast,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var lunchCart = await cartService.getCartList((int)FoodTypeEnum.Lunch,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var snaksCart = await cartService.getCartList((int)FoodTypeEnum.Snacks,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var dinnerCart = await cartService.getCartList((int)FoodTypeEnum.Dinner,
                   sessionDataModel.UserIdOrZero,
                   cancellationToken
                   );
                var outofDateList = await cartService.getCartOutDateList(sessionDataModel.UserIdOrZero, cancellationToken);
                var existingorders = await cartService.getCartItemInOrderList(sessionDataModel.UserIdOrZero, cancellationToken);

                cartViewDataModel.BreakFastFoodOrders = breakfastCart;
                cartViewDataModel.LunchFoodOrders = lunchCart;
                cartViewDataModel.SnacksFoodOrders = snaksCart;
                cartViewDataModel.DinnerFoodOrders = dinnerCart;
                cartViewDataModel.OutOfStockOrders = outofDateList;
                cartViewDataModel.CartItemInOrders = existingorders;
                cartViewDataModel.MaxCartItemInOrders = await cartService.getMaxCartItemInOrderList(sessionDataModel.UserIdOrZero, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in CartIndex method: {Message}", ex.Message);
            }
            return Results.Ok(cartViewDataModel);
        }

        [HttpGet("GetCartDetails")]
        public async Task<IResult> GetCartDetails(int userId, CancellationToken cancellationToken)
        {
            CartViewDataModel cartViewDataModel = new CartViewDataModel();
            try
            {
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId.ToString());
                await cartService.CheckOutOfOrderInCart(
                                                                UserID: sessionDataModel.UserIdOrZero,
                                                                cancellationToken: cancellationToken
                                                                );
                var breakfastCart = await cartService.getCartList((int)FoodTypeEnum.Breakfast,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var lunchCart = await cartService.getCartList((int)FoodTypeEnum.Lunch,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var snaksCart = await cartService.getCartList((int)FoodTypeEnum.Snacks,
                    sessionDataModel.UserIdOrZero,
                    cancellationToken
                    );
                var dinnerCart = await cartService.getCartList((int)FoodTypeEnum.Dinner,
                   sessionDataModel.UserIdOrZero,
                   cancellationToken
                   );
                var outofDateList = await cartService.getCartOutDateList(sessionDataModel.UserIdOrZero, cancellationToken);
                var existingorders = await cartService.getCartItemInOrderList(sessionDataModel.UserIdOrZero, cancellationToken);

                cartViewDataModel.BreakFastFoodOrders = breakfastCart;
                cartViewDataModel.LunchFoodOrders = lunchCart;
                cartViewDataModel.SnacksFoodOrders = snaksCart;
                cartViewDataModel.DinnerFoodOrders = dinnerCart;
                cartViewDataModel.OutOfStockOrders = outofDateList;
                cartViewDataModel.CartItemInOrders = existingorders;
                cartViewDataModel.MaxCartItemInOrders = await cartService.getMaxCartItemInOrderList(sessionDataModel.UserIdOrZero, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in CartIndex method: {Message}", ex.Message);
            }
            return Results.Ok(cartViewDataModel);
        }

        // GET: api/<CartManageController>
        [HttpGet("GetCartDetailsShort")]
        public async Task<IResult> GetCartDetailsShort(int userId, CancellationToken cancellationToken)
        {
            if (userId <= 0)
            {
                return Results.BadRequest(new { error = "User Id is null." });
            }
            CartDetilaShortDTO cartDetilaShortDTO = new CartDetilaShortDTO();

            try
            {
                cartDetilaShortDTO = await _foodListingService.GetCartItemCount(userId, cancellationToken);
            }
            catch (Exception ex)
            {
                return Results.BadRequest();
            }
            return Results.Ok(cartDetilaShortDTO);
        }
        [HttpGet("AddToCart")]
        public async Task<IResult> AddToCart(string userId, int foodId, int foodType, string userSelectedDayFull, CancellationToken cancellationToken)
        {
            try
            {
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId, userSelectedDayFull);
                if (foodId <= 0)
                {
                    return Results.Ok(new { error = "Food ID is required." });
                }
                if (sessionDataModel.UserSelectedDay == null)
                {
                    return Results.Ok(new { error = "User selected day is not set." });
                }
                if (String.IsNullOrEmpty(userId))
                {
                    return Results.Ok(new { error = "User Id is null." });
                }
                int foodIdInt = foodId;
                FoodTypeEnum foodTypeEnum = (FoodTypeEnum)foodType;
                var isFoodAvailableForBook = await cartService.ValidateFoodForSelectedDate(foodType: foodTypeEnum, foodIdInt, sessionDataModel, cancellationToken: cancellationToken);
                if (!isFoodAvailableForBook)
                {
                    return Results.Ok(new { error = "Food is not available for the selected date." });
                }
                else
                {
                    var maxcartItems = await cartService.getMaxCartItemInOrderList(sessionDataModel.UserIdOrZero, sessionDataModel.UserSelectedDateOrNow, cancellationToken, foodIdInt);
                    if (maxcartItems.Count > 0)
                    {
                        return Results.Ok(new { error = $"Item {maxcartItems.FirstOrDefault()?.ItemName} has reached the maximum quantity allowed." });
                    }
                    else
                    {
                        var orderResult = await cartService.AddToCart(
                          foodTypeEnum: foodTypeEnum,
                          sessionData: sessionDataModel,
                            foodOrdersId: foodIdInt.ToString(),
                            cancellationToken: cancellationToken
                          );
                        return orderResult;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in AddBreakFastFoodOrder method: " + ex.Message);
            }
            return Results.Ok(new { error = "Some Error found." });
        }
        [HttpGet("RemoveFromCart")]
        public async Task<IResult> RemoveFromCart(string userId, int? cartId, int? foodId, int foodTypeId, string? userSelectedDayFull, CancellationToken cancellationToken)
        {//string userId, int foodId, string userSelectedDayFull,
            try
            {
                if (string.IsNullOrEmpty(userId))
                {
                    return Results.Ok(new { error = "Food ID or user ID is required." });
                }

                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId, userSelectedDayFull);
                var result = await cartService.RemoveFromCart(
                                            sessionData: sessionDataModel,
                                            cartId: cartId,
                                            foodID: foodId,
                                            foodTypeId: foodTypeId,
                                            cancellationToken: cancellationToken
                      );
                return result;
                //if ((orderType) > 0)
                //{
                //    await cartService.ClearCart(sessionData: sessionDataModel, cartId: cartId, cancellationToken: cancellationToken, foodTypeEnum: orderType);
                //}
                //else
                //{
                //    await cartService.ClearCart(sessionData: sessionDataModel, cartId: cartId, cancellationToken: cancellationToken,);
                //}
                return Results.Ok("");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in AddBreakFastFoodOrder method: " + ex.Message);
            }
            return Results.Ok(new { error = "Some Error found." });

        }


        [HttpGet("IncreaseQuantityCartByCartId")]
        public async Task<IResult> IncreaseQuantityCartByCartId(string userId, int cartId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId) && cartId <= 0)
                {
                    return Results.Ok(new { error = "Food ID or user ID is required." });
                }
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId);
                await cartService.IncreaseQuantityFromCartByCartId(
                                            userID: sessionDataModel.UserIdOrZero,
                                            cartId: cartId,
                                            cancellationToken: CancellationToken.None
                      );
                return Results.Ok(new { message = "Increase Quantity cart success" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in AddBreakFastFoodOrder method: " + ex.Message);
            }
            return Results.Ok(new { error = "Some Error found." });
        }
        [HttpGet("DecreesFromCartByCartId")]
        public async Task<IResult> DecreesFromCartByCartId(string userId, int cartId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId) && cartId <= 0)
                {
                    return Results.Ok(new { error = "Food ID or user ID is required." });
                }
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId);
                await cartService.ReduceQuantityFromCartByCartId(
                                            userID: sessionDataModel.UserIdOrZero,
                                            cartId: cartId,
                                            cancellationToken: CancellationToken.None
                      );
                return Results.Ok(new { message = "Decrees from cart success" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in AddBreakFastFoodOrder method: " + ex.Message);
            }
            return Results.Ok(new { error = "Some Error found." });
        }
        [HttpGet("RemoveFromCartById")]
        public async Task<IResult> RemoveFromCartById(string userId, int cartId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId) && cartId <= 0)
                {
                    return Results.Ok(new { error = "Food ID or user ID is required." });
                }
                SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userId);
                await cartService.RemoveFromCartByCartId(
                                            userID: sessionDataModel.UserIdOrZero,
                                            cartId: cartId,
                                            cancellationToken: CancellationToken.None
                      );
                return Results.Ok(new { message = "Remove from cart success" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in AddBreakFastFoodOrder method: " + ex.Message);
            }
            return Results.Ok(new { error = "Some Error found." });
        }

        [HttpGet("PlaceOrder")]
        public async Task<IResult> PlaceOrder(string userID, CancellationToken cancellationToken)//IFormCollection formcollect,
        {
            SessionDataModel sessionDataModel = _utilityServices.GetSessionDataModel(userID);
            try
            {
                await cartService.CheckOutOfOrderInCart(
                                                                UserID: sessionDataModel.UserIdOrZero,
                                                                cancellationToken: cancellationToken
                                                                );
                cartService.PlaceOrder(sessionData: sessionDataModel, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in PlaceOrder method: {Message}", ex.Message);
            }
            return Results.Ok(); //this.RedirectToAction("CartIndex");
        }
    }
}
