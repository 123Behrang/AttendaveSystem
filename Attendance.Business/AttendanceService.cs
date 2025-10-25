// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using Attendance.Business.Helpers;
using Attendance.Data;
using Attendance.Data.Models;
using Attendance.Data.ViewModels;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Attendance.Business
{
    public class AttendanceService
    {
        private readonly DatabaseRepository _repository;
        public AttendanceService(DatabaseRepository repository)
        {
            _repository = repository;
        }

        public List<AttendanceLogViewModel> GetRecentLogViewModels(int limit)
        {
            var logs = _repository.GetRecentLogs(limit);

            return logs.Select(log =>
            {
                log.RecordTimeShamsi = PersianCalendarHelper.ToPersianDateString(log.RecordTime);
                log.VerifyModeString = MapVerifyModeToString(log.VerifyMode);
                log.InOutModeString = EnumHelper.GetInOutModeString(log.InOutMode);
                return log;
            }).ToList();
        }

        public (int totalInDevice, int newAdded) SyncAttendanceLogs(List<AttendanceLog> deviceLogs)
        {
            if (deviceLogs == null || !deviceLogs.Any())
            {
                return (0, 0);
            }
            int newAddedCount = _repository.AddAttendanceLogs(deviceLogs);
            return (deviceLogs.Count, newAddedCount);
        }

        private string MapVerifyModeToString(int mode)
        {
            switch (mode)
            {
                case 0: return "رمز عبور";
                case 1: return "اثر انگشت";
                case 2: return "کارت RFID";
                case 3: return "رمز عبور";
                case 15: return "چهره";
                default: return $"کد {mode}";
            }
        }

        private string MapInOutModeToString(int mode)
        {
            switch (mode)
            {
                case 0: return "ورود";
                case 1: return "خروج";
                default: return "نامشخص";
            }
        }

        /// <summary>
        /// پردازش ترددهای خام برای محاسبه و ذخیره گزارش کارکرد روزانه (WorkLogSummary).
        /// این متد باید برای یک بازه زمانی یا تمام ترددهای پردازش نشده اجرا شود.
        /// </summary>
        // Attendance.Business/AttendanceService.cs

        public (int TotalProcessed, int TotalSummariesCreated) ProcessRawLogsToWorkSummary()
        {
            Logger.Info("Starting full raw attendance logs reprocessing to create work summaries.");

            // 1. دریافت تمام ترددهای خام
            var allLogs = _repository.GetAllAttendanceLogs().ToList();

            // 2. گروه‌بندی ترددها بر اساس تاریخ کاری (Work Date) و کاربر (اصلاح منطق)
            var logsByDayAndUser = allLogs
                // استفاده از تابع کمکی جدید برای تعیین مرز شب
                .GroupBy(log => new { WorkDate = GetWorkDateFromLogTime(log.RecordTime), log.UserId })
                .OrderBy(g => g.Key.WorkDate)
                .ThenBy(g => g.Key.UserId);

            // 3. تعیین لیست روزهای کاری برای حذف گزارش‌های قدیمی
            var datesToReprocess = logsByDayAndUser.Select(g => g.Key.WorkDate).Distinct(); // تغییر به g.Key.WorkDate

            // 4. حذف گزارش‌های کارکرد موجود برای این روزها (Idempotency)
            _repository.DeleteExistingWorkLogsForReprocessing(datesToReprocess);

            int summariesCreated = 0;
            List<AttendanceLog> logsToUpdate = new List<AttendanceLog>();
            List<WorkLogSummary> summariesToSave = new List<WorkLogSummary>();

            foreach (var group in logsByDayAndUser)
            {
                var workDate = group.Key.WorkDate;
                var userId = group.Key.UserId;

                // 5. محاسبه گزارش کارکرد
                var (newSummary, usedLogs) = CalculateWorkLogSummary(userId, workDate, group.ToList());

                if (newSummary != null)
                {
                    summariesToSave.Add(newSummary);
                    logsToUpdate.AddRange(usedLogs);
                    summariesCreated++;
                }
            }

            // 6. ذخیره گروهی WorkLogSummary جدید و دریافت IDهای تولید شده
            var savedSummaries = _repository.SaveWorkLogSummariesBatch(summariesToSave);

            // 7. به‌روزرسانی WorkLogSummaryId در لاگ‌های استفاده شده (اصلاح منطق)
            foreach (var log in logsToUpdate)
            {
                // محاسبه WorkDate برای هر لاگ استفاده شده
                DateTime calculatedWorkDate = GetWorkDateFromLogTime(log.RecordTime);

                // یافتن SummaryId مرتبط (بر اساس WorkDate محاسبه شده و UserId)
                var matchingSummary = savedSummaries
                    .FirstOrDefault(s => s.UserId == log.UserId && s.WorkDate.Date == calculatedWorkDate.Date);

                if (matchingSummary != null)
                {
                    log.WorkLogSummaryId = matchingSummary.Id;
                    // ...
                }
                else
                {
                    log.WorkLogSummaryId = null;
                }
            }

            // 8. به‌روزرسانی تمام لاگ‌هایی که InOutMode و WorkLogSummaryId آنها تغییر کرده است.
            _repository.UpdateAttendanceLogsStatus(logsToUpdate);

            Logger.Info($"Finished full reprocessing. Created {summariesCreated} new work summaries.");
            return (allLogs.Count, summariesCreated);
        }
        /// <summary>
        /// تعیین تاریخ کاری واقعی بر اساس قوانین شیفت شب (تردد خروج تا 1:30 بامداد متعلق به روز کاری قبل است).
        /// </summary>
        private DateTime GetWorkDateFromLogTime(DateTime logTime)
        {
            // مرز شب برای تعیین تعلق به روز قبل: 01:30:00 بامداد
            TimeSpan endOfDayBoundary = new TimeSpan(1, 30, 0);

            // اگر زمان تردد بین 00:00:00 و 01:30:00 باشد، متعلق به روز کاری قبل است.
            if (logTime.TimeOfDay < endOfDayBoundary)
            {
                return logTime.Date.AddDays(-1).Date;
            }

            // در غیر این صورت (بعد از 01:30)، متعلق به روز کاری جاری است.
            return logTime.Date;
        }


        /// <summary>
        /// متد هسته: محاسبه WorkLogSummary از لیست تردد‌های خام یک روز.
        /// </summary>
        // Attendance.Business/AttendanceService.cs

        private (WorkLogSummary Summary, List<AttendanceLog> UsedLogs) CalculateWorkLogSummary(string userId, DateTime workDate, List<AttendanceLog> dayLogs)
        {
            var logs = dayLogs.OrderBy(l => l.RecordTime).ToList();
            var usedLogs = new List<AttendanceLog>();

            // نکته ۳: اطمینان از اینکه WorkDate فقط شامل تاریخ است.
            DateTime pureWorkDate = workDate.Date;

            // 1. پیدا کردن اولین تردد (ورود) و آخرین تردد (خروج) در گروهی که قبلاً مرزبندی شده‌اند.
            // تمامی ترددها در logs متعلق به یک WorkDate هستند.
            var entryLog = logs.FirstOrDefault(); // اولین تردد در گروه
            var exitLog = logs.LastOrDefault(); // آخرین تردد در گروه

            // مرز شروع شیفت (05:30:00)
            TimeSpan shiftStartTimeBoundary = ShiftRuleHelper.ENTRY_START_TIME;

            // اگر اولین تردد زودتر از 05:30 صبح باشد یا ورودی/خروجی موجود نباشد، تردد ناقص است.
            if (entryLog == null || exitLog == null || entryLog.RecordTime.TimeOfDay < shiftStartTimeBoundary)
            {
                // ... (بقیه منطق مدیریت حالت‌های تردد ناقص) ...

                // --- مدیریت حالت‌های تردد ناقص (منطق موجود) ---
                var partialSummary = new WorkLogSummary
                {
                    UserId = userId,
                    WorkDate = pureWorkDate,

                    EntryTime = entryLog?.RecordTime ?? workDate.Date,
                    ExitTime = exitLog?.RecordTime ?? workDate.Date,

                    ShiftType = (entryLog != null && entryLog.RecordTime.TimeOfDay < ShiftRuleHelper.MORNING_SHIFT_DETERMINATION_TIME)
                                 ? ShiftRuleHelper.MORNING_SHIFT_TYPE
                                 : ShiftRuleHelper.EVENING_SHIFT_TYPE,

                    TotalWorkDuration = TimeSpan.Zero,
                    TardinessDuration = TimeSpan.Zero,
                    LeavingEarlyDuration = TimeSpan.Zero,
                    DailyOverTime = TimeSpan.Zero,
                    IsApproved = false,
                    Description = "تردد ناقص",
                    IsManual = false
                };

                Logger.Warning($"Work summary created as 'تردد ناقص' for User:{userId} on {workDate.ToShortDateString()}.");
                usedLogs.AddRange(logs);
                return (partialSummary, usedLogs);
            }
            // ====================================================================
            // --- پایان مدیریت خطا ---
            // ====================================================================


            // اگر اولین و آخرین تردد معتبر باشند:
            TimeSpan workDuration = exitLog.RecordTime - entryLog.RecordTime;
            if (workDuration.TotalMinutes < ShiftRuleHelper.MIN_WORK_DURATION_MINUTES)
            {
                // اگر زمان حضور کمتر از حداقل مجاز (مثلاً ۱۰ دقیقه) باشد، آن را ناقص در نظر می‌گیریم
                // ... (منطق مشابه بالا برای تردد ناقص) ...
                var partialSummary = new WorkLogSummary
                {
                    // ... (پر کردن فیلدها) ...
                    UserId = userId,
                    WorkDate = pureWorkDate,
                    EntryTime = entryLog.RecordTime,
                    ExitTime = exitLog.RecordTime,
                    TotalWorkDuration = TimeSpan.Zero,
                    Description = "تردد ناقص",
                    IsManual = false
                };
                usedLogs.AddRange(logs);
                return (partialSummary, usedLogs);
            }

            entryLog.InOutMode = 1; // ورود (فرضی)
            exitLog.InOutMode = 0;  // خروج (فرضی)
            usedLogs.Add(entryLog);
            usedLogs.Add(exitLog);

            var totalDuration = workDuration;

            // 3. تعیین نوع شیفت و محاسبه تأخیر و تعجیل
            var entryTimeOfDay = entryLog.RecordTime.TimeOfDay;
            int shiftType = entryTimeOfDay < ShiftRuleHelper.MORNING_SHIFT_DETERMINATION_TIME
                                     ? ShiftRuleHelper.MORNING_SHIFT_TYPE // ورود قبل از 09:00 -> صبح
                                     : ShiftRuleHelper.EVENING_SHIFT_TYPE; // ورود بعد از 09:00 -> عصر

            var (standardStart, standardEnd) = ShiftRuleHelper.GetShiftStandardTimes(shiftType);

            // محاسبه تأخیر (Tardiness)
            TimeSpan tardiness = TimeSpan.Zero;
            // ورود از 05:30 است، تأخیر از زمان استاندارد شروع شیفت حساب می‌شود.
            if (entryTimeOfDay > standardStart)
            {
                tardiness = entryTimeOfDay - standardStart;
            }

            // محاسبه تعجیل (LeavingEarly)
            TimeSpan leavingEarly = TimeSpan.Zero;

            // نکته کلیدی: استاندارد خروج (standardEndTime) باید بر اساس تاریخ کاری تنظیم شود.
            DateTime standardEndTime = pureWorkDate.Add(standardEnd);

            // اگر شیفت عصر/شب باشد و استاندارد خروج (standardEnd) در روز بعد باشد، تاریخ را یک روز جلو می‌بریم.
            // (فرض بر این است که GetShiftStandardTimes زمان استاندارد پایان را به درستی تنظیم می‌کند)
            if (standardEnd < standardStart) // اگر زمان پایان از زمان شروع کمتر باشد (مثلاً 17:00 شروع و 01:30 پایان)
            {
                standardEndTime = pureWorkDate.AddDays(1).Add(standardEnd);
            }

            if (exitLog.RecordTime < standardEndTime)
            {
                leavingEarly = standardEndTime - exitLog.RecordTime;
            }


            // 4. ایجاد مدل گزارش کارکرد کامل
            var summary = new WorkLogSummary
            {
                UserId = userId,
                WorkDate = pureWorkDate, // فقط تاریخ
                EntryTime = entryLog.RecordTime,
                ExitTime = exitLog.RecordTime,
                ShiftType = shiftType,
                TotalWorkDuration = totalDuration,
                TardinessDuration = tardiness,
                LeavingEarlyDuration = leavingEarly,
                DailyOverTime = TimeSpan.Zero,
                IsApproved = false,
                Description = string.Empty,
                IsManual = false
            };

            Logger.Info($"Summary calculated for User:{userId} on {workDate.ToShortDateString()}. Shift:{shiftType}, Total Work:{totalDuration}");

            return (summary, usedLogs);
        }
        // Attendance.Business/AttendanceService.cs

        public string EmployeeFullName(string userId) => _repository.GetEmployeeFullName(userId);

        public List<WorkLogSummaryViewModel> GetWorkLogSummariesViewModel(DateTime? startDate = null, DateTime? endDate = null, string userIdFilter = null)
        {
            // در آینده فیلترهای تاریخ و کاربر به اینجا اضافه می‌شوند
            var start = startDate?.Date ?? DateTime.Now.AddDays(-30).Date;
            var end = endDate?.Date ?? DateTime.Now.Date;
            var summaries = _repository.GetFilteredWorkLogSummaries(start, end, userIdFilter);

            return summaries.Select(summary =>
            {
                // 1. واکشی نام کارمند و تبدیل تاریخ‌ها و زمان‌ها به قالب نمایش
                var fullName = _repository.GetEmployeeFullName(summary.UserId);

                return new WorkLogSummaryViewModel
                {
                    Id = summary.Id,
                    UserId = summary.UserId,
                    FullName = fullName,

                    // فرض بر وجود DateHelper و متدهای تبدیل است.
                    WorkDateShamsi = $"{PersianCalendarHelper.ToPersianDateDateString(summary.WorkDate)} - {PersianCalendarHelper.ToPersianDateTimeWeekday(summary.WorkDate)}",
                    EntryTimeShamsi = summary.EntryTime.ToString("HH:mm"),
                    ExitTimeShamsi = summary.ExitTime.ToString("HH:mm"),

                    //ShiftTypeString = summary.ShiftType == ShiftRuleHelper.MORNING_SHIFT_TYPE ? "صبح" : "عصر/شب",

                    // تبدیل TimeSpan به قالب HH:MM
                    TotalWorkDurationString = summary.TotalWorkDuration.ToString(@"hh\:mm"),
                    //NetWorkDurationString = summary.NetWorkDuration.ToString(@"hh\:mm"),
                    //TardinessDurationString = summary.TardinessDuration.ToString(@"hh\:mm"),
                    //LeavingEarlyDurationString = summary.LeavingEarlyDuration.ToString(@"hh\:mm"),
                    //DailyOverTimeString = summary.DailyOverTime.ToString(@"hh\:mm"),

                    //IsApproved = summary.IsApproved,
                    //IsManual = summary.IsManual,
                    Description = summary.Description,
                    WorkDate = summary.WorkDate
                };
            }).ToList();
        }

        // Attendance.Business/AttendanceService.cs (درون کلاس AttendanceService)
        /// <summary>
        /// ثبت یک تردد دستی جدید.
        /// </summary>
        public void AddManualLog(AttendanceLog log)
        {
            _repository.AddManualLog(log);
        }


        /// <summary>
        /// واکشی تمام لاگ‌های موجود (شامل لاگ‌های دستی) برای یک روز کاری و محاسبه‌ی مجدد Work Summary.
        /// </summary>
        public void RecalculateWorkSummaryForDay(string userId, DateTime workDate)
        {
            // 1. ترددها را در بازه‌ی زمانی مورد نیاز واکشی می‌کنیم.
            // (از WorkDate تا WorkDate + 1 Day, برای پوشش تردد شبانه تا 1:30 بامداد)
            var logsToReprocess = _repository.GetAttendanceLogsByDateRange(
                workDate.Date,
                workDate.Date.AddDays(1).Date.AddHours(1).AddMinutes(31) // تا 01:31 بامداد روز بعد
            ).Where(log => GetWorkDateFromLogTime(log.RecordTime) == workDate.Date && log.UserId == userId)
             .ToList();

            if (!logsToReprocess.Any())
            {
                // اگر هیچ ترددی پیدا نشد، ممکن است Work Summary باید حذف شود.
                _repository.DeleteExistingWorkLogForDay(userId, workDate.Date);
                return;
            }

            // 2. حذف Work Summary موجود برای این روز و کاربر (Idempotency)
            _repository.DeleteExistingWorkLogForDay(userId, workDate.Date);

            // 3. محاسبه‌ی مجدد
            // (ما از منطق ProcessRawLogsToWorkSummary تقلید می‌کنیم، اما فقط برای یک روز و کاربر)

            var logsByDayAndUser = logsToReprocess
                .GroupBy(log => new { WorkDate = GetWorkDateFromLogTime(log.RecordTime), log.UserId })
                .FirstOrDefault();

            if (logsByDayAndUser == null) return;

            // 4. فراخوانی متد هسته برای محاسبه
            var (newSummary, usedLogs) = CalculateWorkLogSummary(userId, workDate.Date, logsByDayAndUser.ToList());

            if (newSummary != null)
            {
                // 5. ذخیره‌ی Work Summary جدید
                var savedSummaries = _repository.SaveWorkLogSummariesBatch(new List<WorkLogSummary> { newSummary });

                // 6. به‌روزرسانی WorkLogSummaryId در لاگ‌های استفاده شده
                var savedSummary = savedSummaries.FirstOrDefault();
                if (savedSummary != null)
                {
                    foreach (var log in usedLogs)
                    {
                        log.WorkLogSummaryId = savedSummary.Id;
                    }
                    _repository.UpdateAttendanceLogsStatus(usedLogs);
                }
            }
        }
    }


}


