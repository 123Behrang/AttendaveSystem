// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;

namespace Attendance.Data.ViewModels
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public string PresenceStatus { get; set; }
        public int FingerprintCount { get; set; }
        public string LastLogTime { get; set; }
    }
}