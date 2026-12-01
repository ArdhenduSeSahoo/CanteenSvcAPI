using System.Globalization;
using CanteenSvcAPI.Models;
//using Mono.TextTemplating;

namespace CanteenSvcAPI.Utility
{
    public class DateCalculationHelper
    {

        //public string FMT = "O";
        public string FMT = "MM-dd-yyyy-HH-mm-ss";

        public string DateTimeToString(DateTime dateTime)
        {
            return dateTime.ToString(FMT);
        }
        public string DateToString(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }
        public string TimeToString(DateTime dateTime)
        {
            return dateTime.ToString("HH-mm-ss");
        }
        public string DayShortToString(DateTime dateTime)
        {
            return dateTime.ToString("dd");
        }
        public DateTime DateTimeFromString(string dateTime)
        {
            return DateTime.ParseExact(dateTime, FMT, CultureInfo.InvariantCulture);
        }

        public TimeSpan GetSpecificTimeSpan(FoodTypeEnum foodTypeEnum)
        {
            TimeSpan ts = new TimeSpan();
            if (foodTypeEnum == FoodTypeEnum.Breakfast)
            {
                ts = new TimeSpan(CustomDataConstants.BreakfastTimeHour, 00, 0);
            }
            else if (foodTypeEnum == FoodTypeEnum.Lunch)
            {
                ts = new TimeSpan(CustomDataConstants.LunchTimeHour, 00, 0);
            }
            else if (foodTypeEnum == FoodTypeEnum.Snacks)
            {
                ts = new TimeSpan(CustomDataConstants.SnacksTimeHour, 00, 0);
            }
            else if (foodTypeEnum == FoodTypeEnum.QuickFood)
            {
                ts = new TimeSpan();
            }
            else
            {
                ts = new TimeSpan();
            }
            return ts;
        }

        /// <summary>
        /// Calculates all week start and end dates for the current month
        /// Week starts on Monday and ends on Friday
        /// </summary>
        /// <param name="referenceDate">Optional reference date (defaults to current date)</param>
        /// <returns>List of weekly date ranges for the month</returns>
        public List<WeekDateRange> GetMonthWeekDateRanges(DateTime? referenceDate = null)
        {
            var date = referenceDate ?? DateTime.Now;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var weekRanges = new List<WeekDateRange>();

            // Start from the first Monday of the month or after
            var currentWeekStart = firstDayOfMonth.StartOfWeek(DayOfWeek.Monday);

            // If the first Monday starts before the month, move to the first Monday of the month
            if (currentWeekStart < firstDayOfMonth)
            {
                currentWeekStart = currentWeekStart.AddDays(7);
            }

            int weekNumber = 1;

            while (currentWeekStart <= lastDayOfMonth && weekNumber <= 5)
            {
                // Week ends on Friday (4 days after Monday)
                var currentWeekEnd = currentWeekStart.AddDays(4);

                // Only include the week if it starts within the month
                if (currentWeekStart.Month == date.Month)
                {
                    // If week end goes beyond the month, cap it at the last day of month
                    if (currentWeekEnd > lastDayOfMonth)
                    {
                        currentWeekEnd = lastDayOfMonth;
                    }

                    weekRanges.Add(new WeekDateRange
                    {
                        WeekNumber = weekNumber,
                        StartDate = currentWeekStart,
                        EndDate = currentWeekEnd,
                        StartDateString = currentWeekStart.ToString("MMM dd, yyyy"),
                        EndDateString = currentWeekEnd.ToString("MMM dd, yyyy")
                    });

                    weekNumber++;
                }

                // Move to next Monday
                currentWeekStart = currentWeekStart.AddDays(7);
            }

            return weekRanges;
        }
    }

    /// <summary>
    /// Represents a week's date range
    /// </summary>
    public class WeekDateRange
    {
        public int WeekNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartDateString { get; set; } = string.Empty;
        public string EndDateString { get; set; } = string.Empty;
    }

    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }
    }
}
