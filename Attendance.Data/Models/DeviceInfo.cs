// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;

namespace Attendance.Data.Models
{
    public class DeviceInfo
    {
        public int UserCount { get; set; }
        public int AdminCount { get; set; }
        public int LogCount { get; set; }
        public int FingerprintCount { get; set; }
        public int PasswordCount { get; set; }
        public string FirmwareVersion { get; set; }
        public string DeviceName { get; set; }
        public DateTime DeviceTime { get; set; }
    }
}