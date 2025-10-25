// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using System;
using System.Windows.Forms;
using OfficeOpenXml;

namespace Attendance.UI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            //ExcelPackage.License = new OfficeOpenXml.LicenseManager.License(LicenseContext.NonCommercial);
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ExcelPackage.License.SetNonCommercialPersonal("Behrang");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new MainForm(loginForm.UserRole));
                }
            }
        }
    }
}