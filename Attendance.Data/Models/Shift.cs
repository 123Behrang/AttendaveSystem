// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;

namespace Attendance.Data.Models
{
    public class Shift
    {
        public int Id { get; set; }
        public string ShiftName { get; set; }
        public TimeSpan? ExpectedStartTime { get; set; }
        public TimeSpan? ExpectedEndTime { get; set; }
        public double ExpectedDurationHours { get; set; }
    }
}