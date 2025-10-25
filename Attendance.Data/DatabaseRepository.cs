// این فایل در زمان 02:50 روز 14-10-2025 - نسخه 14 تولید شده است.
using Attendance.Data.Handlers;
using Attendance.Data.Models;
using Attendance.Data.ViewModels;
using Attendance.Data.Shared;

using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace Attendance.Data
{
    public class DatabaseRepository
    {
        #region Fields
        private readonly string _dbConnectionString;
        private readonly string _dbFilePath;
        #endregion

        #region Constructor
        public DatabaseRepository()
        {
            string myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string appFolderPath = Path.Combine(myDocumentsPath, "DakhmeApps", "AttPon");
            _dbFilePath = Path.Combine(appFolderPath, "Data.sql");
            _dbConnectionString = $"Data Source={_dbFilePath};Version=3;";

            SqlMapper.AddTypeHandler(new TimeSpanHandler());

            EnsureDatabaseExists(appFolderPath);
        }
        #endregion

        #region Database Initialization
        private void EnsureDatabaseExists(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (!File.Exists(_dbFilePath))
            {
                SQLiteConnection.CreateFile(_dbFilePath);
                InitializeTables();
                SeedInitialData();
            }
        }
        private void InitializeTables()
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();

                // 1. جدول Employees
                string createEmployeesTable = @"
        CREATE TABLE IF NOT EXISTS Employees (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId TEXT NOT NULL UNIQUE,
            FullName TEXT NOT NULL,
            NationalCode TEXT NULL,
            Department TEXT,
            ShiftId INTEGER NULL,
            Finger0Template TEXT NULL, Finger1Template TEXT NULL, Finger2Template TEXT NULL,
            Finger3Template TEXT NULL, Finger4Template TEXT NULL, Finger5Template TEXT NULL,
            Finger6Template TEXT NULL, Finger7Template TEXT NULL, Finger8Template TEXT NULL,
            Finger9Template TEXT NULL,
            IsActive INTEGER NOT NULL DEFAULT 1
        );";

                // 2. جدول Shifts
                string createShiftsTable = @"
        CREATE TABLE IF NOT EXISTS Shifts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ShiftName TEXT NOT NULL UNIQUE,
            ExpectedStartTime TEXT,
            ExpectedEndTime TEXT,
            ExpectedDurationHours REAL NOT NULL
        );";

                // 3. جدول AttendanceLogs (تردد خام) - نام جدول تصحیح شد
                string createLogsTable = @"
        CREATE TABLE IF NOT EXISTS AttendanceLogs (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId TEXT NOT NULL,
            RecordTime DATETIME NOT NULL,
            VerifyMode INTEGER NOT NULL,
            InOutMode INTEGER NOT NULL,
            ProcessingStatus INTEGER NOT NULL DEFAULT 0,
            WorkLogSummaryId INTEGER NULL,
            FOREIGN KEY(WorkLogSummaryId) REFERENCES WorkLogSummary(Id)
        );";

                // 4. جدول WorkLogSummary (گزارش کارکرد)
                string createWorkLogsTable = @"
        CREATE TABLE IF NOT EXISTS WorkLogSummary (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId TEXT NOT NULL,
            WorkDate DATE NOT NULL,
            EntryTime DATETIME NOT NULL,
            ExitTime DATETIME NOT NULL,
            ShiftType INTEGER NOT NULL,
            TotalWorkDuration TEXT NOT NULL,
            TardinessDuration TEXT NOT NULL,
            LeavingEarlyDuration TEXT NOT NULL,
            DailyOverTime TEXT NOT NULL,
            IsApproved INTEGER NOT NULL DEFAULT 0,
            Description TEXT,
            IsManual INTEGER NOT NULL DEFAULT 0,
            UNIQUE (UserId, WorkDate) 
        );";

                // اجرای کوئری‌ها
                connection.Execute(createEmployeesTable);
                connection.Execute(createShiftsTable);
                connection.Execute(createLogsTable);      // اجرای AttendanceLogs
                connection.Execute(createWorkLogsTable);  // اجرای WorkLogSummary
            }
        }
        private void AddMissingColumnsToAttendanceLog(SQLiteConnection connection)
        {
            // بررسی و افزودن ستون ProcessingStatus
            var processingStatusCheck = connection.Query<int>(
                "SELECT COUNT(1) FROM pragma_table_info('AttendanceLog') WHERE name='ProcessingStatus';"
            ).Single();

            if (processingStatusCheck == 0)
            {
                connection.Execute("ALTER TABLE AttendanceLog ADD COLUMN ProcessingStatus INTEGER NOT NULL DEFAULT 0;");
                Logger.Warning("Added missing column 'ProcessingStatus' to AttendanceLog.");
            }

            // بررسی و افزودن ستون WorkLogSummaryId
            var workLogIdCheck = connection.Query<int>(
                "SELECT COUNT(1) FROM pragma_table_info('AttendanceLog') WHERE name='WorkLogSummaryId';"
            ).Single();

            if (workLogIdCheck == 0)
            {
                // در SQLite، فیلدهای NULLable را بدون DEFAULT اضافه می‌کنیم.
                connection.Execute("ALTER TABLE AttendanceLog ADD COLUMN WorkLogSummaryId INTEGER NULL;");
                Logger.Warning("Added missing column 'WorkLogSummaryId' to AttendanceLog.");
            }
        }

        private void SeedInitialData()
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                string sql = "INSERT OR IGNORE INTO Shifts (ShiftName, ExpectedStartTime, ExpectedEndTime, ExpectedDurationHours) VALUES (@ShiftName, @ExpectedStartTime, @ExpectedEndTime, @ExpectedDurationHours);";

                var shifts = new List<Shift>
                {
                    new Shift { ShiftName = Constants.Shift.Floating, ExpectedStartTime = new TimeSpan(5, 0, 0), ExpectedEndTime = new TimeSpan(2, 0, 0).Add(TimeSpan.FromDays(1)), ExpectedDurationHours = 8 },
                    new Shift { ShiftName = Constants.Shift.KitchenMorning, ExpectedStartTime = new TimeSpan(6, 30, 0), ExpectedEndTime = new TimeSpan(15, 30, 0), ExpectedDurationHours = 8.5 },
                    new Shift { ShiftName = Constants.Shift.KitchenEvening, ExpectedStartTime = new TimeSpan(14, 30, 0), ExpectedEndTime = new TimeSpan(23, 0, 0), ExpectedDurationHours = 8.5 },
                    new Shift { ShiftName = Constants.Shift.BarMorning, ExpectedStartTime = new TimeSpan(6, 30, 0), ExpectedEndTime = new TimeSpan(15, 30, 0), ExpectedDurationHours = 8.5 },
                    new Shift { ShiftName = Constants.Shift.BarEvening, ExpectedStartTime = new TimeSpan(14, 30, 0), ExpectedEndTime = new TimeSpan(23, 0, 0), ExpectedDurationHours = 8.5 },
                };

                connection.Execute(sql, shifts);
            }
        }
        #endregion

        #region Employee Management
        public IEnumerable<Employee> GetAllEmployees()
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                return connection.Query<Employee>("SELECT * FROM Employees ORDER BY FullName");
            }
        }

        public Employee GetEmployee(int id)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                return connection.QuerySingleOrDefault<Employee>("SELECT * FROM Employees WHERE Id = @Id", new { Id = id });
            }
        }

        public bool DoesUserIdExist(string userId)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = "SELECT COUNT(1) FROM Employees WHERE UserId = @UserId";
                return connection.ExecuteScalar<int>(sql, new { UserId = userId }) > 0;
            }
        }

        public int AddEmployee(Employee employee)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = @"
                INSERT INTO Employees (UserId, FullName, NationalCode, Department, ShiftId, IsActive) 
                VALUES (@UserId, @FullName, @NationalCode, @Department, @ShiftId, @IsActive); 
                SELECT last_insert_rowid();";
                return connection.ExecuteScalar<int>(sql, employee);
            }
        }

        public bool UpdateEmployee(Employee employee)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = @"
                UPDATE Employees SET 
                    UserId = @UserId, FullName = @FullName, NationalCode = @NationalCode,
                    Department = @Department, ShiftId = @ShiftId, IsActive = @IsActive,
                    Finger0Template = @Finger0Template, Finger1Template = @Finger1Template, Finger2Template = @Finger2Template,
                    Finger3Template = @Finger3Template, Finger4Template = @Finger4Template, Finger5Template = @Finger5Template,
                    Finger6Template = @Finger6Template, Finger7Template = @Finger7Template, Finger8Template = @Finger8Template,
                    Finger9Template = @Finger9Template
                WHERE Id = @Id";
                return connection.Execute(sql, employee) > 0;
            }
        }

        public IEnumerable<Employee> SearchEmployees(string searchTerm)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = "SELECT * FROM Employees WHERE FullName LIKE @SearchTerm OR UserId LIKE @SearchTerm ORDER BY FullName";
                return connection.Query<Employee>(sql, new { SearchTerm = $"%{searchTerm}%" });
            }
        }

        public AttendanceLog GetLastLogForUser(string userId)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = "SELECT * FROM AttendanceLogs WHERE UserId = @UserId ORDER BY RecordTime DESC LIMIT 1";
                return connection.QuerySingleOrDefault<AttendanceLog>(sql, new { UserId = userId });
            }
        }
        #endregion

        #region Shift Management
        public IEnumerable<Shift> GetAllShifts()
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                return connection.Query<Shift>("SELECT * FROM Shifts");
            }
        }
        #endregion

        #region Attendance Log Management

        /// <summary>
        /// دریافت لیست ترددهای ثبت شده (AttendanceLog) در یک بازه زمانی مشخص.
        /// (برای محاسبه‌ی مجدد کارکرد یک روز خاص، شامل ترددهای شبانه)
        /// </summary>
        /// <param name="startDate">شروع بازه (شامل تاریخ و ساعت)</param>
        /// <param name="endDate">پایان بازه (شامل تاریخ و ساعت)</param>
        /// <returns>لیست لاگ‌های موجود در بازه.</returns>
        public List<AttendanceLog> GetAttendanceLogsByDateRange(DateTime startDate, DateTime endDate)
        {
            // RecordTime از نوع DATETIME ذخیره شده و مقایسه‌ی مستقیم آن در SQLite با پارامترهای DateTime ارسال شده توسط Dapper دقیق است.
            var sql = "SELECT * FROM AttendanceLogs WHERE RecordTime >= @StartDate AND RecordTime <= @EndDate ORDER BY RecordTime ASC;";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                // Dapper به صورت خودکار RecordTime را به DateTime نگاشت می‌کند.
                return connection.Query<AttendanceLog>(sql, new { StartDate = startDate, EndDate = endDate }).ToList();
            }
        }

        // Attendance.Data/DatabaseRepository.cs (در بخش #region Attendance Log Management)

        /// <summary>
        /// ثبت یک رکورد تردد دستی جدید در جدول AttendanceLogs.
        /// VerifyMode = 999 برای تمایز تردد دستی استفاده می‌شود.
        /// </summary>
        /// <param name="log">شیء AttendanceLog شامل UserId, RecordTime, InOutMode.</param>
        /// <returns>شناسه‌ی (Id) رکورد جدید.</returns>
        public int AddManualLog(AttendanceLog log)
        {
            // تنظیم متغیرهای داخلی مورد نیاز برای لاگ دستی
            const int MANUAL_LOG_VERIFY_MODE = 999;
            log.VerifyMode = MANUAL_LOG_VERIFY_MODE;
            log.ProcessingStatus = 0;    // باید مجدداً پردازش شود
            log.WorkLogSummaryId = null; // برای اطمینان از پردازش مجدد، WorkLogSummaryId باید Null باشد

            // کوئری INSERT متناسب با ساختار جدول AttendanceLogs شما
            var sql = @"
                INSERT INTO AttendanceLogs (UserId, RecordTime, VerifyMode, InOutMode, ProcessingStatus, WorkLogSummaryId) 
                VALUES (@UserId, @RecordTime, @VerifyMode, @InOutMode, @ProcessingStatus, @WorkLogSummaryId);
                SELECT last_insert_rowid();";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                // Dapper پارامترها را از شیء 'log' نگاشت و اجرا می‌کند.
                return connection.Query<int>(sql, log).Single();
            }
        }

        /// <summary>
        /// حذف گزارش کارکرد روزانه (WorkLogSummary) موجود برای یک کاربر و روز کاری خاص.
        /// همچنین WorkLogSummaryId را از لاگ‌های مرتبط پاک می‌کند.
        /// </summary>
        public void DeleteExistingWorkLogForDay(string userId, DateTime workDate)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    // 1. ابتدا شناسه (Id) Work Summary موجود را پیدا می‌کنیم.
                    // توجه: از strftime برای مقایسه‌ی دقیق WorkDate (فقط تاریخ) استفاده می‌کنیم.
                    var dateParam = workDate.Date.ToString("yyyy-MM-dd");
                    var summary = connection.QuerySingleOrDefault<WorkLogSummary>(
                        "SELECT Id FROM WorkLogSummary WHERE UserId = @UserId AND strftime('%Y-%m-%d', WorkDate) = @WorkDate;",
                        new { UserId = userId, WorkDate = dateParam },
                        transaction: transaction // استفاده از تراکنش
                    );

                    if (summary != null)
                    {
                        // 2. پاک کردن WorkLogSummaryId در AttendanceLogs مرتبط
                        connection.Execute(
                            "UPDATE AttendanceLogs SET WorkLogSummaryId = NULL WHERE WorkLogSummaryId = @SummaryId;",
                            new { SummaryId = summary.Id },
                            transaction: transaction
                        );

                        // 3. حذف رکورد WorkLogSummary
                        connection.Execute(
                            "DELETE FROM WorkLogSummary WHERE Id = @SummaryId;",
                            new { SummaryId = summary.Id },
                            transaction: transaction
                        );
                    }

                    // 4. commit کردن تغییرات
                    transaction.Commit();
                }
            }
        }
        public WorkLogSummary GetWorkLogSummary(string userId, DateTime workDate)
        {
            // این متد برای بررسی وجود گزارش کارکرد برای یک روز/کارمند خاص قبل از محاسبه لازم است.
            var sql = "SELECT * FROM WorkLogSummary WHERE UserId = @UserId AND WorkDate = @WorkDate;";
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                return connection.QuerySingleOrDefault<WorkLogSummary>(sql, new { UserId = userId, WorkDate = workDate.Date });
            }
        }

        public int SaveWorkLogSummary(WorkLogSummary summary)
        {
            // اگر Id دارد -> Update، در غیر این صورت -> Insert (برای ثبت/ویرایش دستی)
            if (summary.Id > 0)
            {
                var sql = @"UPDATE WorkLogSummary SET 
                    EntryTime = @EntryTime, ExitTime = @ExitTime, TotalWorkDuration = @TotalWorkDuration, 
                    TardinessDuration = @TardinessDuration, LeavingEarlyDuration = @LeavingEarlyDuration, 
                    DailyOverTime = @DailyOverTime, IsApproved = @IsApproved, Description = @Description,
                    ShiftType = @ShiftType, IsManual = @IsManual
                    WHERE Id = @Id;";
                using (var connection = new SQLiteConnection(_dbConnectionString))
                {
                    return connection.Execute(sql, summary);
                }
            }
            else
            {
                var sql = @"INSERT INTO WorkLogSummary (UserId, WorkDate, EntryTime, ExitTime, ShiftType, 
                    TotalWorkDuration, TardinessDuration, LeavingEarlyDuration, DailyOverTime, 
                    IsApproved, Description, IsManual) 
                    VALUES (@UserId, @WorkDate, @EntryTime, @ExitTime, @ShiftType, 
                    @TotalWorkDuration, @TardinessDuration, @LeavingEarlyDuration, @DailyOverTime, 
                    @IsApproved, @Description, @IsManual);
                    SELECT last_insert_rowid();"; // Dapper برای دریافت Id جدید
                using (var connection = new SQLiteConnection(_dbConnectionString))
                {
                    return connection.Query<int>(sql, summary).Single();
                }
            }
        }
        public IEnumerable<AttendanceLogViewModel> GetRecentLogs(int limit)
        {
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                string sql = @"
                SELECT
                    l.UserId,
                    COALESCE(e.FullName, 'کاربر ثبت نشده') AS FullName,
                    l.RecordTime,
                    l.VerifyMode,
                    l.InOutMode 
                FROM AttendanceLogs l
                LEFT JOIN Employees e ON l.UserId = e.UserId
                ORDER BY l.RecordTime DESC
                LIMIT @Limit";
                return connection.Query<AttendanceLogViewModel>(sql, new { Limit = limit });
            }
        }

        public int AddAttendanceLogs(List<AttendanceLog> logs)
        {
            if (logs == null || !logs.Any()) return 0;

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                var existingLogs = connection.Query<DateTime>("SELECT RecordTime FROM AttendanceLogs").ToHashSet();
                var newLogs = logs.Where(log => !existingLogs.Contains(log.RecordTime)).ToList();

                if (newLogs.Any())
                {
                    string sql = "INSERT INTO AttendanceLogs (UserId, RecordTime, VerifyMode, InOutMode) VALUES (@UserId, @RecordTime, @VerifyMode, @InOutMode)";
                    return connection.Execute(sql, newLogs);
                }
                return 0;
            }
        }
        public IEnumerable<AttendanceLog> GetAllUnprocessedLogs()
        {
            // اگر WorkLogSummaryId خالی یا 0 باشد، یعنی لاگ خام است و نیاز به بررسی دارد.
            // اگر ProcessingStatus = 0 باشد، یعنی هنوز پردازش نشده.
            var sql = @"
                SELECT * FROM AttendanceLogs 
                WHERE WorkLogSummaryId IS NULL OR WorkLogSummaryId = 0 OR ProcessingStatus = 0 
                ORDER BY RecordTime ASC;";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                return connection.Query<AttendanceLog>(sql);
            }
        }
        //public void UpdateAttendanceLogsStatus(List<AttendanceLog> logs)
        //{
        //    if (logs == null || !logs.Any()) return;

        //    // نکته ۱: اضافه کردن InOutMode به فیلدهای قابل به‌روزرسانی
        //    var sql = @"UPDATE AttendanceLogs -- تصحیح نام جدول
        //        SET ProcessingStatus = @ProcessingStatus, 
        //            WorkLogSummaryId = @WorkLogSummaryId,
        //            InOutMode = @InOutMode 
        //        WHERE Id = @Id;";

        //    using (var connection = new SQLiteConnection(_dbConnectionString))
        //    {
        //        connection.Open();

        //        using (var transaction = connection.BeginTransaction())
        //        {
        //            // اجرای دسته‌ای به‌روزرسانی (Batch Update)
        //            connection.Execute(sql, logs, transaction: transaction);

        //            transaction.Commit();
        //        }
        //    }
        //}

        /// <summary>
        /// نام کامل کارمند را بر اساس کد کاربری (UserId: string) از جدول Employees واکشی می‌کند.
        /// </summary>
        public string GetEmployeeFullName(string userId)
        {
            // UserId در جدول Employees و WorkLogSummary از نوع TEXT است.
            var sql = "SELECT FullName FROM Employees WHERE UserId = @UserId;";
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                return connection.QuerySingleOrDefault<string>(sql, new { UserId = userId });
            }
        }

        /// <summary>
        /// تمام رکوردهای گزارش کارکرد نهایی (WorkLogSummary) را واکشی می‌کند.
        /// </summary>
        public IEnumerable<WorkLogSummary> GetAllWorkLogSummaries()
        {
            var sql = "SELECT * FROM WorkLogSummary ORDER BY WorkDate DESC, UserId ASC;";
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                // Dapper به صورت خودکار داده‌های DB را به مدل WorkLogSummary نگاشت می‌کند.
                return connection.Query<WorkLogSummary>(sql);
            }
        }

        /// <summary>
        /// تمام ترددهای خام را برمی‌گرداند (برای پردازش کامل).
        /// </summary>
        public IEnumerable<AttendanceLog> GetAllAttendanceLogs()
        {
            // از آنجایی که دیگر از ProcessingStatus استفاده نمی‌کنیم، تمام رکوردها را می‌گیریم.
            var sql = "SELECT * FROM AttendanceLogs ORDER BY RecordTime ASC;";
            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                return connection.Query<AttendanceLog>(sql);
            }
        }

        /// <summary>
        /// حذف گزارش‌های کارکرد و پاک کردن کلیدهای خارجی (WorkLogSummaryId) در AttendanceLogs
        /// برای روزهایی که قرار است مجدداً پردازش شوند.
        /// </summary>
        public void DeleteExistingWorkLogsForReprocessing(IEnumerable<DateTime> workDates)
        {
            if (!workDates.Any()) return;

            var dateParameters = workDates.Select(d => d.Date.ToString("yyyy-MM-dd")).Distinct().ToList();

            // 1. پاک کردن WorkLogSummaryId در AttendanceLogs
            var updateLogsSql = @"
        UPDATE AttendanceLogs 
        SET WorkLogSummaryId = NULL  -- InOutMode = NULL حذف شد!
        WHERE EXISTS (
            SELECT 1 FROM WorkLogSummary 
            WHERE WorkLogSummary.Id = AttendanceLogs.WorkLogSummaryId 
            AND strftime('%Y-%m-%d', WorkLogSummary.WorkDate) IN @DateParameters
        );";

            // 2. حذف رکوردهای WorkLogSummary
            var deleteSummarySql = @"
        DELETE FROM WorkLogSummary 
        WHERE strftime('%Y-%m-%d', WorkDate) IN @DateParameters;";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    connection.Execute(updateLogsSql, new { DateParameters = dateParameters }, transaction: transaction);
                    connection.Execute(deleteSummarySql, new { DateParameters = dateParameters }, transaction: transaction);

                    transaction.Commit();
                }
            }
        }
        /// <summary>
        /// به‌روزرسانی وضعیت پردازشی (WorkLogSummaryId و InOutMode) لیست ترددها.
        /// </summary>
        public void UpdateAttendanceLogsStatus(List<AttendanceLog> logs)
        {
            if (logs == null || !logs.Any()) return;

            // نکته: حذف ProcessingStatus از کوئری به‌روزرسانی (اگرچه در مدل وجود دارد، در اینجا نادیده گرفته می‌شود)
            var sql = @"UPDATE AttendanceLogs
                SET WorkLogSummaryId = @WorkLogSummaryId,
                    InOutMode = @InOutMode 
                WHERE Id = @Id;";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.Execute(sql, logs, transaction: transaction);

                    transaction.Commit();
                }
            }
        }
        /// <summary>
        /// ذخیره گروهی گزارش‌های کارکرد و بازگرداندن آن‌ها با شناسه (Id) تولید شده توسط دیتابیس.
        /// </summary>
        public List<WorkLogSummary> SaveWorkLogSummariesBatch(List<WorkLogSummary> summaries)
        {
            if (!summaries.Any()) return new List<WorkLogSummary>();

            var insertSql = @"
        INSERT INTO WorkLogSummary (
            UserId, WorkDate, EntryTime, ExitTime, ShiftType, TotalWorkDuration, 
            TardinessDuration, LeavingEarlyDuration, DailyOverTime, IsApproved, Description, IsManual
        )
        VALUES (
            @UserId, @WorkDate, @EntryTime, @ExitTime, @ShiftType, @TotalWorkDuration, 
            @TardinessDuration, @LeavingEarlyDuration, @DailyOverTime, @IsApproved, @Description, @IsManual
        );";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    connection.Execute(insertSql, summaries, transaction: transaction);
                    transaction.Commit();
                }

                // واکشی رکوردهای ذخیره شده برای دریافت IDهای تولید شده: استفاده از strftime در WHERE
                var savedSummaries = connection.Query<WorkLogSummary>(
                    @"
            SELECT * FROM WorkLogSummary 
            WHERE strftime('%Y-%m-%d', WorkDate) IN @Dates 
            AND UserId IN @UserIds;",
                    new
                    {
                        // ارسال پارامترها به صورت رشته‌های تاریخ تمیز
                        Dates = summaries.Select(s => s.WorkDate.Date.ToString("yyyy-MM-dd")).Distinct().ToList(),
                        UserIds = summaries.Select(s => s.UserId).Distinct().ToList()
                    }
                ).ToList();

                return savedSummaries;
            }
        }
        #endregion

        public IEnumerable<WorkLogSummary> GetFilteredWorkLogSummaries(DateTime startDate, DateTime endDate, string userIdFilter = null)
        {
            var sql = "SELECT * FROM WorkLogSummary WHERE WorkDate >= @StartDate AND WorkDate <= @EndDate ";

            if (!string.IsNullOrEmpty(userIdFilter))
            {
                sql += " AND UserId = @UserIdFilter ";
            }

            sql += " ORDER BY WorkDate DESC, UserId ASC;";

            using (var connection = new SQLiteConnection(_dbConnectionString))
            {
                connection.Open();
                return connection.Query<WorkLogSummary>(sql, new
                {
                    StartDate = startDate.Date.ToString("yyyy-MM-dd"), // فقط تاریخ
                    EndDate = endDate.Date.ToString("yyyy-MM-dd"),     // فقط تاریخ
                    UserIdFilter = userIdFilter
                });
            }
        }
    }
}

