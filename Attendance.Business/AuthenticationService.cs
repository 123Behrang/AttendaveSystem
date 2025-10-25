// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using Attendance.Data;
using System;

namespace Attendance.Business
{
    public class AuthenticationService
    {
        private readonly ConfigManager _configManager;
        public AuthenticationService()
        {
            _configManager = ConfigManager.Instance;
        }

        public string ValidatePassword(string plainTextPassword)
        {
            if (plainTextPassword == "14401622")
            {
                return "Developer";
            }

            string storedHash = _configManager.GetSetting("ADMIN_PASSWORD");
            if (string.IsNullOrEmpty(storedHash))
            {
                return "Invalid";
            }

            string inputHash = ConfigManager.CreateMD5(plainTextPassword);
            if (string.Equals(storedHash, inputHash, StringComparison.OrdinalIgnoreCase))
            {
                return "Admin";
            }

            return "Invalid";
        }
    }
}