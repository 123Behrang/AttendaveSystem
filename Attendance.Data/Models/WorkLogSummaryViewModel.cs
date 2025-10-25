// Attendance.Data.ViewModels/WorkLogSummaryViewModel.cs

using System;

namespace Attendance.Data.ViewModels
{
    public class WorkLogSummaryViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        // اطلاعات کارمند
        public string FullName { get; set; }

        // فیلدهای اصلی
        public string WorkDateShamsi { get; set; } // تاریخ کارکرد شمسی شده
        public string EntryTimeShamsi { get; set; } // زمان ورود (فقط ساعت و دقیقه)
        public string ExitTimeShamsi { get; set; }  // زمان خروج (فقط ساعت و دقیقه)

        // فیلدهای محاسباتی و گزارش‌گیری
        //public string ShiftTypeString { get; set; } // نوع شیفت (صبح / عصر)
        public string TotalWorkDurationString { get; set; } // کل کارکرد (ساعت:دقیقه)

        //public string TardinessDurationString { get; set; } // تأخیر
        //public string LeavingEarlyDurationString { get; set; } // تعجیل
        //public string DailyOverTimeString { get; set; } // اضافه کار

        //public string NetWorkDurationString { get; set; } // کارکرد مفید (با اعمال قانون ۱۰ دقیقه)

        // فیلدهای کنترلی
        //public bool IsApproved { get; set; }
        //public bool IsManual { get; set; }
        public string Description { get; set; }
        public DateTime WorkDate { get; set; }
    }
}