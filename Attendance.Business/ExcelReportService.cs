// Attendance.Business/ExcelReportService.cs

using OfficeOpenXml; // EPPlus
using Attendance.Data.ViewModels;
using Attendance.Business.Helpers;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System;
using Attendance.Business;

public class ExcelReportService
{
    private readonly AttendanceService _attendanceService;

    public ExcelReportService(AttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
        // تنظیم لایسنس EPPlus (از نسخه 5 به بعد لازم است)
        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    /// <summary>
    /// تولید گزارش جامع کارکرد در بازه تاریخی مشخص به همراه روزهای فاقد تردد.
    /// </summary>
    /// <returns>مسیر ذخیره فایل اکسل</returns>
    public string GenerateWorkSummaryReport(DateTime startDate, DateTime endDate, string userId = null)
    {
        // 1. واکشی داده‌ها از دیتابیس (فقط WorkLogSummary)
        var rawSummaries = _attendanceService.GetWorkLogSummariesViewModel(startDate, endDate.AddDays(1), userId);

        // 2. آماده‌سازی داده‌های جامع (شامل روزهای خالی)
        var allDates = Enumerable.Range(0, (int)(endDate.Date - startDate.Date).TotalDays + 1)
            .Select(day => startDate.Date.AddDays(day))
            .ToList();

        // 3. ایجاد لیست کارمندان مورد نظر
        var targetUserIds = userId != null ? new List<string> { userId } : rawSummaries.Select(s => s.UserId).Distinct().ToList();

        // 4. تولید گزارش جامع (با متد کمکی)
        var finalReportData = GenerateComprehensiveReportData(allDates, targetUserIds, rawSummaries);

        // 5. ایجاد و ذخیره فایل اکسل
        return CreateExcelFile(finalReportData, startDate, endDate, userId);
    }
    public string GenerateGeneralWorkSummaryReport(DateTime startDate, DateTime endDate, IEnumerable<string> Ids)
    {

        // 1. واکشی داده‌ها از دیتابیس (فقط WorkLogSummary)
        foreach (var id in Ids)
        {
            var rawSummaries = _attendanceService.GetWorkLogSummariesViewModel(startDate, endDate.AddDays(1), id);

            // 2. آماده‌سازی داده‌های جامع (شامل روزهای خالی)
            var allDates = Enumerable.Range(0, (int)(endDate.Date - startDate.Date).TotalDays + 1)
                .Select(day => startDate.Date.AddDays(day))
                .ToList();

            // 3. ایجاد لیست کارمندان مورد نظر
            var targetUserIds = id != null ? new List<string> { id } : rawSummaries.Select(s => s.UserId).Distinct().ToList();

            // 4. تولید گزارش جامع (با متد کمکی)
            var finalReportData = GenerateComprehensiveReportData(allDates, targetUserIds, rawSummaries);

            CreateExcelFile(finalReportData, startDate, endDate, id);
        }

        // 5. ایجاد و ذخیره فایل اکسل
        string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string folderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Reports");
        return folderPath;
    }
    // Attendance.Business/ExcelReportService.cs (ادامه کلاس)

    private List<WorkSummaryReportRow> GenerateComprehensiveReportData(
        List<DateTime> allDates, List<string> targetUserIds, List<WorkLogSummaryViewModel> rawSummaries)
    {
        var reportRows = new List<WorkSummaryReportRow>();

        foreach (var userId in targetUserIds)
        {
            var userSummaries = rawSummaries.Where(s => s.UserId == userId).ToList();

            // واکشی نام کارمند برای گزارش
            var fullName = userSummaries.FirstOrDefault()?.FullName ?? _attendanceService.EmployeeFullName(userId) ?? "نامشخص";

            foreach (var date in allDates)
            {
                string temp = " - 00:00";
                // از تبدیل شمسی برای جستجو استفاده می‌کنیم، چون WorkLogSummaryViewModel ها از قبل شمسی شده‌اند.
                var summary = userSummaries.FirstOrDefault(s => s.WorkDateShamsi == $"{PersianCalendarHelper.ToPersianDateDateString(date)} - {PersianCalendarHelper.ToPersianDateTimeWeekday(date)}");

                if (summary != null)
                {
                    // روز کارکرد دارد
                    var row = new WorkSummaryReportRow(summary)
                    {
                        WorkDateGregorian = date.Date, // تاریخ میلادی روز را از حلقه می‌گیریم
                        //Status = summary.IsManual ? "دستی" : "کامل"
                    };
                    reportRows.Add(row);
                }
                else
                {
                    // روز فاقد تردد (صفر یا فاقد تردد)
                    reportRows.Add(new WorkSummaryReportRow
                    {
                        FullName = fullName,
                        WorkDateShamsi = $"{PersianCalendarHelper.ToPersianDateDateString(date)} - {PersianCalendarHelper.ToPersianDateTimeWeekday(date)}",
                        WorkDateGregorian = date.Date,
                        Status = "فاقد تردد",
                    });
                }
            }
        }

        // مرتب‌سازی نهایی بر اساس نام کارمند و تاریخ میلادی
        return reportRows.OrderBy(r => r.FullName).ThenBy(r => r.WorkDateGregorian).ToList();
    }
    // Attendance.Business/ExcelReportService.cs (ادامه کلاس)

    //private string CreateExcelFile(List<WorkSummaryReportRow> reportData, DateTime startDate, DateTime endDate, string userId)
    //{
    //    var fileName = $"WorkReport_{startDate.ToString("yyyyMMdd")}_{endDate.ToString("yyyyMMdd")}_{userId ?? "All"}.xlsx";
    //    //var filePath = Path.Combine(Path.GetTempPath(), fileName);

    //    //if (string.IsNullOrWhiteSpace(UserId)) return null;
    //    string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    //    string folderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Reports");
    //    string filePath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Reports", fileName);
    //    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);


    //    using (var package = new ExcelPackage())
    //    {
    //        var worksheet = package.Workbook.Worksheets.Add("گزارش کارکرد");
    //        worksheet.View.RightToLeft = true;

    //        // 1. تنظیم سرستون‌ها (Header Row)
    //        worksheet.Cells["A1"].LoadFromCollection(reportData, true); // LoadFromCollection headers

    //        // 2. تنظیم قالب‌بندی زمان‌ها (بسیار مهم: [h]:mm)
    //        // این قالب به اکسل می‌گوید که سلول شامل زمان و مدت است و آن را جمع بزند.
    //        // فرض می‌کنیم ستون‌های E تا H شامل مقادیر زمان (مثل TotalWorkDuration) هستند.
    //        worksheet.Cells["E2:H" + (reportData.Count + 1)].Style.Numberformat.Format = "[h]:mm";

    //        // 3. محاسبه جمع کل (Footer Row)
    //        int dataRowCount = reportData.Count;
    //        int totalRow = dataRowCount + 2; // یک ردیف بعد از آخرین داده

    //        // برچسب جمع کل
    //        worksheet.Cells[totalRow, 1].Value = "جمع کل (زمان‌ها)";

    //        // جمع ستون‌های زمان (از ستون E تا H)
    //        for (int col = 5; col <= 8; col++) // E=5, F=6, G=7, H=8
    //        {
    //            // فرمول SUM اکسل
    //            worksheet.Cells[totalRow, col].Formula = $"SUM({worksheet.Cells[2, col].Address}:{worksheet.Cells[dataRowCount + 1, col].Address})";
    //            // قالب بندی ستون جمع به صورت زمان [h]:mm
    //            worksheet.Cells[totalRow, col].Style.Numberformat.Format = "[h]:mm";
    //        }

    //        // 4. تنظیم ستون‌ها برای نمایش بهتر
    //        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

    //        // 5. ذخیره فایل
    //        package.SaveAs(new FileInfo(filePath));
    //    }

    //    return filePath;
    //}

    // Attendance.Business/ExcelReportService.cs

    private string CreateExcelFile(List<WorkSummaryReportRow> reportData, DateTime startDate, DateTime endDate, string userId)
    {
        var fileName = $"WorkReport_{startDate.ToString("yyyyMMdd")}_{endDate.ToString("yyyyMMdd")}_{userId ?? "All"}.xlsx";
        //var filePath = Path.Combine(Path.GetTempPath(), fileName);

        //if (string.IsNullOrWhiteSpace(UserId)) return null;
        string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string folderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Reports");
        string filePath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon", "Reports", fileName);
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);


        var exportedData = reportData.Select(r => new
        {
            // --- 1. فیلدهای شناسایی ---
            r.FullName,
            r.WorkDateShamsi,

            // --- 2. فیلدهای تردد ---
            r.EntryTimeShamsi,
            r.ExitTimeShamsi,
            //r.ShiftTypeString,

            // --- 3. فیلدهای زمان (که باید جمع شوند) ---
            // اندیس جدید ستون زمان از اینجا شروع می‌شود (ستون F یا 6)
            r.TotalWorkDurationString, // F
            //r.NetWorkDurationString,   // G
            //r.TardinessDurationString, // H
            //r.LeavingEarlyDurationString, // I
            //r.DailyOverTimeString,      // J

            // --- 4. فیلدهای وضعیت ---
            r.Status,
            r.Description,
            //r.IsApproved
        });


        using (var package = new ExcelPackage())
        {

            var worksheet = package.Workbook.Worksheets.Add("گزارش کارکرد");
            worksheet.View.RightToLeft = true;

            // 1. تعریف سرستون‌های فارسی در ردیف ۱
            //var headers = new List<string> {
            //    "نام کارمند", "تاریخ کارکرد", "تاریخ میلادی", "ورود", "خروج", "نوع شیفت",
            //    "کل زمان حضور", "کارکرد مفید", "تأخیر (ساعت)", "تعجیل (ساعت)", "اضافه‌کار روزانه",
            //    "وضعیت", "توضیحات", "تأیید شده"
            //};

            var headers = new List<string> {
                "نام کارمند", "تاریخ کارکرد",  "ورود", "خروج",
                "کل زمان حضور",
                "توضیحات",
            };

            // لود سرستون‌ها در ردیف ۱
            //worksheet.Cells["A1"].LoadFromCollection(headers.Select(h => new { Header = h }), false);

            for (int i = 0; i < headers.Count; i++)
            {
                // خانه‌های اکسل 1-based هستند. i+1 برای ستون‌ها (1=A, 2=B, ...)
                worksheet.Cells[1, i + 1].Value = headers[i];
            }

            // 2. لود داده‌ها از ردیف ۲ به بعد (بدون سرستون)
            // Data starts from A2
            worksheet.Cells["A2"].LoadFromCollection(exportedData, false);

            //// 1. تنظیم سرستون‌ها و لود داده‌ها (به صورت رشته)
            //worksheet.Cells["A1"].LoadFromCollection(reportData, true);

            int dataRowCount = reportData.Count;

            // 2. تبدیل رشته‌های زمان به مقادیر عددی اکسل و فرمت‌دهی
            // فرض می‌کنیم ستون‌های زمان از G (7) تا K (11) هستند.
            // G: TotalWorkDurationString
            // H: NetWorkDurationString
            // I: TardinessDurationString
            // J: LeavingEarlyDurationString
            // K: DailyOverTimeString

            // حلقه روی سطرها (از سطر 2 شروع می‌شود)
            for (int row = 2; row <= dataRowCount + 1; row++)
            {
                // حلقه روی ستون‌های زمان (از ستون 7 تا 11)
                for (int col = 3; col <= 5; col++)
                {
                    var cell = worksheet.Cells[row, col];
                    string timeString = cell.Text;

                    if (TimeSpan.TryParse(timeString, out TimeSpan duration))
                    {
                        // تبدیل TimeSpan به مقدار عددی اکسل (کسری از روز)
                        double excelTimeValue = duration.TotalDays;

                        // تنظیم مقدار عددی در سلول
                        cell.Value = excelTimeValue;

                        // تنظیم فرمت زمان (حیاتی برای جمع ساعات بالای ۲۴)
                        cell.Style.Numberformat.Format = "[h]:mm";
                    }
                    else
                    {
                        // اگر نتوانستیم زمان را Parse کنیم، سلول را صفر عددی قرار می‌دهیم تا جمع به هم نریزد.
                        cell.Value = 0.0;
                        cell.Style.Numberformat.Format = "[h]:mm";
                    }
                }
            }

            // 3. محاسبه جمع کل (Footer Row)
            int totalRow = dataRowCount + 2; // یک ردیف بعد از آخرین داده

            worksheet.Cells[totalRow, 1].Value = "جمع کل (زمان‌ها)";

            // جمع ستون‌های زمان (G تا K)
            for (int col = 5; col <= 5; col++)
            {
                // فرمول SUM اکسل (اکنون روی مقادیر عددی کار می‌کند)
                worksheet.Cells[totalRow, col].Formula = $"SUM({worksheet.Cells[2, col].Address}:{worksheet.Cells[dataRowCount + 1, col].Address})";

                // قالب بندی ستون جمع به صورت زمان [h]:mm
                worksheet.Cells[totalRow, col].Style.Numberformat.Format = "[h]:mm";
            }

            // 4. تنظیم ستون‌ها برای نمایش بهتر
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // 5. ذخیره فایل
            package.SaveAs(new FileInfo(filePath));
        }

        return filePath;
    }
}