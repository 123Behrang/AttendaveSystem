// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System.Collections.Generic;

namespace Attendance.Business.Shared
{
    public static class Constants
    {
        public static class Department
        {
            public const string Management = "مدیریت";
            public const string Kitchen = "آشپزخانه";
            public const string Bar = "بار";
            public const string Unassigned = "نامشخص";

            public static List<string> AllDepartments => new List<string> { Management, Kitchen, Bar, Unassigned };
        }

        public static class Shift
        {
            public const string Floating = "شناور";
            public const string KitchenPrefix = "آشپزخانه";
            public const string BarPrefix = "بار";
            public const string KitchenMorning = "آشپزخانه - شیفت صبح";
            public const string KitchenEvening = "آشپزخانه - شیفت عصر";
            public const string BarMorning = "بار - شیفت صبح";
            public const string BarEvening = "بار - شیفت عصر";
        }
    }
}