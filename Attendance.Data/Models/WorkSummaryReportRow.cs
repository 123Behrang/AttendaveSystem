using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Attendance.Data.ViewModels;
// Attendance.Data/ViewModels/WorkSummaryReportRow.cs

using System;

namespace Attendance.Data.ViewModels
{

    /// <summary>
    /// مدل نمایشی برای ردیف‌های گزارش اکسل.
    /// این مدل شامل تمام ستون‌های WorkLogSummary به همراه ستون Status و FullName است.
    /// </summary>
    public class WorkSummaryReportRow
    {
        // --- فیلدهای شناسایی و نمایش ---
        public string FullName { get; set; }
        public string WorkDateShamsi { get; set; }
        public DateTime WorkDateGregorian { get; set; } // برای مرتب سازی و محاسبات

        // --- فیلدهای زمان (مانند WorkLogSummaryViewModel) ---
        public string EntryTimeShamsi { get; set; }
        public string ExitTimeShamsi { get; set; }
        //public string ShiftTypeString { get; set; }

        // زمان‌های محاسبه شده (باید به صورت HH:MM باشند)
        // این فیلدها برای جمع‌بندی زمان در اکسل حیاتی هستند.
        public string TotalWorkDurationString { get; set; }
        //public string NetWorkDurationString { get; set; }
        //public string TardinessDurationString { get; set; }
        //public string LeavingEarlyDurationString { get; set; }
        //public string DailyOverTimeString { get; set; }

        // --- فیلد وضعیت ---
        public string Status { get; set; } // مثلا: "فاقد تردد", "کامل", "ناقص"

        // --- سایر فیلدها ---
        public string Description { get; set; }
        //public bool IsApproved { get; set; }


        /// <summary>
        /// سازنده برای پر کردن داده از یک ViewModel موجود.
        /// </summary>
        public WorkSummaryReportRow()
        {
            // مقادیر پیش‌فرض برای روزهای خالی
            this.EntryTimeShamsi = "00:00";
            this.ExitTimeShamsi = "00:00";
            this.TotalWorkDurationString = "00:00";
            //this.NetWorkDurationString = "00:00";
            //this.TardinessDurationString = "00:00";
            //this.LeavingEarlyDurationString = "00:00";
            //this.DailyOverTimeString = "00:00";
            //this.ShiftTypeString = "-";
            this.Description = "-";
        }

        /// <summary>
        /// کپی داده‌ها از WorkLogSummaryViewModel به WorkSummaryReportRow
        /// </summary>
        public WorkSummaryReportRow(WorkLogSummaryViewModel viewModel) : this()
        {
            this.FullName = viewModel.FullName;
            this.WorkDateShamsi = viewModel.WorkDateShamsi;
            // WorkDateGregorian را باید در هنگام ساخت از روی DateTime اصلی تنظیم کنید

            this.EntryTimeShamsi = viewModel.EntryTimeShamsi;
            this.ExitTimeShamsi = viewModel.ExitTimeShamsi;
            //this.ShiftTypeString = viewModel.ShiftTypeString;

            this.TotalWorkDurationString = viewModel.TotalWorkDurationString;
            this.Status = viewModel.Description;
            //this.NetWorkDurationString = viewModel.NetWorkDurationString;
            //this.TardinessDurationString = viewModel.TardinessDurationString;
            //this.LeavingEarlyDurationString = viewModel.LeavingEarlyDurationString;
            //this.DailyOverTimeString = viewModel.DailyOverTimeString;

            // تعیین وضعیت بر اساس داده‌ها
            //if (string.IsNullOrEmpty(viewModel.EntryTimeShamsi) && string.IsNullOrEmpty(viewModel.ExitTimeShamsi))
            //{
            //    this.Status = "فاقد تردد";
            //}
            //else if (string.IsNullOrEmpty(viewModel.EntryTimeShamsi) || string.IsNullOrEmpty(viewModel.ExitTimeShamsi))
            //{
            //    this.Status = "تردد ناقص";
            //}
            //else
            //{
            //    this.Status = "کامل";
            //}

            this.Description = viewModel.Description;
            //this.IsApproved = viewModel.IsApproved;
        }
    }
}
