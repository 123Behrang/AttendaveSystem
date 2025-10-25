// این فایل در زمان 04:15 روز 14-10-2025 - نسخه 20 تولید شده است.
using Attendance.Business;
using Attendance.Data;
using Attendance.Data.Models;
using Attendance.Data.ViewModels;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Attendance.UI
{
    #region Main Form Class

    public partial class MainForm : Form
    {
        #region Fields & Services

        private readonly DatabaseRepository _dbRepository;
        private readonly ConfigManager _configManager;
        private readonly DeviceService _deviceService;
        private readonly EmployeeService _employeeService;
        private readonly AttendanceService _attendanceService;
        private readonly ImageService _imageService;
        private readonly ExcelReportService _excelReportService;

        private List<WorkLogSummaryViewModel> _allWorkSummaries;
        // --- کنترل‌های جدید برای تب گزارشات ---
        //private System.Windows.Forms.DateTimePicker dtpStartDate;
        //private System.Windows.Forms.DateTimePicker dtpEndDate;
        //private PersianCalendar.WinForms.PersianDatePicker dtpStartDate; // نوع جدید
        //private FarsiLibrary.Win.Controls.FADatePicker dtpStartDate;
        //private FarsiLibrary.Win.Controls.FADatePicker dtpEndDate;
        ////private PersianDatePicker dtpEndDate;   // نوع جدید
        private System.Windows.Forms.Panel panelReportsTop;
        private System.Windows.Forms.Label labelStartDate;
        private System.Windows.Forms.Label labelEndDate;
        #endregion

        #region Constructor & Core Form Events

        public MainForm(string userRole)
        {
            InitializeComponent();

            //Application.CurrentCulture = new CultureInfo("fa-IR");
            startDateTimePicker.Format = DateTimePickerFormat.Custom;
            startDateTimePicker.CustomFormat = Application.CurrentCulture.DateTimeFormat.ShortDatePattern;

            endDateTimePicker.Format = DateTimePickerFormat.Custom;
            endDateTimePicker.CustomFormat = Application.CurrentCulture.DateTimeFormat.ShortDatePattern;

            this.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);

            _configManager = ConfigManager.Instance;
            _dbRepository = new DatabaseRepository();
            _deviceService = new DeviceService();
            _imageService = new ImageService();
            _employeeService = new EmployeeService(_dbRepository, _imageService);
            _attendanceService = new AttendanceService(_dbRepository);
            _attendanceService = new AttendanceService(_dbRepository);
            _excelReportService = new ExcelReportService(_attendanceService); // اضافه کردن سرویس جدید

            if (userRole != "Developer")
            {
                tabControlMain.TabPages.Remove(tabPageLogs);
                btnFetchDeviceDataForLog.Visible = false;
            }

            Logger.OnLogAdded += Logger_OnLogAdded;
        }

        private void btnExportWorkSummary_Click(object sender, EventArgs e)
        {
            try
            {

                // 1. دریافت مقادیر فیلتر برای سرویس اکسل
                DateTime startDate = startDateTimePicker.Value.Date;
                DateTime endDate = endDateTimePicker.Value.Date;
                //DateTime startDate = DateTime.Now;
                //DateTime endDate = DateTime.Now;
                string userId = string.IsNullOrEmpty(txtSearchEmployeeWorkLog.Text) ? null : txtSearchEmployeeWorkLog.Text;

                if (string.IsNullOrWhiteSpace(txtSearchEmployeeWorkLog.Text))
                {
                    throw (new Exception("\"یک کد کاربری برای تولید گزارش وارد کنید.\""));
                }

                // 2. تولید فایل
                string filePath = _excelReportService.GenerateWorkSummaryReport(startDate, endDate, userId);
                // 2. باز کردن محل ذخیره فایل برای کاربر
                MessageBox.Show($"گزارش با موفقیت در مسیر زیر ذخیره شد:\n{filePath}", "خروجی اکسل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start("explorer.exe", Path.GetDirectoryName(filePath));
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to generate Excel report.", ex);
                MessageBox.Show("خطا در تولید فایل اکسل.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeneralExportWorkSummary_Click(object sender, EventArgs e)
        {
            try
            {

                // 1. دریافت مقادیر فیلتر برای سرویس اکسل
                DateTime startDate = startDateTimePicker.Value.Date;
                DateTime endDate = endDateTimePicker.Value.Date;
                //DateTime startDate = DateTime.Now;
                //DateTime endDate = DateTime.Now;

                // 2. تولید فایل
                string filePath = _excelReportService.GenerateGeneralWorkSummaryReport(startDate, endDate, _employeeService.GetAllEmployees().Select(e => e.UserId));
                // 2. باز کردن محل ذخیره فایل برای کاربر
                MessageBox.Show($"گزارش ها با موفقیت در مسیر زیر ذخیره شد:\n{filePath}", "خروجی اکسل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start("explorer.exe", filePath);
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to generate Excel report.", ex);
                MessageBox.Show("خطا در تولید فایل اکسل.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Logger.Info("Main form loaded. Reading settings...");

            txtIP.Text = _configManager.GetSetting("DEVICE_IP") ?? "192.168.1.201";
            txtPort.Text = _configManager.GetSetting("DEVICE_PORT") ?? "4370";

            string isLoggingEnabled = _configManager.GetSetting("ENABLE_LOGGING") ?? "true";
            chkEnableLogging.Checked = bool.Parse(isLoggingEnabled);

            string showInOutMode = _configManager.GetSetting("SHOW_IN_OUT_MODE") ?? "true";
            chkShowInOutMode.Checked = bool.Parse(showInOutMode);

            if (tabControlMain.TabPages.Contains(tabPageLogs))
            {
                LoadLogFiles();
            }

            cmbLogCount.Items.AddRange(new object[] { "10", "50", "100", "1000" });
            cmbLogCount.SelectedItem = "100";

            UpdateConnectionStatusUI();
            Logger.Info("Settings loaded successfully.");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Logger.Info("Application is closing.");
            if (_deviceService.IsConnected)
            {
                Logger.Warning("Disconnecting from device due to application close.");
                _deviceService.Disconnect();
            }

            Logger.OnLogAdded -= Logger_OnLogAdded;
        }

        private void UpdateConnectionStatusUI()
        {
            bool isConnected = _deviceService.IsConnected;
            lblConnectionStatus.Text = isConnected ? "متصل شده" : "عدم اتصال";
            lblConnectionStatus.ForeColor = isConnected ? Color.DarkGreen : Color.DarkRed;
            lblStatus.Text = isConnected ? "اتصال به دستگاه برقرار است." : "ارتباط با دستگاه قطع است.";
            lblStatus.ForeColor = isConnected ? Color.Green : Color.Red;

            btnConnect.Enabled = !isConnected;
            btnDisconnect.Enabled = isConnected;
            txtIP.Enabled = !isConnected;
            txtPort.Enabled = !isConnected;

            groupBoxDeviceActions.Visible = isConnected;
            groupBoxDeviceInfo.Visible = isConnected;

            btnSyncFromDevice.Enabled = isConnected;
            btnSyncAllBiometrics.Enabled = isConnected;
            btnSyncLogsFromDevice.Enabled = isConnected;
        }

        #endregion

        #region Device Tab

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            if (!int.TryParse(txtPort.Text.Trim(), out int port))
            {
                MessageBox.Show("پورت وارد شده معتبر نیست.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            btnDisconnect.Enabled = false;
            txtIP.Enabled = false;
            txtPort.Enabled = false;
            lblStatus.Text = "در حال تلاش برای اتصال...";
            lblStatus.ForeColor = Color.Orange;
            this.UseWaitCursor = true;

            await Task.Delay(10);

            _configManager.SaveSetting("DEVICE_IP", ip);
            _configManager.SaveSetting("DEVICE_PORT", port.ToString());
            Logger.Info($"Attempting to connect to device at {ip}:{port}");

            var (success, message) = await Task.Run(() => _deviceService.Connect(ip, port));

            if (success) Logger.Info($"Connection successful. Message: {message}");
            else Logger.Error($"Connection failed. Message: {message}");

            this.UseWaitCursor = false;
            UpdateConnectionStatusUI();

            if (_deviceService.IsConnected)
            {
                await RefreshDeviceInfoAsync();
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _deviceService.Disconnect();
            Logger.Warning("Disconnected from device by user.");
            UpdateConnectionStatusUI();
        }

        private async void btnRefreshInfo_Click(object sender, EventArgs e)
        {
            await RefreshDeviceInfoAsync();
        }

        private async Task RefreshDeviceInfoAsync()
        {
            lblStatus.Text = "در حال دریافت اطلاعات از دستگاه...";
            Logger.Info("Refreshing device info...");
            this.UseWaitCursor = true;

            var (success, info, message) = await Task.Run(() => _deviceService.GetDeviceStatusInfo());

            this.UseWaitCursor = false;
            if (success)
            {
                lblDeviceName.Text = info.DeviceName;
                lblFirmware.Text = info.FirmwareVersion;
                lblDeviceTime.Text = PersianCalendarHelper.ToPersianDateString(info.DeviceTime);
                lblUserCount.Text = $"{info.UserCount} کاربر ({info.AdminCount} مدیر)";
                lblLogCount.Text = $"{info.LogCount} رکورد";
                lblFingerprintCount.Text = $"{info.FingerprintCount} اثر انگشت";
                lblStatus.Text = "اطلاعات دستگاه با موفقیت بروز شد.";
                Logger.Info("Device info refreshed successfully.");
            }
            else
            {
                lblStatus.Text = "خطا در بروزرسانی اطلاعات.";
                Logger.Error($"Failed to refresh device info: {message}");
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSyncTime_Click(object sender, EventArgs e)
        {
            Logger.Info("User initiated time synchronization.");
            var (success, message) = _deviceService.SyncTime();
            MessageBox.Show(message, success ? "موفق" : "خطا", MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void btnRestartDevice_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("آیا از راه اندازی مجدد دستگاه مطمئن هستید؟", "تاییدیه",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                Logger.Warning("User initiated device restart.");
                var (success, message) = _deviceService.RestartDevice();
                MessageBox.Show(message, success ? "موفق" : "خطا", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                UpdateConnectionStatusUI();
            }
        }

        private void btnGetDeviceInfo_Click(object sender, EventArgs e)
        {
            Logger.Info("User requested device info.");
            var (success, message) = _deviceService.GetDeviceInfo();
            MessageBox.Show(message, "اطلاعات دستگاه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnFetchDeviceDataForLog_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "در حال خواندن اطلاعات خام از دستگاه...";
            Logger.Info("User initiated raw data fetch from device for logging.");
            btnFetchDeviceDataForLog.Enabled = false;
            this.UseWaitCursor = true;

            await Task.Run(() =>
            {
                var usersResult = _deviceService.GetAllUsersFromDevice();
                if (usersResult.Success)
                {
                    Logger.Info($"Successfully fetched {usersResult.Users.Count} users.");
                    foreach (var user in usersResult.Users)
                        Logger.Error(
                            $"[RAW USER] UserId: {user.UserId}, Name: {user.Name}, Privilege: {user.Privilege}, Enabled: {user.IsEnabled}");
                }
                else
                {
                    Logger.Error($"Failed to fetch users from device. Message: {usersResult.Message}");
                }

                var logsResult = _deviceService.GetAttendanceLogsFromDevice();
                if (logsResult.Success)
                {
                    Logger.Info($"Successfully fetched {logsResult.Logs.Count} attendance logs.");
                    foreach (var log in logsResult.Logs.Take(20))
                        Logger.Warning($"[RAW LOG] UserId: {log.UserId}, Time: {log.RecordTime:yyyy-MM-dd HH:mm:ss}");
                }
                else
                {
                    Logger.Error($"Failed to fetch attendance logs from device. Message: {logsResult.Message}");
                }
            });

            btnFetchDeviceDataForLog.Enabled = true;
            this.UseWaitCursor = false;
            lblStatus.Text = "عملیات تست خواندن اطلاعات پایان یافت.";
            MessageBox.Show("اطلاعات خام با موفقیت در فایل لاگ امروز ثبت شد.", "عملیات انجام شد", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        #region Employee Tab

        private void tabPageEmployees_Enter(object sender, EventArgs e)
        {
            Logger.Info("Entered Employee Management tab.");
            LoadEmployees();
        }

        private void tabPageWorkLogs_Enter(object sender, EventArgs e)
        {
            Logger.Info("Entered WorkLogs Management tab.");
            LoadWorkLogSummaries();
        }



        private void LoadEmployees(string searchTerm = null)
        {
            try
            {
                var employeeViewModels = _employeeService.GetEmployeeViewModels(searchTerm);
                dgvEmployees.DataSource = employeeViewModels.ToList();
                SetupEmployeeDataGridView();
                Logger.Info($"Loaded {employeeViewModels.Count()} employees.");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load employees.", ex);
                MessageBox.Show($"خطا در بارگذاری لیست کارمندان: {ex.Message}", "خطا", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetupEmployeeDataGridView()
        {
            if (dgvEmployees.Columns.Count == 0) return;
            dgvEmployees.Columns["Id"].Visible = false;
            dgvEmployees.Columns["UserId"].HeaderText = "کد کاربری";
            dgvEmployees.Columns["FullName"].HeaderText = "نام و نام خانوادگی";
            dgvEmployees.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvEmployees.Columns["LastLogTime"].HeaderText = "آخرین تردد";
            dgvEmployees.Columns["PresenceStatus"].HeaderText = "وضعیت حضور";
            dgvEmployees.Columns["FingerprintCount"].HeaderText = "تعداد اثر انگشت";
            dgvEmployees.Columns["IsActive"].HeaderText = "وضعیت فعالیت";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Logger.Info($"Searching employees with term: '{txtSearch.Text}'");
            LoadEmployees(txtSearch.Text);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            Logger.Info("Employee search cleared.");
            LoadEmployees();
        }

        private void btnAddNewEmployee_Click(object sender, EventArgs e)
        {
            Logger.Info("Add new employee button clicked.");
            using (var form = new EmployeeEditForm(_employeeService, _deviceService, _imageService))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void btnEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0) return;
            var selectedEmployeeVM = dgvEmployees.SelectedRows[0].DataBoundItem as EmployeeViewModel;

            if (selectedEmployeeVM != null)
            {
                Logger.Info($"Edit employee button clicked for UserId: {selectedEmployeeVM.UserId}");
                using (var form = new EmployeeEditForm(_employeeService, _deviceService, _imageService,
                           selectedEmployeeVM.Id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadEmployees(txtSearch.Text);
                    }
                }
            }
        }

        private async void btnSyncFromDevice_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "این عملیات کاربران جدید را از دستگاه به دیتابیس محلی اضافه کرده و عکس تمام کاربران را دریافت می‌کند.\nآیا ادامه می‌دهید؟",
                    "تاییدیه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            lblStatus.Text = "در حال دریافت لیست کاربران از دستگاه...";
            Logger.Info("User initiated sync users from device.");
            this.UseWaitCursor = true;
            SetEmployeeButtonsEnabled(false);

            var (success, deviceUsers, message) = await Task.Run(() => _deviceService.GetAllUsersFromDevice());

            if (!success)
            {
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                lblStatus.Text = "در حال همگام سازی با دیتابیس...";
                var (newUsers, duplicateUsers) = _employeeService.SyncUsersFromDevice(deviceUsers);

                lblStatus.Text = "در حال دریافت عکس کاربران...";
                string photoDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "DakhmeApps", "AttPon", "Pictures");


                var photoResult = await _imageService.DownloadAndConvertAllUserPhotos(_deviceService, deviceUsers);
                Logger.Info(photoResult.Message);


                string summary = $"عملیات با موفقیت انجام شد.\n\n" +
                                 $"کاربران جدید: {newUsers}\n" +
                                 $"کاربران تکراری: {duplicateUsers}\n" +
                                 $"{photoResult.Message}";

                MessageBox.Show(summary, "پایان عملیات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees();
            }

            this.UseWaitCursor = false;
            SetEmployeeButtonsEnabled(true);
            lblStatus.Text = "آماده به کار";
        }

        private async void btnSyncAllBiometrics_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "این عملیات ممکن است زمان‌بر باشد.\nتمام اطلاعات بایومتریک کاربران موجود در دیتابیس از دستگاه دریافت و ذخیره خواهد شد.\nآیا ادامه می‌دهید؟",
                    "تاییدیه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            lblStatus.Text = "در حال دریافت اطلاعات بایومتریک تمام کاربران...";
            this.UseWaitCursor = true;
            SetEmployeeButtonsEnabled(false);

            var (successCount, failedCount, message) = await _employeeService.SyncAllBiometricsAsync(_deviceService);

            Logger.Info($"Biometric sync finished. Success: {successCount}, Failed: {failedCount}");
            MessageBox.Show(message, "پایان عملیات", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadEmployees();

            lblStatus.Text = "آماده به کار";
            this.UseWaitCursor = false;
            SetEmployeeButtonsEnabled(true);
        }

        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            btnEditEmployee.Enabled = dgvEmployees.SelectedRows.Count > 0;
        }

        private void cmsEmployeeActions_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            var vm = dgvEmployees.SelectedRows[0].DataBoundItem as EmployeeViewModel;
            if (vm != null)
            {
                tsmiToggleActive.Text = vm.IsActive ? "غیرفعالسازی کاربر" : "فعالسازی کاربر";
            }
        }

        private void tsmiEditEmployee_Click(object sender, EventArgs e)
        {
            btnEditEmployee_Click(sender, e);
        }

        private void tsmiToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0) return;
            var vm = dgvEmployees.SelectedRows[0].DataBoundItem as EmployeeViewModel;
            if (vm != null)
            {
                var employee = _employeeService.GetEmployee(vm.Id);
                if (employee != null)
                {
                    employee.IsActive = !employee.IsActive;
                    var (success, message) = _employeeService.UpdateEmployee(employee);
                    if (success) LoadEmployees(txtSearch.Text);
                    MessageBox.Show(message, success ? "موفق" : "خطا", MessageBoxButtons.OK,
                        success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
            }
        }

        private void SetEmployeeButtonsEnabled(bool enabled)
        {
            btnAddNewEmployee.Enabled = enabled;
            btnEditEmployee.Enabled = enabled && dgvEmployees.SelectedRows.Count > 0;
            btnSyncFromDevice.Enabled = enabled;
            btnSyncAllBiometrics.Enabled = enabled;
        }

        #endregion

        #region Attendance Tab

        private void tabPageWorkHours_Enter(object sender, EventArgs e)
        {
            LoadRecentLogs();
        }

        private void LoadRecentLogs()
        {
            try
            {
                if (int.TryParse(cmbLogCount.SelectedItem?.ToString(), out int limit))
                {
                    dgvAttendanceLogs.DataSource = _attendanceService.GetRecentLogViewModels(limit);
                    SetupAttendanceLogGridView();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load recent attendance logs.", ex);
            }
        }

        private void SetupAttendanceLogGridView()
        {
            if (dgvAttendanceLogs.Columns.Count == 0) return;
            dgvAttendanceLogs.Columns["RecordTime"].Visible = false;
            dgvAttendanceLogs.Columns["VerifyMode"].Visible = false;
            dgvAttendanceLogs.Columns["InOutMode"].Visible = false;
            dgvAttendanceLogs.Columns["UserId"].HeaderText = "" +
                                                             "کد " +
                                                             "کاربری";
            dgvAttendanceLogs.Columns["FullName"].HeaderText = "نام کارمند";
            dgvAttendanceLogs.Columns["RecordTimeShamsi"].HeaderText = "زمان تردد (شمسی)";
            dgvAttendanceLogs.Columns["VerifyModeString"].HeaderText = "نحوه ثبت";
            dgvAttendanceLogs.Columns["InOutModeString"].HeaderText = "نوع تردد";
            dgvAttendanceLogs.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            bool showInOutMode = bool.Parse(_configManager.GetSetting("SHOW_IN_OUT_MODE") ?? "true");
            dgvAttendanceLogs.Columns["InOutModeString"].Visible = showInOutMode;
        }

        private async void btnSyncLogsFromDevice_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "این عملیات ترددهای جدید را از دستگاه به دیتابیس محلی اضافه می‌کند.\nآیا ادامه می‌دهید؟", "تاییدیه",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            lblStatus.Text = "در حال دریافت لیست ترددها از دستگاه...";
            this.UseWaitCursor = true;
            btnSyncLogsFromDevice.Enabled = false;

            var (success, deviceLogs, message) = await Task.Run(() => _deviceService.GetAttendanceLogsFromDevice());

            if (!success)
            {
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                lblStatus.Text = "در حال همگام سازی با دیتابیس...";
                var (total, newAdded) = _attendanceService.SyncAttendanceLogs(deviceLogs);
                string summary = $"عملیات با موفقیت انجام شد.\n\n" +
                                 $"تعداد کل در دستگاه: {total}\n" +
                                 $"تعداد جدید اضافه شده: {newAdded}";
                MessageBox.Show(summary, "پایان عملیات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecentLogs();
            }

            this.UseWaitCursor = false;
            btnSyncLogsFromDevice.Enabled = true;
            lblStatus.Text = "آماده به کار";
        }

        private void cmbLogCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecentLogs();
        }

        #endregion

        #region Settings Tab

        private void btnSaveAppSettings_Click(object sender, EventArgs e)
        {
            _configManager.SaveSetting("ENABLE_LOGGING", chkEnableLogging.Checked.ToString());
            _configManager.SaveSetting("SHOW_IN_OUT_MODE", chkShowInOutMode.Checked.ToString());
            MessageBox.Show("تنظیمات با موفقیت ذخیره شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadRecentLogs();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("لطفاً رمز عبور جدید را وارد کنید.", "خطا", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string newPasswordHash = ConfigManager.CreateMD5(txtNewPassword.Text);
            _configManager.SaveSetting("ADMIN_PASSWORD", newPasswordHash);
            MessageBox.Show("رمز عبور با موفقیت تغییر کرد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNewPassword.Clear();
        }

        #endregion

        #region Logs Tab

        private void Logger_OnLogAdded(LogType type, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Logger_OnLogAdded(type, message)));
                return;
            }

            if (!tabControlMain.TabPages.Contains(tabPageLogs) || cmbLogFiles.SelectedItem == null) return;
            if (cmbLogFiles.SelectedItem.ToString() == $"{DateTime.Now:yyyy-MM-dd}.log")
            {
                Color color = type == LogType.Error ? Color.Red : (type == LogType.Warning ? Color.Cyan : Color.White);
                AppendTextToRichTextBox(message, color);
            }
        }

        private void AppendTextToRichTextBox(string text, Color color)
        {
            rtbLogContent.SelectionStart = rtbLogContent.TextLength;
            rtbLogContent.SelectionLength = 0;
            rtbLogContent.SelectionColor = color;
            rtbLogContent.AppendText(text.TrimEnd() + Environment.NewLine);
            rtbLogContent.SelectionColor = rtbLogContent.ForeColor;
            rtbLogContent.ScrollToCaret();
        }

        private void LoadLogFiles()
        {
            string logFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DakhmeApps", "AttPon", "Logs");
            if (!Directory.Exists(logFolderPath)) return;
            var logFiles = Directory.GetFiles(logFolderPath, "*.log").Select(Path.GetFileName).OrderByDescending(f => f)
                .ToList();
            cmbLogFiles.DataSource = logFiles;
            if (logFiles.Any()) cmbLogFiles.SelectedIndex = 0;
        }

        private void cmbLogFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLogFiles.SelectedItem == null) return;
            string logFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DakhmeApps", "AttPon", "Logs", cmbLogFiles.SelectedItem.ToString());
            rtbLogContent.Clear();
            if (!File.Exists(logFilePath)) return;

            var lines = File.ReadAllLines(logFilePath);
            foreach (var line in lines)
            {
                Color color = line.Contains("[ERROR]")
                    ? Color.Red
                    : (line.Contains("[WARNING]") ? Color.Cyan : Color.White);
                AppendTextToRichTextBox(line, color);
            }
        }

        #endregion

        private async void btnGeneralWorkLogGenerate_Click(object sender, EventArgs e)
        {
            // 1. نمایش حالت پردازش و غیر فعال کردن دکمه‌ها
            lblStatus.Text = "در حال تولید گزارش کارکرد کلی";
            btnManageGroupLog.Enabled = false;

            try
            {
                // 2. اجرای منطق محاسباتی در لایه Business
                var (totalLogs, summariesCreated) = await Task.Run(() =>
                    _attendanceService.ProcessRawLogsToWorkSummary()
                );

                // 3. نمایش نتیجه
                MessageBox.Show(
                    $"تمام تردد های چک شده: {totalLogs}\nگزارش های کارکرد جدید ثبت شده: {summariesCreated}",
                    "پایان تولید گزارش کارکرد کلی",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 4. به‌روزرسانی دیتابیس (بارگذاری مجدد dgvAttendanceLogs)
                LoadRecentLogs();
            }
            catch (Exception ex)
            {
                Logger.Error("خطا در پردازش کارکرد کلی.", ex);
                MessageBox.Show(
                    $"خطای به وجود آمده: {ex.Message}",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // 5. بازگرداندن وضعیت فرم
                lblStatus.Text = "آماده به کار";
                LoadWorkLogSummaries();
                btnManageGroupLog.Enabled = true;
            }
        }

        private void LoadWorkLogSummaries(string searchTerm = null)
        {
            try
            {
                DateTime startDate = startDateTimePicker.Value.Date;
                DateTime endDate = endDateTimePicker.Value.Date;
                // 1. اگر لیست اصلی خالی است یا فیلتری اعمال نشده، لیست کامل را از سرویس دریافت کن.
                if (true)
                {
                    // بارگذاری لیست اصلی فیلتر شده از دیتابیس
                    _allWorkSummaries = _attendanceService.GetWorkLogSummariesViewModel(startDate, endDate);
                    //_allWorkSummaries = _attendanceService.GetWorkLogSummariesViewModel();
                }
                else if (_allWorkSummaries == null)
                {
                    // بارگذاری پیش‌فرض (30 روز اخیر)
                    _allWorkSummaries = _attendanceService.GetWorkLogSummariesViewModel();
                }

                IEnumerable<WorkLogSummaryViewModel> filteredList = _allWorkSummaries;

                // 2. اعمال فیلتر در صورت وجود searchTerm
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    string lowerSearchTerm = searchTerm.ToLower().Trim();
                    filteredList = _allWorkSummaries
                        .Where(s => s.FullName.ToLower().Contains(lowerSearchTerm) ||
                                    s.UserId.ToLower().Contains(lowerSearchTerm))
                        .ToList();
                }

                dgvEmployeeWorkLog.DataSource = filteredList.ToList();
                SetupWorkSummaryGridView();

                int totalCount = _allWorkSummaries.Count;
                int filteredCount = filteredList.Count();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    lblStatus.Text = $"نتایج جستجو: {filteredCount} مورد از {totalCount} گزارش یافت شد.";
                }
                else
                {
                    lblStatus.Text = $"تعداد کل گزارشات کارکرد بارگذاری شد: {totalCount}.";
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load work summaries for reports.", ex);
                MessageBox.Show("خطا در بارگذاری گزارشات کارکرد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// ایونت کلیک دکمه جستجو: فیلتر کردن جدول گزارشات کارکرد.
        /// </summary>
        private void btnSearchEmployeeWorkLog_Click(object sender, EventArgs e)
        {
            // فیلتر کردن بر اساس متن ورودی
            LoadWorkLogSummaries(txtSearchEmployeeWorkLog.Text);
            //LoadWorkLogSummaries(dtpStartDate.Value, dtpEndDate.Value, txtSearchEmployeeWorkLog.Text);
        }

        /// <summary>
        /// ایونت کلیک دکمه پاک کردن: حذف فیلتر و بارگذاری مجدد لیست کامل.
        /// </summary>
        private void btnSearchEmployeeWorkLogClear_Click(object sender, EventArgs e)
        {
            // پاک کردن تکست باکس و فراخوانی متد بارگذاری بدون فیلتر
            txtSearchEmployeeWorkLog.Text = string.Empty;
            LoadWorkLogSummaries(null);
        }

        private void SetupWorkSummaryGridView()
        {
            // این متد برای تنظیم ستون‌های WorkLogSummaryViewModel استفاده می‌شود
            if (dgvEmployeeWorkLog.DataSource == null) return;

            // مخفی کردن فیلدهای داخلی
            dgvEmployeeWorkLog.Columns["Id"].Visible = false;
            //dgvEmployeeWorkLog.Columns["UserId"].Visible = false;

            // تنظیم نام ستون‌ها (Header Text)
            dgvEmployeeWorkLog.Columns["FullName"].HeaderText = "نام کارمند";

            dgvEmployeeWorkLog.Columns["WorkDateShamsi"].HeaderText = "تاریخ کارکرد";
            dgvEmployeeWorkLog.Columns["TotalWorkDurationString"].HeaderText = "کارکرد کلی";
            //dgvEmployeeWorkLog.Columns["DailyOverTimeString"].HeaderText = "میزان اضافه کار";
            dgvEmployeeWorkLog.Columns["EntryTimeShamsi"].HeaderText = "ورود";
            dgvEmployeeWorkLog.Columns["ExitTimeShamsi"].HeaderText = "خروج";
            //dgvEmployeeWorkLog.Columns["ShiftTypeString"].HeaderText = "نوع شیفت";
            //dgvEmployeeWorkLog.Columns["NetWorkDurationString"].HeaderText = "کارکرد مفید";
            //dgvEmployeeWorkLog.Columns["TardinessDurationString"].HeaderText = "تأخیر (ساعت)";
            //dgvEmployeeWorkLog.Columns["LeavingEarlyDurationString"].HeaderText = "تعجیل (ساعت)";
            dgvEmployeeWorkLog.Columns["Description"].HeaderText = "توضیحات";
            //dgvEmployeeWorkLog.Columns["IsManual"].HeaderText = "تردد دستی";
            //dgvEmployeeWorkLog.Columns["IsApproved"].HeaderText = "تایید شده";
            dgvEmployeeWorkLog.Columns["UserId"].HeaderText = "کد کاربری";
        }

        #endregion


        private void dgvEmployeeWorkLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEmployeeWorkLog.Rows[e.RowIndex].DataBoundItem is not WorkLogSummaryViewModel selectedSummary)
            {
                return;
            }

            // اطلاعات مورد نیاز را از ردیف انتخاب شده استخراج می‌کنیم
            string userId = selectedSummary.UserId;
            DateTime workDate = selectedSummary.WorkDate; // نیاز به متد تبدیل شمسی به میلادی
            string employeeName = selectedSummary.FullName;

            // 1. ایجاد و نمایش فرم ثبت تردد دستی
            // فرض می‌کنیم ManualLogForm را ایجاد کرده‌اید و به عنوان پارامتر UserId و WorkDate را می‌گیرد
            using var manualForm = new ManualLogForm(userId, workDate, employeeName);
            if (manualForm.ShowDialog() == DialogResult.OK)
            {
                // 1. ثبت تردد دستی در دیتابیس
                AttendanceLog newManualLog = manualForm.GetNewLog();
                _attendanceService.AddManualLog(newManualLog); // <--- فراخوانی متد جدید

                // 2. محاسبه‌ی مجدد کارکرد روز
                try
                {
                    _attendanceService.RecalculateWorkSummaryForDay(userId, workDate);

                    // 3. رفرش کردن جدول
                    LoadWorkLogSummaries();

                    MessageBox.Show("تردد دستی با موفقیت ثبت و کارکرد روز به‌روزرسانی شد.", "موفقیت",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Failed to recalculate work summary for User:{userId} on {workDate.ToShortDateString()}.", ex);
                    MessageBox.Show("خطا در محاسبه‌ی مجدد کارکرد روز.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

