// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;

namespace Attendance.Data.ViewModels
{
    public class AttendanceLogViewModel
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public DateTime RecordTime { get; set; }
        public int VerifyMode { get; set; }
        public int InOutMode { get; set; }
        public string VerifyModeString { get; set; }
        public string InOutModeString { get; set; }
        public string RecordTimeShamsi { get; set; }
    }
}