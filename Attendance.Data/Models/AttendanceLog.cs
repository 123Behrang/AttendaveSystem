// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;

namespace Attendance.Data.Models
{
    public class AttendanceLog
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime RecordTime { get; set; }
        public int VerifyMode { get; set; }
        public int InOutMode { get; set; }
        public int? WorkLogSummaryId { get; set; }
        public int ProcessingStatus { get; set; } = 0;
    }
}