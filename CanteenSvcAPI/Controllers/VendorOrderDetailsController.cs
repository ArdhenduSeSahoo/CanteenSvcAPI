using CanteenSvcAPI.Models;
using CanteenSvcAPI.Services;
using CanteenSvcAPI.Utility;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Globalization;
using System.Threading;
using System.Threading.Channels;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CanteenSvcAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "2")]
    public class VendorOrderDetailsController : ControllerBase
    {
        private readonly FoodListingService foodListingService;
        private readonly OrderingService _orderingService;
        private readonly ILogger<VendorOrderDetailsController> _logger;
        private readonly Channel<OrderConformingChanelRequest> _orderConformingChannel;

        public VendorOrderDetailsController(FoodListingService foodListingService, OrderingService orderingService, ILogger<VendorOrderDetailsController> logger, Channel<OrderConformingChanelRequest> orderConformingChannel)
        {
            this.foodListingService = foodListingService;
            _orderingService = orderingService;
            _logger = logger;
            _orderConformingChannel = orderConformingChannel;
        }



        // GET api/<VendorOrderDetailsController>/5
        [HttpGet("GetDashboardOrderDetails")]
        public async Task<IActionResult> GetDashboardOrderDetails(string? OrderDateType, CancellationToken cancellationToken)
        {
            string panelTitle = "";
            CanteenDashboardViewDataModel model = new CanteenDashboardViewDataModel();
            var counts = await foodListingService.GetOrderCounts(cancellationToken);
            model.PanelTitle = "";
            model.TodaysTotalCount = counts.TodayTotal;
            model.TodaysCompletedCount = counts.TodayTotalCompleted;
            model.TodaysUnCompletedCount = counts.TodayTotalUnCompleted;
            model.TomorrowCount = counts.tomorrow;
            model.AllCount = counts.all;
            if (string.IsNullOrWhiteSpace(OrderDateType))
            {
                OrderDateType = "1";
            }
            if (!string.IsNullOrWhiteSpace(OrderDateType))
            {
                if (OrderDateType == "1")
                {
                    model.BreakFastFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Breakfast, cancellationToken, false);
                    model.LunchFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Lunch, cancellationToken, false);
                    model.SnaksFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Snacks, cancellationToken, false);
                    model.DinnerFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Dinner, cancellationToken, false);
                    model.PanelTitle = "Today";
                }
                else if (OrderDateType == "2")
                {
                    model.BreakFastFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now.AddDays(1), foodTypeEnum: FoodTypeEnum.Breakfast, cancellationToken, false);
                    model.LunchFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now.AddDays(1), foodTypeEnum: FoodTypeEnum.Lunch, cancellationToken, false);
                    model.SnaksFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now.AddDays(1), foodTypeEnum: FoodTypeEnum.Snacks, cancellationToken, false);
                    model.DinnerFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now.AddDays(1), foodTypeEnum: FoodTypeEnum.Dinner, cancellationToken, false);
                    model.PanelTitle = "Tomorrow";
                }
                else if (OrderDateType == "3")
                {
                    model.BreakFastFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Breakfast, cancellationToken, true);
                    model.LunchFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Lunch, cancellationToken, true);
                    model.SnaksFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Snacks, cancellationToken, true);
                    model.DinnerFoodOrders = await foodListingService.GetOrdersByDateAsync(DateTime.Now, foodTypeEnum: FoodTypeEnum.Dinner, cancellationToken, true);
                    model.PanelTitle = "All";
                }
            }
            return Ok(model);
        }


        [HttpGet("RefreshTodaysOrder")]
        public async Task<IActionResult> RefreshTodaysOrder(CancellationToken cancellationToken)
        {
            try
            {
                await foodListingService.Create_Catch_FoodOrdersToday(cancellationToken);
            }
            catch (Exception ex)
            {

            }
            return Ok();
        }

        [HttpGet("GetTodaysOrder")]
        public async Task<IActionResult> GetTodaysOrder(string? FoodType, CancellationToken cancellationToken, string? searchKey = "", bool refreshCatch = false)
        {
            FoodTypeEnum foodType = FoodTypeEnum.Breakfast;
            List<EmployeeFoodOrdersTableDataModel> foodOrders = new List<EmployeeFoodOrdersTableDataModel>();
            OrderByEmployViewDataModel model = new OrderByEmployViewDataModel();
            //string searchTerm = string.Empty;
            model.screenTitle = "Orders By Employee";
            model.FoodOrders = foodOrders;

            try
            {
                if (refreshCatch)
                {
                    await foodListingService.Create_Catch_FoodOrdersToday(cancellationToken);
                }

                if (string.IsNullOrEmpty(FoodType))
                {
                    //await foodListingService.GetFoodOrdersToday(FoodTypeEnum.Snacks, cancellationToken);
                    //await foodListingService.GetFoodOrdersToday(FoodTypeEnum.Lunch, cancellationToken);
                    //await foodListingService.GetFoodOrdersToday(FoodTypeEnum.Dinner, cancellationToken);

                    foodOrders = await foodListingService.GetFoodOrdersToday(FoodTypeEnum.Breakfast, cancellationToken);
                }
                if (string.IsNullOrEmpty(FoodType))
                {
                    FoodType = Convert.ToString((int)FoodTypeEnum.Breakfast);
                    //throw new ArgumentException("FoodType cannot be null or empty. Defaulting to Breakfast.");
                }
                if (!string.IsNullOrEmpty(FoodType))
                {
                    var foodtype_qp = Convert.ToInt32(FoodType);
                    foodType = (FoodTypeEnum)foodtype_qp;
                    //if (foodtype_qp < 1)
                    //{
                    //    //searchTerm = searchTerm.Trim().ToLower();
                    //    //foodOrders = await foodListingService.GetFoodOrdersOld_CU(cancellationToken, searchTerm);
                    //}

                    if (string.IsNullOrWhiteSpace(searchKey))
                    {
                        //foodOrders = await foodListingService.GetFoodOrdersToday(foodType, cancellationToken);
                        foodOrders = await foodListingService.GetFoodOrdersToday_Filter(foodType, cancellationToken, searchKey);
                    }
                    else
                    {
                        searchKey = searchKey.Trim().ToLower();

                        foodOrders = await foodListingService.GetFoodOrdersToday_Filter(foodType, cancellationToken, searchKey);
                    }
                }

                var screenTile = foodType switch
                {
                    FoodTypeEnum.Breakfast => "Breakfast Orders",
                    FoodTypeEnum.Lunch => "Lunch Orders",
                    FoodTypeEnum.Snacks => "Snacks Orders",
                    FoodTypeEnum.Dinner => "Dinner Orders",
                    _ => "Orders",
                };


                model.screenTitle = screenTile;
                model.FoodOrders = foodOrders;
                model.FoodType = (int)foodType;
                model.SearchValue = searchKey;
            }
            catch (Exception ex)
            {
                // Optional: log error
                _logger.LogError(ex, "An error occurred while processing the request in OrdersByEmployController.");
            }


            return Ok(model);
        }

        [HttpGet("CompleteFoodOrder")]
        public async Task<IActionResult> CompleteFoodOrder(string foodorderid, CancellationToken cancellationToken)
        {
            try
            {
                await foodListingService.CompleteFoodOrder(foodorderid);
                await _orderConformingChannel.Writer.WriteAsync(
                    new OrderConformingChanelRequest
                    {
                        OrderId = foodorderid,
                    },
                    cancellationToken
                );
            }
            catch (Exception ex)
            {

            }
            return Ok(new { Success = true, Message = "Order marked as completed." });
        }

        [HttpGet("GetOrderReport")]
        public async Task<IActionResult> GetOrderReport(CancellationToken cancellationToken, string? fromDatePicker, string? toDatePicker, string? orderStatusOptions, bool IsNonSubsidiary = false)
        {
            //var ddl_data = await foodListingService.GetMonthListForReports(cancellationToken);
            CanteenOrderReportViewDataModel canteenOrderReportViewDataModel = new CanteenOrderReportViewDataModel();
            canteenOrderReportViewDataModel.canteenOrdersReportTableViewDataModels = new List<CanteenOrdersReportTableViewDataModel>();

            // Convert a null string.
            string dateString = null;
            CultureInfo provider = CultureInfo.InvariantCulture;


            try
            {
                if (string.IsNullOrEmpty(orderStatusOptions))
                {
                    orderStatusOptions = "1"; // Default to "1" if no option is selected
                }

                if (!string.IsNullOrEmpty(fromDatePicker) && !string.IsNullOrEmpty(toDatePicker))
                {
                    dateString = fromDatePicker;
                    DateTime dateTimeFrom = DateTime.ParseExact(fromDatePicker, "MM-dd-yyyy", provider);
                    DateTime dateTimeTo = DateTime.ParseExact(toDatePicker, "MM-dd-yyyy", provider);
                    canteenOrderReportViewDataModel.canteenOrdersReportTableViewDataModels =
                    await foodListingService.GetOrderReport(dateTimeFrom, dateTimeTo, orderStatusOptions, cancellationToken, IsNonSubsidiary);
                    canteenOrderReportViewDataModel.fromDatePicker = dateTimeFrom.ToString("MM-dd-yyyy", provider);
                    canteenOrderReportViewDataModel.toDatePicker = dateTimeTo.ToString("MM-dd-yyyy", provider);
                    canteenOrderReportViewDataModel.orderStatusOptions = orderStatusOptions ?? "1";
                }
                else
                {
                    canteenOrderReportViewDataModel.canteenOrdersReportTableViewDataModels =
                        await foodListingService.GetOrderReport(DateTime.Now.AddDays(-30), DateTime.Now, orderStatusOptions, cancellationToken, IsNonSubsidiary);
                    canteenOrderReportViewDataModel.fromDatePicker = DateTime.Now.AddDays(-30).ToString("MM-dd-yyyy", provider);
                    canteenOrderReportViewDataModel.toDatePicker = DateTime.Now.ToString("MM-dd-yyyy", provider);
                    canteenOrderReportViewDataModel.orderStatusOptions = "1";
                }

            }
            catch (Exception ex)
            {

            }

            return Ok(canteenOrderReportViewDataModel);
        }

        [HttpGet("OrderReportDetailsByDate")]
        public async Task<IResult> OrderReportDetailsByDate(CancellationToken cancellationToken, string orderStatusOptions = "3", bool IncludeSubsidiary = true, string detailDate = "")
        {
            string orderDate = string.IsNullOrWhiteSpace(detailDate) ? DateTime.Now.ToString("yyyy-MM-dd") : detailDate;
            FoodReportViewModel foodReportViewModel = new FoodReportViewModel
            {
                ReportDate = DateTime.Now.ToString("dd-MM-yyyy"),
                FoodOrdersDetails = new List<FoodReportDetailsViewModel>()
            };
            try
            {
                DateTime orderDateTime = DateTime.ParseExact(orderDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                foodReportViewModel.FoodOrdersDetails = await foodListingService.GetOrderReportByDate(orderDateTime, orderStatusOptions, cancellationToken, IncludeSubsidiary: IncludeSubsidiary);

            }
            catch (Exception ex)
            {

            }

            return Results.Ok(foodReportViewModel);
        }

        [HttpPost("ExportToExcel")]
        public async Task<IActionResult> ExportToExcel(CancellationToken cancellationToken, string? fromDatePicker, string? toDatePicker, string? orderStatusOptions, bool IsNonSubsidiary = false)
        {
            List<CanteenOrdersReportTableViewDataModel> canteenOrderReportViewDataModels = new List<CanteenOrdersReportTableViewDataModel>();
            if (!string.IsNullOrWhiteSpace(fromDatePicker) && !string.IsNullOrWhiteSpace(toDatePicker) && !string.IsNullOrWhiteSpace(orderStatusOptions))
            {
                CultureInfo provider = CultureInfo.InvariantCulture;
                DateTime dateTimeFrom = DateTime.ParseExact(fromDatePicker, "MM-dd-yyyy", provider);
                DateTime dateTimeTo = DateTime.ParseExact(toDatePicker, "MM-dd-yyyy", provider);
                canteenOrderReportViewDataModels = await foodListingService.GetOrderReport(dateTimeFrom, dateTimeTo, orderStatusOptions, cancellationToken, OnlyNonSubsidiary: IsNonSubsidiary);
            }
            if (canteenOrderReportViewDataModels.Count > 0)
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("OrderList");
                    var currentRow = 1;
                    worksheet.Cell(currentRow, 1).Value = "Order Date";
                    worksheet.Cell(currentRow, 2).Value = "Order Quantity";
                    worksheet.Cell(currentRow, 3).Value = "Employee Count";
                    //worksheet.Cell(currentRow, 4).Value = "Order Count";
                    worksheet.Cell(currentRow, 4).Value = "Total Price";
                    worksheet.Cell(currentRow, 5).Value = "Total Employee Price";
                    worksheet.Cell(currentRow, 6).Value = "Total Subsidy Price";


                    for (int i = 0; i < canteenOrderReportViewDataModels.Count; i++)
                    {
                        {
                            currentRow++;
                            if (currentRow == (canteenOrderReportViewDataModels.Count + 1))
                            {
                                worksheet.Cell(currentRow, 1).Value = "Total";
                            }
                            else
                            {
                                worksheet.Cell(currentRow, 1).Value = canteenOrderReportViewDataModels[i].OrderDate.ToString("dd-MM-yyyy");
                            }

                            worksheet.Cell(currentRow, 2).Value = canteenOrderReportViewDataModels[i].TotalQuantity;
                            worksheet.Cell(currentRow, 3).Value = canteenOrderReportViewDataModels[i].TotalEmployeeCount;
                            //worksheet.Cell(currentRow, 4).Value = canteenOrderReportViewDataModels[i].TotalOrderCount;
                            worksheet.Cell(currentRow, 4).Value = canteenOrderReportViewDataModels[i].TotalPrice;
                            worksheet.Cell(currentRow, 5).Value = canteenOrderReportViewDataModels[i].TotalEmployeePrice;
                            worksheet.Cell(currentRow, 6).Value = canteenOrderReportViewDataModels[i].TotalSubsidyPrice;

                        }
                    }
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var content = stream.ToArray();
                        var subsidiaryName = IsNonSubsidiary ? "NonSub_" : "";
                        return File(
                            content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "OrderReport_" + subsidiaryName + fromDatePicker + "_" + toDatePicker + "_" + ".xlsx");
                    }
                }
            }
            return this.RedirectToAction("EmpOrderReport", new { fromDatePicker = fromDatePicker, toDatePicker = toDatePicker });

        }

        [HttpGet("FoodMenuList")]
        public async Task<IActionResult> FoodMenuList(CancellationToken cancellationToken)
        {
            WeeklyFoodViewModel weeklyFoodViewModel = new WeeklyFoodViewModel();

            // Get weekly date ranges for the current month
            DateCalculationHelper dateHelper = new DateCalculationHelper();
            var weekDateRanges = dateHelper.GetMonthWeekDateRanges();

            // Fetch food lists for each week
            weeklyFoodViewModel.weekly1_FoodLists = await foodListingService.GetWeekWiseFoodlist(1, cancellationToken);
            weeklyFoodViewModel.weekly2_FoodLists = await foodListingService.GetWeekWiseFoodlist(2, cancellationToken);
            weeklyFoodViewModel.weekly3_FoodLists = await foodListingService.GetWeekWiseFoodlist(3, cancellationToken);
            weeklyFoodViewModel.weekly4_FoodLists = await foodListingService.GetWeekWiseFoodlist(4, cancellationToken);
            weeklyFoodViewModel.weekly5_FoodLists = await foodListingService.GetWeekWiseFoodlist(5, cancellationToken);

            // Assign start and end dates for each week
            if (weekDateRanges.Count >= 1)
            {
                weeklyFoodViewModel.Week1StartDate = weekDateRanges[0].StartDateString;
                weeklyFoodViewModel.Week1EndDate = weekDateRanges[0].EndDateString;
            }
            if (weekDateRanges.Count >= 2)
            {
                weeklyFoodViewModel.Week2StartDate = weekDateRanges[1].StartDateString;
                weeklyFoodViewModel.Week2EndDate = weekDateRanges[1].EndDateString;
            }
            if (weekDateRanges.Count >= 3)
            {
                weeklyFoodViewModel.Week3StartDate = weekDateRanges[2].StartDateString;
                weeklyFoodViewModel.Week3EndDate = weekDateRanges[2].EndDateString;
            }
            if (weekDateRanges.Count >= 4)
            {
                weeklyFoodViewModel.Week4StartDate = weekDateRanges[3].StartDateString;
                weeklyFoodViewModel.Week4EndDate = weekDateRanges[3].EndDateString;
            }
            if (weekDateRanges.Count >= 5)
            {
                weeklyFoodViewModel.Week5StartDate = weekDateRanges[4].StartDateString;
                weeklyFoodViewModel.Week5EndDate = weekDateRanges[4].EndDateString;
            }

            return Ok(weeklyFoodViewModel);
        }

        [HttpGet("OrderFeedback")]
        public async Task<IActionResult> OrderFeedback(int? page = null, int? pageSize = null, CancellationToken cancellationToken = default)
        {
            if (page == null)
            {
                page = 1;
            }
            if (pageSize == null)
            {
                pageSize = 10;
            }
            var feedbackList = await _orderingService.GetFeedbackList(cancellationToken, page.Value, pageSize.Value);

            // Calculate pagination values
            var totalItems = feedbackList.Item2;
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize.Value);
            var paginatedItems = feedbackList.Item1;//feedbackList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            FeedbackViewModel canteenFeedbackViewDataModel = new FeedbackViewModel
            {
                foodOrders = paginatedItems,
                CurrentPage = page.Value,
                PageSize = pageSize.Value,
                TotalItems = totalItems,
                TotalPages = totalPages
            };

            return Ok(canteenFeedbackViewDataModel);
        }

        [HttpGet("GetPendingOrdersDetails")]
        public async Task<IActionResult> GetPendingOrdersDetails(CancellationToken cancellationToken)
        {
            var allorders = await foodListingService.GetOrdersByDateAsync(date: DateTime.Now, cancellationToken: cancellationToken, getAllData: false, foodTypeEnum: null);
            var pendingOrders = allorders.Where(x => x.TotalUnCompleted > 0).Select(x => new { foodName = x.Name, pendingCount = x.TotalUnCompleted }).ToList();
            return Ok(pendingOrders);
        }
    }
}
