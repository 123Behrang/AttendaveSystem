using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Attendance.Data.Models
{
    public class WorkLogSummary
    {
        public int Id { get; set; }
        public string UserId { get; set; }

        // فیلدهای اصلی ثبت
        public DateTime WorkDate { get; set; } // تاریخ کارکرد (برای شیفت روز)
        public DateTime EntryTime { get; set; } // اولین تردد ثبت شده (ورود)
        public DateTime ExitTime { get; set; }  // آخرین تردد ثبت شده (خروج)

        // فیلدهای محاسباتی
        public int ShiftType { get; set; } // 1: Morning, 2: Evening (بر اساس اولین تردد)
        public TimeSpan TotalWorkDuration { get; set; } // کل کارکرد ثبت شده
        public TimeSpan TardinessDuration { get; set; } // میزان تاخیر بر اساس شیفت استاندارد
        public TimeSpan LeavingEarlyDuration { get; set; } // میزان تعجیل بر اساس شیفت استاندارد
        public TimeSpan DailyOverTime { get; set; } // اضافه کار روزانه

        // فیلدهای مدیریتی و گزارش‌گیری
        public bool IsApproved { get; set; } = false;
        public string Description { get; set; } // توضیحات کارمند/مدیر
        public bool IsManual { get; set; } = false; // آیا ثبت دستی است؟

        // محاسبه‌ی کارکرد بر اساس قوانین شما (این پراپرتی در ViewModel استفاده می‌شود)
        [NotMapped]
        public TimeSpan NetWorkDuration
        {
            get
            {
                // قانون: حداقل زمان کارکرد یک کارمند 10 دقیقه است.
                return TotalWorkDuration.TotalMinutes >= 10
                    ? TotalWorkDuration
                    : TimeSpan.Zero;
            }
        }
    }
}