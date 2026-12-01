using CanteenSvcAPI.Models;
using CanteenSvcAPI.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Globalization;

namespace CanteenSvcAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "4")]
    public class CommitteeMemberPosController : ControllerBase
    {
        readonly ILogger<CommitteeMemberPosController> _logger;
        private readonly OrderingService _orderingService;
        private readonly FoodListingService foodListingService;
        public CommitteeMemberPosController(ILogger<CommitteeMemberPosController> logger, OrderingService orderingService, FoodListingService foodListingService)
        {
            _logger = logger;
            _orderingService = orderingService;
            this.foodListingService = foodListingService;
        }

        [HttpGet("GetAllFoodList")]
        public async Task<IActionResult> GetAllFoodList(CancellationToken cancellationToken, string searchFoodName = "")
        {
            var foodlist = await _orderingService.GetAllFoodList(searchFoodName, cancellationToken);
            return Ok(foodlist);
        }
        [HttpDelete("DeleteFoodById")]
        public async Task<IActionResult> DeleteFoodById(string foodId, CancellationToken cancellationToken)
        {
            await _orderingService.DeleteFoodById(foodId, cancellationToken);
            return Ok();
        }
        [HttpGet("GetFoodFormModelById")]
        public async Task<IActionResult> GetFoodFormModelById(string foodId, CancellationToken cancellationToken)
        {
            var foodtypelist = await _orderingService.GetFoodFormModelById(foodId, cancellationToken);
            return Ok(foodtypelist);
        }
        [HttpPost("AddOrUpdateFood")]
        public async Task<IActionResult> AddOrUpdateFood([FromForm] FoodFormDataModelDTO foodFormDataModel, CancellationToken cancellationToken)
        {
            await _orderingService.AddOrUpdateFoodDetails(foodFormDataModel, cancellationToken);
            return Ok();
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
                    worksheet.Cell(currentRow, 1).Value = "OrderDate";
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

    }
}
