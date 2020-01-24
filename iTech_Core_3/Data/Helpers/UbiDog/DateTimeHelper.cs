using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UbiDog.Helpers.DateAndTime
{
    public class DateTimeHelper
    {
        public decimal GetNoOfMonthsBetweenDates(DateTime startDate, DateTime endDate)
        {
            //DateTime endDateFirstDayOfMonth = this.GetFirstDayOfMonth(endDate);
            if (startDate == endDate) return (1);
            //if ((startDate.Month == endDate.Month) && (startDate.Year == endDate.Year))
            //{
            //    return( endDate.Day / Convert.ToDecimal(DateTime.DaysInMonth(endDate.Year, endDate.Month)) );
            //}
            return (((decimal)12 * ((decimal)endDate.Year - (decimal)startDate.Year)) + ((decimal)endDate.Month - (decimal)startDate.Month) + ((decimal)endDate.Day / (decimal)DateTime.DaysInMonth(endDate.Year, endDate.Month)));
        }

        public DateTime FirstDayOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1, 0, 0, 0);
        }

        public DateTime LastDayOfMonth(DateTime date)
        {
            DateTime lastday = FirstDayOfMonth(date).AddMonths(1).AddDays(-1);
            return new DateTime(lastday.Year, lastday.Month, lastday.Day, 23, 59, 59);
        }
    }

}