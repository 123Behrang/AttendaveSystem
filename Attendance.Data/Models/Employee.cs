// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;
using System.IO;
using System.Linq;

namespace Attendance.Data.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public string Department { get; set; }
        public string Password { get; set; }
        public int? ShiftId { get; set; }
        public bool IsActive { get; set; } = true;

        public int UserIdNumeric
        {
            get
            {
                if (int.TryParse(UserId, out int numericId))
                {
                    return numericId;
                }
                return 0;
            }
        }

        public string Finger0Template { get; set; }
        public string Finger1Template { get; set; }
        public string Finger2Template { get; set; }
        public string Finger3Template { get; set; }
        public string Finger4Template { get; set; }
        public string Finger5Template { get; set; }
        public string Finger6Template { get; set; }
        public string Finger7Template { get; set; }
        public string Finger8Template { get; set; }
        public string Finger9Template { get; set; }

        public string PhotoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UserId)) return null;
                string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string picturesFolderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Pictures");
                if (!Directory.Exists(picturesFolderPath)) Directory.CreateDirectory(picturesFolderPath);
                return Path.Combine(picturesFolderPath, $"{UserId}.jpg");
            }
        }

        public int GetFingerprintCount()
        {
            var templates = new[]
            {
                Finger0Template, Finger1Template, Finger2Template, Finger3Template, Finger4Template,
                Finger5Template, Finger6Template, Finger7Template, Finger8Template, Finger9Template
            };
            return templates.Count(t => !string.IsNullOrEmpty(t));
        }
    }
}

