// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
namespace Attendance.Data.Models
{
    public class DeviceUser
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public int Privilege { get; set; }
        public bool IsEnabled { get; set; }
    }
}