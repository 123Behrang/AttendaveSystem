// Attendance.Business/Helpers/EnumHelper.cs (یا در کلاس AttendanceService)

public static class EnumHelper
{
    /// <summary>
    /// تبدیل InOutMode عددی دستگاه (0: خروج، 1: ورود و غیره) به متن خوانا.
    /// </summary>
    public static string GetInOutModeString(int inOutMode)
    {
        switch (inOutMode)
        {
            case 0: return "ورود";      // یا (Check-In)
            case 1: return "خروج";      // یا (Check-Out)
            // مقادیر دستگاه‌های مختلف ممکن است متفاوت باشد، این‌ها مثال هستند.
            case 2: return "خروج";
            case 3: return "ورود";
            case 4: return "تردد خودکار";
            default: return "نامشخص";
        }
    }
}