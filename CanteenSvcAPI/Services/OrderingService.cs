using CanteenSvcAPI.CanteenRepository.Contexts;
using CanteenSvcAPI.CanteenRepository.Models;
using CanteenSvcAPI.Models;
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Utility;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace CanteenSvcAPI.Services
{
    public class OrderingService
    {
        private readonly CanteenManageDBContext canteenManageContext;
        private readonly FoodListingService foodListingService;
        private readonly UtilityServices utilityServices;
        public OrderingService(CanteenManageDBContext canteenManageContext, FoodListingService foodListingService, UtilityServices utilityServices)
        {
            this.canteenManageContext = canteenManageContext;
            this.foodListingService = foodListingService;
            this.utilityServices = utilityServices;
        }

        public async Task RemoveFoodOrder(string foodOrderID, SessionDataModel sessionData, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(foodOrderID) && sessionData != null)
            {
                //var foodID = int.Parse(foodId);
                using var transaction = await canteenManageContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {


                    var foodOrder = await canteenManageContext.FoodOrders
                            .Include(fo => fo.Food)
                            .Where(fo => fo.OrderID == foodOrderID &&
                            fo.EmployeeId == sessionData.UserIdOrZero
                            //&& fo.Id == foodID
                            && !fo.IsCanceled
                            ).FirstOrDefaultAsync(cancellationToken);
                    if (foodOrder != null)
                    {

                        //if (foodOrder.Quantity > 1)
                        //{
                        //    foodOrder.Quantity -= 1;
                        //    foodOrder.TotalPrice = foodOrder.Quantity*foodOrder.Food.Price;
                        //    //foodOrder.TotalPrice = totalPrice;
                        //    foodOrder.TotalEmployeePrice = FoodDetails_Uncancled.Sum(fd => fd.TotalEmployeePrice);
                        //    foodOrder.TotalSubsidyPrice = FoodDetails_Uncancled.Sum(fd => fd.TotalSubsidyPrice);
                        //    foodOrder.Quantity = FoodDetails_Uncancled.Sum(fd => fd.Quantity);
                        //    foodOrder.OrderUpdateDate = DateTime.Now;
                        //    canteenManageContext.FoodOrders.Update(foodOrder);
                        //    await canteenManageContext.SaveChangesAsync();
                        //}
                        //else
                        {
                            //foodOrder.TotalPrice = 0;
                            //foodOrder.TotalEmployeePrice = 0;
                            //foodOrder.TotalSubsidyPrice = 0;
                            //foodOrder.Quantity = 0;
                            //foodOrder.IsCanceled = true;
                            //foodOrder.CanceledAt = DateTime.Now;
                            //canteenManageContext.FoodOrders.Update(foodOrder);
                            await canteenManageContext.FoodOrders
                                .Where(f => f.OrderID == foodOrderID
                                && f.EmployeeId == sessionData.UserIdOrZero
                                )
                                .ExecuteUpdateAsync(
                                x => x.SetProperty(f => f.IsCanceled, true)
                                      .SetProperty(f => f.CanceledAt, DateTime.Now)

                            );
                            await canteenManageContext.SaveChangesAsync();
                        }
                        await transaction.CommitAsync();
                    }
                    else
                    {
                        //await transaction.RollbackAsync();
                        throw new Exception("Order not found");
                    }
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                throw new Exception("Values are null");
            }
        }


        public async Task<List<FoodOrderDto>> getOrderHistoryList(int? employeId)//int foodTypeId,
        {
            var orderList = await canteenManageContext.FoodOrders
                    .Include(f => f.Food)
                    .AsNoTracking()
                    .Where(
                    fo => //fo.Food.FoodTypeId == foodTypeId
                    //&&
                    fo.EmployeeId == employeId
                    && fo.OrderDateCustom.Date > DateTime.Now.AddDays(-30).Date && fo.OrderDateCustom.Date < DateTime.Now.Date
                    && fo.IsCanceled == false
                    //&& daysOfWeek_for_snaks.Select(s => s.DateTime.Date).Contains(fo.OrderDate.Date)
                    )
                    .Select(fo => new FoodOrderDto()
                    {
                        OrderID = fo.OrderID,
                        FoodId = fo.FoodId,
                        FoodName = fo.FoodName,
                        OrderDate = fo.OrderDate,
                        OrderDateCustom = fo.OrderDateCustom,
                        IsCanceled = fo.IsCanceled,
                        IsCompleted = fo.IsCompleted,
                        Quantity = fo.Quantity,
                        TotalEmployeePrice = fo.TotalEmployeePrice,
                        Rating = fo.Rating,
                        Review = fo.Review,
                        ImageName = fo.Food.ImageUrl ?? "",
                        FoodType = fo.Food.FoodTypeId,
                    })
                    .OrderByDescending(fo => fo.OrderDateCustom.Date)
                    .ToListAsync();
            return orderList;
        }

        public async Task<(List<FoodFeedbackDTO>, int)> GetFeedbackList(CancellationToken cancellationToken, int page, int pagesize)
        {
            var feedbacklist = await canteenManageContext.FoodOrders
                .Include(f => f.Food)
                .Include(f => f.Employee)
                .AsNoTracking()
                .Where(x => x.Review != "")
                .OrderByDescending(x => x.RatingCreatedAt)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .Select(fo => new FoodFeedbackDTO()
                {
                    FoodName = fo.FoodName,
                    Feedback = fo.Review,
                    OrderId = fo.OrderID,
                    EmployeeName = fo.Employee.Name,
                    EmployeeId = fo.Employee.EmployeeID,
                    FeedbackDate = fo.OrderDateCustom
                })
                .ToListAsync(cancellationToken);

            var totalcount = await canteenManageContext.FoodOrders
                .AsNoTracking()
                .Where(x => x.Review != "")
                .CountAsync(cancellationToken);
            return (feedbacklist, totalcount);
        }
        //public async Task<FoodOrder> GetByIdFeedback(int FoodOrderId, string ActionTaken, CancellationToken cancellationToken)
        //{
        //    var order = await canteenManageContext.FoodOrders.FindAsync(FoodOrderId);
        //    if (order != null && !string.IsNullOrWhiteSpace(ActionTaken))
        //    {
        //        order.ActionTaken = ActionTaken;
        //        await canteenManageContext.SaveChangesAsync(cancellationToken);
        //    }
        //    return order;
        //}
        public async Task<FoodOrder?> GetByIdFeedback(int FoodOrderId, string? ActionTaken, CancellationToken cancellationToken)
        {
            if (FoodOrderId <= 0)
            {
                return null;
            }

            var order = await canteenManageContext.FoodOrders.FindAsync(FoodOrderId);

            if (order == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(ActionTaken))
            {
                order.ActionTaken = ActionTaken;
                await canteenManageContext.SaveChangesAsync(cancellationToken);
            }

            return order;
        }
        public async Task addReview(SessionDataModel sessionData, string orderID, int rating, string? review)
        {
            if (sessionData.UserIdOrZero == 0)
            {
                return;
            }
            var foodOrder = await canteenManageContext.FoodOrders
                .Include(review => review.Food)
                .Where(fo => fo.OrderID == orderID && fo.EmployeeId == sessionData.UserIdOrZero)
                .FirstOrDefaultAsync();
            if (foodOrder != null)
            {
                var foodid = foodOrder?.FoodId;
                var foodReviewDetails = await canteenManageContext.FoodReviewDetails
                    .Where(fo => fo.FoodId == foodid)
                    .FirstOrDefaultAsync();
                if (foodReviewDetails == null)
                {
                    foodReviewDetails = new FoodReviewDetails()
                    {
                        FoodId = foodOrder?.FoodId,
                        TotalRating = rating,
                        TotalUserCount = 1
                    };
                    canteenManageContext.FoodReviewDetails.Add(foodReviewDetails);
                }
                else
                {
                    foodReviewDetails.TotalRating += Convert.ToInt32(rating);
                    foodReviewDetails.TotalUserCount += 1;
                    canteenManageContext.FoodReviewDetails.Update(foodReviewDetails);
                }
                foodOrder.Rating = rating;
                var substringEnd = review?.Length > 100 ? 100 : review?.Length ?? 0;
                foodOrder.Review = string.IsNullOrWhiteSpace(review) ? "" : review.Substring(0, substringEnd);
                foodOrder.RatingCreatedAt = DateTime.Now;
                foodOrder.Food.Rating = (foodReviewDetails.TotalRating / foodReviewDetails.TotalUserCount);
                foodOrder.Food.UserRateGiven = foodReviewDetails.TotalUserCount;
                canteenManageContext.FoodOrders.Update(foodOrder);
                await canteenManageContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Food>> GetAllFoodList(string searchTerm, CancellationToken cancellationToken)
        {
            var foodList = await canteenManageContext.Foods
                .Include(f => f.FoodType)
                .Include(f => f.FoodAvailabilityDays)
                .Where(f => f.Name.Contains(searchTerm))
                .Select(f => new Food
                {
                    Id = f.Id,
                    Name = f.Name,
                    Description = f.Description,
                    Price = f.Price,
                    EmployeePrice = f.EmployeePrice,
                    SubsidyPrice = f.SubsidyPrice,
                    FoodTypeId = f.FoodTypeId,
                    FoodType = new FoodType() { Id = f.FoodType.Id, Name = f.FoodType.Name },
                    IsAvailable = f.IsAvailable,
                    ImageUrl = f.ImageUrl,
                    Rating = f.Rating,
                    UserRateGiven = f.UserRateGiven,
                    IsVegFood = f.IsVegFood,
                    FoodAvailabilityDays = f.FoodAvailabilityDays.Select(fa => new FoodAvailabilityDay() { Id = fa.Id, DayOfWeek = fa.DayOfWeek, FoodId = fa.FoodId, WeekOfMonth = fa.WeekOfMonth }).ToImmutableList()


                })
                .ToListAsync(cancellationToken);
            return foodList;
        }

        public async Task DeleteFoodById(string foodId, CancellationToken cancellationToken)
        {
            try
            {
                if (!string.IsNullOrEmpty(foodId))
                {
                    var foodtodelete = await canteenManageContext.Foods.Where(fo => fo.Id == int.Parse(foodId)).FirstOrDefaultAsync(cancellationToken);
                    if (foodtodelete != null)
                    {
                        try
                        {
                            string filePath = Path.Combine(ProjectFilePathConstants.getImagePath(), foodtodelete.ImageUrl);
                            if (System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                            }
                        }
                        catch (Exception ex)
                        {
                            //logger.LogError("DeleteFood--" + ex);
                        }
                        canteenManageContext.Foods.Remove(foodtodelete);
                        await canteenManageContext.SaveChangesAsync(cancellationToken);

                    }

                }

            }
            catch (Exception ex)
            {
                //logger.LogError(ex, "Error deleting food item with ID: {FoodId}", foodId);
            }
        }

        public async Task<FoodFormDataModel> GetFoodFormModelById(string foodId, CancellationToken cancellationToken)
        {
            FoodFormDataModel? food = new FoodFormDataModel();

            if (!string.IsNullOrEmpty(foodId))
            {
                try
                {
                    food = await canteenManageContext.Foods
                    .Include(f => f.FoodType)
                    .Include(f => f.FoodAvailabilityDays)
                    .Select(f => new FoodFormDataModel()
                    {
                        Id = f.Id,
                        Name = f.Name,
                        Description = f.Description,
                        EmployeePrice = f.EmployeePrice,
                        SubsidyPrice = f.SubsidyPrice,
                        FoodTypeId = f.FoodTypeId,
                        FoodType = f.FoodType,
                        IsAvailable = f.IsAvailable,
                        ImageUrl = f.ImageUrl,
                        Rating = f.Rating,
                        IsVegFood = f.IsVegFood ?? false,

                        MonDay = f.FoodAvailabilityDays.Where(fa => fa.DayOfWeek == 1).Count() >= 1,
                        TuesDay = f.FoodAvailabilityDays.Where(fa => fa.DayOfWeek == 2).Count() >= 1,
                        WednesDay = f.FoodAvailabilityDays.Where(fa => fa.DayOfWeek == 3).Count() >= 1,
                        ThusDay = f.FoodAvailabilityDays.Where(fa => fa.DayOfWeek == 4).Count() >= 1,
                        FriDay = f.FoodAvailabilityDays.Where(fa => fa.DayOfWeek == 5).Count() >= 1,

                        WeekOneAndFive = f.FoodAvailabilityDays.Where(fa => fa.WeekOfMonth == 1 || fa.WeekOfMonth == 5).Count() >= 1,
                        WeekTwo = f.FoodAvailabilityDays.Where(fa => fa.WeekOfMonth == 2).Count() >= 1,
                        WeekThree = f.FoodAvailabilityDays.Where(fa => fa.WeekOfMonth == 3).Count() >= 1,
                        WeekFour = f.FoodAvailabilityDays.Where(fa => fa.WeekOfMonth == 4).Count() >= 1

                    })
                    .FirstOrDefaultAsync(f => f.Id == int.Parse(foodId), cancellationToken)
                    ;
                    food.AllFoodType = await canteenManageContext.FoodTypes.ToListAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    //logger.LogError("FoodEdit---" + ex);
                }
            }
            return food;
        }
        public async Task AddOrUpdateFoodDetails(FoodFormDataModelDTO foodFormDataModel, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(foodFormDataModel.Name))
            {
                return;
                //ModelState.AddModelError("Name", "Name is required");
                //foodFormDataModel.AllFoodType = await context.FoodTypes.ToListAsync();
                //return View(foodFormDataModel);
            }
            try
            {
                if (foodFormDataModel.FoodImage != null && !string.IsNullOrEmpty(foodFormDataModel.ImageUrl))
                {
                    try
                    {
                        string filePath = Path.Combine(ProjectFilePathConstants.getImagePath(), foodFormDataModel.ImageUrl);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        using (var fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.None, 1024))
                        {
                            foodFormDataModel.FoodImage.CopyTo(fileStream);
                        }
                    }
                    catch (Exception ex)
                    {
                        foodFormDataModel.ImageUrl = "DefaultFood.png";

                        //_logger.LogError(ex, "Error in File upload");
                    }
                }
                if (string.IsNullOrEmpty(foodFormDataModel.ImageUrl))
                {
                    foodFormDataModel.ImageUrl = "DefaultFood.png";
                }

                var food_to_update = new Food()
                {
                    Id = foodFormDataModel.Id ?? 0,
                    Name = foodFormDataModel.Name,
                    Description = foodFormDataModel.Description,
                    EmployeePrice = foodFormDataModel.EmployeePrice,
                    SubsidyPrice = foodFormDataModel.SubsidyPrice,
                    Price = foodFormDataModel.EmployeePrice + foodFormDataModel.SubsidyPrice,
                    FoodTypeId = foodFormDataModel.FoodTypeId,
                    IsAvailable = foodFormDataModel.IsAvailable,
                    ImageUrl = foodFormDataModel.ImageUrl,
                    Rating = foodFormDataModel.Rating,
                    IsVegFood = foodFormDataModel.IsVegFood
                };


                List<FoodAvailabilityDay> existingFoodAvailabilityDays = new List<FoodAvailabilityDay>();
                if (food_to_update.Id != 0)
                {
                    existingFoodAvailabilityDays = await canteenManageContext.FoodAvailabilityDays.Where(fa => fa.FoodId == food_to_update.Id).ToListAsync(cancellationToken);
                    canteenManageContext.FoodAvailabilityDays.RemoveRange(existingFoodAvailabilityDays);
                }
                //var foodAvailabilityDays = await canteenManageContext.FoodAvailabilityDays.Where(fa => fa.FoodId == food_to_update.Id).ToListAsync();

                if (foodFormDataModel.WeekOneAndFive)
                {
                    existingFoodAvailabilityDays.AddRange(
                    getListOfSelectedDayOfWeek(foodFormDataModel, foodFormDataModel.Id ?? 0, 1));
                }
                if (foodFormDataModel.WeekTwo)
                {
                    existingFoodAvailabilityDays.AddRange(
                    getListOfSelectedDayOfWeek(foodFormDataModel, foodFormDataModel.Id ?? 0, 2));
                }
                if (foodFormDataModel.WeekThree)
                {
                    existingFoodAvailabilityDays.AddRange(
                    getListOfSelectedDayOfWeek(foodFormDataModel, foodFormDataModel.Id ?? 0, 3));
                }
                if (foodFormDataModel.WeekFour)
                {
                    existingFoodAvailabilityDays.AddRange(
                    getListOfSelectedDayOfWeek(foodFormDataModel, foodFormDataModel.Id ?? 0, 4));
                }

                food_to_update.FoodAvailabilityDays = existingFoodAvailabilityDays;
                if (food_to_update.Id == 0)
                {
                    canteenManageContext.Foods.Add(food_to_update);
                }
                else
                {
                    canteenManageContext.Foods.Update(food_to_update);
                }
                await canteenManageContext.SaveChangesAsync();
                //if (model.ProfileImage != null)
                //{
                //    string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "FoodImages");
                //    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfileImage.FileName;
                //    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                //    using (var fileStream = new FileStream(filePath, FileMode.Create))
                //    {
                //        model.ProfileImage.CopyTo(fileStream);
                //    }
                //}

            }
            catch (Exception ex)
            {
                //logger.LogError(ex, "FoodEdit");
            }

        }
        public List<FoodAvailabilityDay> getListOfSelectedDayOfWeek(FoodFormDataModelDTO foodFormDataModel, int foodId, int weekId)
        {
            List<FoodAvailabilityDay> foodAvailabilityDays = new List<FoodAvailabilityDay>();
            if (foodFormDataModel.MonDay)
            {
                foodAvailabilityDays.Add(new FoodAvailabilityDay()
                {
                    DayOfWeek = 1,
                    WeekOfMonth = weekId,
                    FoodId = foodId
                });
            }
            if (foodFormDataModel.TuesDay)
            {
                foodAvailabilityDays.Add(new FoodAvailabilityDay()
                {
                    DayOfWeek = 2,
                    WeekOfMonth = weekId,
                    FoodId = foodId
                });
            }
            if (foodFormDataModel.WednesDay)
            {
                foodAvailabilityDays.Add(new FoodAvailabilityDay()
                {
                    DayOfWeek = 3,
                    WeekOfMonth = weekId,
                    FoodId = foodId
                });
            }
            if (foodFormDataModel.ThusDay)
            {
                foodAvailabilityDays.Add(new FoodAvailabilityDay()
                {
                    DayOfWeek = 4,
                    WeekOfMonth = weekId,
                    FoodId = foodId
                });
            }
            if (foodFormDataModel.FriDay)
            {
                foodAvailabilityDays.Add(new FoodAvailabilityDay()
                {
                    DayOfWeek = 5,
                    WeekOfMonth = weekId,
                    FoodId = foodId
                });
            }
            return foodAvailabilityDays;
        }

        public async Task<List<FoodReportDetailsViewModel>> GetOrderReportByDate(DateTime date, string orderStatusOptions, CancellationToken cancellationToken, bool IncludeSubsidiary = false)
        {
            bool isCompletedstatus = orderStatusOptions == "1" ? true : orderStatusOptions == "2" ? false : false;
            bool getall = false;

            if (orderStatusOptions == "3")
            {
                getall = true;
            }


            var orders = await canteenManageContext.FoodOrders
                .AsNoTracking()
                .Where(o => o.OrderDateCustom.Date == date.Date
                && o.IsCanceled == false
                && (IncludeSubsidiary ? o.TotalSubsidyPrice == 0 : o.TotalSubsidyPrice != 0)
                && (o.IsCompleted == isCompletedstatus || getall)
                )
                .Select(f => new FoodReportDetailsViewModel()
                {
                    EmployeeName = f.Employee.Name,
                    FoodName = f.FoodName ?? "",
                    FoodTypeName = f.Food.FoodType.Name.Substring(0, 1),
                    Quantity = f.Quantity,
                    TotalPrice = f.TotalPrice,
                    EmployeePrice = f.TotalEmployeePrice,
                    SubsidiaryPrice = f.TotalSubsidyPrice,
                }
                )
                .OrderBy(fo => fo.FoodTypeName).ThenBy(fo => fo.FoodName)
                .ToListAsync(cancellationToken);

            return orders;
        }
    }
}
