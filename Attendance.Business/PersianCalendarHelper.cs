// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;
using System.Globalization;

namespace Attendance.Business
{
    public static class PersianCalendarHelper
    {
        public static string ToPersianDateString(DateTime? dateTime)
        {
            if (!dateTime.HasValue || dateTime.Value == DateTime.MinValue)
            {
                return "-";
            }

            try
            {
                var pc = new PersianCalendar();
                var dt = dateTime.Value;
                return $"{pc.GetYear(dt)}/{pc.GetMonth(dt):D2}/{pc.GetDayOfMonth(dt):D2} - {dt.Hour:D2}:{dt.Minute:D2}";
            }
            catch
            {
                return "تاریخ نامعتبر";
            }
        }
        
        //public static datet FromPersianDateString(string dateTimeString)
        //{
        //    if (!dateTime.HasValue || dateTime.Value == DateTime.MinValue)
        //    {
        //        return "-";
        //    }

        //    try
        //    {
        //        var pc = new PersianCalendar();
        //        var dt = dateTime.Value;
        //        return $"{pc.GetYear(dt)}/{pc.GetMonth(dt):D2}/{pc.GetDayOfMonth(dt):D2} - {dt.Hour:D2}:{dt.Minute:D2}";
        //    }
        //    catch
        //    {
        //        return "تاریخ نامعتبر";
        //    }
        //}
        public static string ToPersianDateTimeWeekday(DateTime? dateTime)
        {
            if (!dateTime.HasValue || dateTime.Value == DateTime.MinValue)
            {
                return "-";
            }

            try
            {
                switch (dateTime.Value.DayOfWeek)
                {
                    case
                        DayOfWeek.Saturday:
                        return "شنبه";
                    case
                        DayOfWeek.Sunday:
                        return "یک‌شنبه";
                    case
                        DayOfWeek.Monday:
                        return "دوشنبه";
                    case
                        DayOfWeek.Tuesday:
                        return "سه‌شنبه";
                    case
                        DayOfWeek.Wednesday:
                        return "چهارشنبه";
                    case
                        DayOfWeek.Thursday:
                        return "پنج‌شنبه";
                    case
                        DayOfWeek.Friday:
                        return "جمعه";

                }

                return "تاریخ نامعتبر";

            }
            catch
            {
                return "تاریخ نامعتبر";
            }
        }
        public static string ToPersianDateDateString(DateTime? dateTime)
        {
            if (!dateTime.HasValue || dateTime.Value == DateTime.MinValue)
            {
                return "-";
            }

            try
            {
                var pc = new PersianCalendar();
                var dt = dateTime.Value;
                return $"{pc.GetYear(dt)}/{pc.GetMonth(dt):D2}/{pc.GetDayOfMonth(dt):D2}";
            }
            catch
            {
                return "تاریخ نامعتبر";
            }
        }
    }
}