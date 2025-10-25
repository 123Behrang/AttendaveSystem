// Attendance.Business/Helpers/ShiftRuleHelper.cs

using System;

namespace Attendance.Business.Helpers
{
    // از آنجایی که شیفت‌ها شناور هستند، قوانین ثابت را در یک ساختار ساده نگه می‌داریم
    public static class ShiftRuleHelper
    {
        // حداقل کارکرد
        public const int MIN_WORK_DURATION_MINUTES = 10;

        // شیفت‌ها
        public const int MORNING_SHIFT_TYPE = 1;
        public const int EVENING_SHIFT_TYPE = 2;

        // مرز زمانی برای تعیین نوع شیفت (ورود قبل از 9 صبح -> شیفت صبح)
        public static readonly TimeSpan MORNING_SHIFT_DETERMINATION_TIME = new TimeSpan(9, 0, 0); // 09:00:00

        // محدوده مجاز برای تردد ورود در یک روز (5:00 تا 00:00)
        public static readonly TimeSpan ENTRY_START_TIME = new TimeSpan(5, 0, 0); // 05:00:00
        public static readonly TimeSpan ENTRY_END_TIME = new TimeSpan(23, 59, 59); // 23:59:59 (00:00:00 is Day+1)

        // محدوده مجاز برای تردد خروج (تا 1:30 روز بعد)
        public static readonly TimeSpan EXIT_MAX_NEXT_DAY_TIME = new TimeSpan(1, 30, 0); // 01:30:00 Next Day

        public static (TimeSpan StandardStart, TimeSpan StandardEnd) GetShiftStandardTimes(int shiftType)
        {
            if (shiftType == MORNING_SHIFT_TYPE)
            {
                // صبح: 06:30 تا 15:30 (ساعت پایان روز جاری)
                return (new TimeSpan(6, 30, 0), new TimeSpan(15, 30, 0));
            }
            else // EVENING_SHIFT_TYPE
            {
                // عصر: 14:30 تا 01:30 روز بعد
                return (new TimeSpan(14, 30, 0), new TimeSpan(1, 30, 0));
            }
        }
    }
}