using CanteenSvcAPI.Models;
using CanteenSvcAPI.Models.DTO;
using CanteenSvcAPI.Services;
using CanteenSvcAPI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CanteenSvcAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "3")]
    public class GetDatesOfWeekController : ControllerBase
    {
        private readonly UtilityServices utilityServices;
        private readonly ILogger<GetDatesOfWeekController> logger;

        public GetDatesOfWeekController(UtilityServices utilityServices, ILogger<GetDatesOfWeekController> logger)
        {
            this.utilityServices = utilityServices;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult Get(int FoodType)
        {
            List<DaysOfWeekModel> daysOfWeek = new List<DaysOfWeekModel>();
            DateOfWeeksDTO dateOfWeeksDTO = new DateOfWeeksDTO();
            try
            {
                FoodTypeEnum foodType = FoodTypeEnum.Breakfast;
                int FoodDisableTime = CustomDataConstants.BreakfastTimeHour;
                if (FoodType <= 0)
                {
                    return BadRequest("Food type must be grater than 0");
                }
                switch (FoodType)
                {
                    case 1:
                        foodType = FoodTypeEnum.Breakfast; FoodDisableTime = CustomDataConstants.BreakfastTimeHour; break;
                    case 2:
                        foodType = FoodTypeEnum.Lunch; FoodDisableTime = CustomDataConstants.LunchTimeHour; break;
                    case 3:
                        foodType = FoodTypeEnum.Snacks; FoodDisableTime = CustomDataConstants.SnacksTimeHour; break;
                    case 4:
                        foodType = FoodTypeEnum.Dinner; FoodDisableTime = CustomDataConstants.DinnerTimeHour; break;
                    default:
                        foodType = FoodTypeEnum.Breakfast;
                        break;
                }
                daysOfWeek = utilityServices.GetDaysOfWeek(hourBeforeDisable: FoodDisableTime);
                dateOfWeeksDTO.DaysOfWeek = daysOfWeek;
                //string? Session_selectedDay = HttpContext.Session.GetString(SessionConstants.UserSelectedDay);
                //SessionDataModel sessionDataModel = utilityServices.GetSessionDataModel(itemDetailsOfDateDTO);

                //if (!string.IsNullOrEmpty(sessionDataModel.UserSelectedDay))
                //{
                //    var selecteddate = daysOfWeek.Where(d => d.DateShort == sessionDataModel.UserSelectedDay).FirstOrDefault();
                //    if (selecteddate != null)
                //    {
                //        selecteddate.IsSelected = true;
                //        breakFastPageDataModel.showAddBtn = selecteddate.IsActiveDay;
                //    }
                //}
                //else
                //{
                //    var firstActiveDay = utilityServices.getFirstActiveDate(daysOfWeek);
                //    if (firstActiveDay != null)
                //    {
                //        firstActiveDay.IsSelected = true;
                //        //breakFastPageDataModel.showAddBtn = firstActiveDay.IsActiveDay;
                //        //itemDetailsOfDateDTO.UserSelectedDay = firstActiveDay.DateShort;
                //        //itemDetailsOfDateDTO.UserSelectedDayFull = firstActiveDay.DateFull;
                //        //sessionDataModel = utilityServices.GetSessionDataModel(itemDetailsOfDateDTO);
                //    }
                //}
            }
            catch (Exception ex)
            {
                return BadRequest("no data found.");
            }

            return Ok(dateOfWeeksDTO);
        }
    }
}
