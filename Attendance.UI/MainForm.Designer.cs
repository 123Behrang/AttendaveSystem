// این فایل در زمان 01:45 روز 14-10-2025 - نسخه 9 تولید شده است.
namespace Attendance.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            tabControlMain = new TabControl();
            tabPageDevice = new TabPage();
            groupBoxDeviceInfo = new GroupBox();
            lblFingerprintCount = new Label();
            label12 = new Label();
            lblLogCount = new Label();
            label10 = new Label();
            lblUserCount = new Label();
            label8 = new Label();
            lblDeviceTime = new Label();
            label6 = new Label();
            lblFirmware = new Label();
            label4 = new Label();
            lblDeviceName = new Label();
            label2 = new Label();
            btnRefreshInfo = new Button();
            groupBoxDeviceActions = new GroupBox();
            btnFetchDeviceDataForLog = new Button();
            btnGetDeviceInfo = new Button();
            btnRestartDevice = new Button();
            btnSyncTime = new Button();
            groupBoxConnection = new GroupBox();
            lblConnectionStatus = new Label();
            label1 = new Label();
            btnDisconnect = new Button();
            btnConnect = new Button();
            txtPort = new TextBox();
            lblPort = new Label();
            txtIP = new TextBox();
            lblIP = new Label();
            tabPageWorkHours = new TabPage();
            splitContainer1 = new SplitContainer();
            dgvAttendanceLogs = new DataGridView();
            panel4 = new Panel();
            cmbLogCount = new ComboBox();
            label7 = new Label();
            label13 = new Label();
            panel5 = new Panel();
            btnGeneralWorkLogGenerate = new Button();
            btnManageGroupLog = new Button();
            btnManageShifts = new Button();
            btnSyncLogsFromDevice = new Button();
            tabPageEmployees = new TabPage();
            splitContainerEmployees = new SplitContainer();
            dgvEmployees = new DataGridView();
            cmsEmployeeActions = new ContextMenuStrip(components);
            tsmiEditEmployee = new ToolStripMenuItem();
            tsmiToggleActive = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiAddManualLog = new ToolStripMenuItem();
            tsmiViewReports = new ToolStripMenuItem();
            panel2 = new Panel();
            btnClearSearch = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label5 = new Label();
            label11 = new Label();
            panel3 = new Panel();
            btnSyncAllBiometrics = new Button();
            btnEditEmployee = new Button();
            btnSyncFromDevice = new Button();
            btnAddNewEmployee = new Button();
            tabPageReports = new TabPage();
            panel7 = new Panel();
            label14 = new Label();
            dgvEmployeeWorkLog = new DataGridView();
            panel6 = new Panel();
            btnSearchEmployeeWorkLogClear = new Button();
            label16 = new Label();
            txtSearchEmployeeWorkLog = new TextBox();
            btnSearchEmployeeWorkLog = new Button();
            label15 = new Label();
            label9 = new Label();
            endDateTimePicker = new DateTimePicker();
            startDateTimePicker = new DateTimePicker();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            tabPageSettings = new TabPage();
            groupBoxAppSettings = new GroupBox();
            btnSaveAppSettings = new Button();
            chkShowInOutMode = new CheckBox();
            chkEnableLogging = new CheckBox();
            groupBoxPassword = new GroupBox();
            btnChangePassword = new Button();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            tabPageLogs = new TabPage();
            rtbLogContent = new RichTextBox();
            panel1 = new Panel();
            cmbLogFiles = new ComboBox();
            label3 = new Label();
            tabPageAbout = new TabPage();
            pictureBox1 = new PictureBox();
            linkLabelSupport = new LinkLabel();
            labelCopyright = new Label();
            labelVersion = new Label();
            labelAppName = new Label();
            labelStartDate = new Label();
            labelEndDate = new Label();
            statusStrip1.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPageDevice.SuspendLayout();
            groupBoxDeviceInfo.SuspendLayout();
            groupBoxDeviceActions.SuspendLayout();
            groupBoxConnection.SuspendLayout();
            tabPageWorkHours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceLogs).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            tabPageEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerEmployees).BeginInit();
            splitContainerEmployees.Panel1.SuspendLayout();
            splitContainerEmployees.Panel2.SuspendLayout();
            splitContainerEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            cmsEmployeeActions.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            tabPageReports.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployeeWorkLog).BeginInit();
            panel6.SuspendLayout();
            tabPageSettings.SuspendLayout();
            groupBoxAppSettings.SuspendLayout();
            groupBoxPassword.SuspendLayout();
            tabPageLogs.SuspendLayout();
            panel1.SuspendLayout();
            tabPageAbout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 698);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1280, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(62, 17);
            lblStatus.Text = "آماده به کار";
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageDevice);
            tabControlMain.Controls.Add(tabPageWorkHours);
            tabControlMain.Controls.Add(tabPageEmployees);
            tabControlMain.Controls.Add(tabPageReports);
            tabControlMain.Controls.Add(tabPageSettings);
            tabControlMain.Controls.Add(tabPageLogs);
            tabControlMain.Controls.Add(tabPageAbout);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.RightToLeftLayout = true;
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1280, 698);
            tabControlMain.TabIndex = 1;
            // 
            // tabPageDevice
            // 
            tabPageDevice.Controls.Add(groupBoxDeviceInfo);
            tabPageDevice.Controls.Add(groupBoxDeviceActions);
            tabPageDevice.Controls.Add(groupBoxConnection);
            tabPageDevice.Location = new Point(4, 35);
            tabPageDevice.Name = "tabPageDevice";
            tabPageDevice.Padding = new Padding(10);
            tabPageDevice.Size = new Size(1272, 659);
            tabPageDevice.TabIndex = 0;
            tabPageDevice.Text = "ارتباط با دستگاه";
            tabPageDevice.UseVisualStyleBackColor = true;
            // 
            // groupBoxDeviceInfo
            // 
            groupBoxDeviceInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxDeviceInfo.Controls.Add(lblFingerprintCount);
            groupBoxDeviceInfo.Controls.Add(label12);
            groupBoxDeviceInfo.Controls.Add(lblLogCount);
            groupBoxDeviceInfo.Controls.Add(label10);
            groupBoxDeviceInfo.Controls.Add(lblUserCount);
            groupBoxDeviceInfo.Controls.Add(label8);
            groupBoxDeviceInfo.Controls.Add(lblDeviceTime);
            groupBoxDeviceInfo.Controls.Add(label6);
            groupBoxDeviceInfo.Controls.Add(lblFirmware);
            groupBoxDeviceInfo.Controls.Add(label4);
            groupBoxDeviceInfo.Controls.Add(lblDeviceName);
            groupBoxDeviceInfo.Controls.Add(label2);
            groupBoxDeviceInfo.Controls.Add(btnRefreshInfo);
            groupBoxDeviceInfo.Location = new Point(13, 287);
            groupBoxDeviceInfo.Name = "groupBoxDeviceInfo";
            groupBoxDeviceInfo.Size = new Size(1246, 246);
            groupBoxDeviceInfo.TabIndex = 2;
            groupBoxDeviceInfo.TabStop = false;
            groupBoxDeviceInfo.Text = "اطلاعات دستگاه";
            groupBoxDeviceInfo.Visible = false;
            // 
            // lblFingerprintCount
            // 
            lblFingerprintCount.Location = new Point(16, 172);
            lblFingerprintCount.Name = "lblFingerprintCount";
            lblFingerprintCount.Size = new Size(325, 30);
            lblFingerprintCount.TabIndex = 12;
            lblFingerprintCount.Text = "-";
            lblFingerprintCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            label12.Location = new Point(347, 172);
            label12.Name = "label12";
            label12.Size = new Size(131, 30);
            label12.TabIndex = 11;
            label12.Text = "تعداد اثر انگشت:";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLogCount
            // 
            lblLogCount.Location = new Point(16, 129);
            lblLogCount.Name = "lblLogCount";
            lblLogCount.Size = new Size(325, 30);
            lblLogCount.TabIndex = 10;
            lblLogCount.Text = "-";
            lblLogCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            label10.Location = new Point(347, 129);
            label10.Name = "label10";
            label10.Size = new Size(131, 30);
            label10.TabIndex = 9;
            label10.Text = "تعداد رکورد تردد:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUserCount
            // 
            lblUserCount.Location = new Point(16, 86);
            lblUserCount.Name = "lblUserCount";
            lblUserCount.Size = new Size(325, 30);
            lblUserCount.TabIndex = 8;
            lblUserCount.Text = "-";
            lblUserCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.Location = new Point(347, 86);
            label8.Name = "label8";
            label8.Size = new Size(131, 30);
            label8.TabIndex = 7;
            label8.Text = "تعداد کاربران:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDeviceTime
            // 
            lblDeviceTime.Location = new Point(495, 172);
            lblDeviceTime.Name = "lblDeviceTime";
            lblDeviceTime.Size = new Size(325, 30);
            lblDeviceTime.TabIndex = 6;
            lblDeviceTime.Text = "-";
            lblDeviceTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Location = new Point(826, 172);
            label6.Name = "label6";
            label6.Size = new Size(128, 30);
            label6.TabIndex = 5;
            label6.Text = "ساعت دستگاه:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblFirmware
            // 
            lblFirmware.Location = new Point(495, 129);
            lblFirmware.Name = "lblFirmware";
            lblFirmware.Size = new Size(325, 30);
            lblFirmware.TabIndex = 4;
            lblFirmware.Text = "-";
            lblFirmware.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Location = new Point(826, 129);
            label4.Name = "label4";
            label4.Size = new Size(128, 30);
            label4.TabIndex = 3;
            label4.Text = "نسخه Firmware:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDeviceName
            // 
            lblDeviceName.Location = new Point(495, 86);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(325, 30);
            lblDeviceName.TabIndex = 2;
            lblDeviceName.Text = "-";
            lblDeviceName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(826, 86);
            label2.Name = "label2";
            label2.Size = new Size(128, 30);
            label2.TabIndex = 1;
            label2.Text = "نام دستگاه:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnRefreshInfo
            // 
            btnRefreshInfo.Location = new Point(826, 35);
            btnRefreshInfo.Name = "btnRefreshInfo";
            btnRefreshInfo.Size = new Size(155, 41);
            btnRefreshInfo.TabIndex = 0;
            btnRefreshInfo.Text = "بروزرسانی اطلاعات";
            btnRefreshInfo.UseVisualStyleBackColor = true;
            btnRefreshInfo.Click += btnRefreshInfo_Click;
            // 
            // groupBoxDeviceActions
            // 
            groupBoxDeviceActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBoxDeviceActions.Controls.Add(btnFetchDeviceDataForLog);
            groupBoxDeviceActions.Controls.Add(btnGetDeviceInfo);
            groupBoxDeviceActions.Controls.Add(btnRestartDevice);
            groupBoxDeviceActions.Controls.Add(btnSyncTime);
            groupBoxDeviceActions.Location = new Point(13, 13);
            groupBoxDeviceActions.Name = "groupBoxDeviceActions";
            groupBoxDeviceActions.Size = new Size(610, 268);
            groupBoxDeviceActions.TabIndex = 1;
            groupBoxDeviceActions.TabStop = false;
            groupBoxDeviceActions.Text = "عملیات دستگاه";
            groupBoxDeviceActions.Visible = false;
            // 
            // btnFetchDeviceDataForLog
            // 
            btnFetchDeviceDataForLog.Location = new Point(403, 143);
            btnFetchDeviceDataForLog.Name = "btnFetchDeviceDataForLog";
            btnFetchDeviceDataForLog.Size = new Size(201, 46);
            btnFetchDeviceDataForLog.TabIndex = 3;
            btnFetchDeviceDataForLog.Text = "تست خواندن اطلاعات";
            btnFetchDeviceDataForLog.UseVisualStyleBackColor = true;
            btnFetchDeviceDataForLog.Click += btnFetchDeviceDataForLog_Click;
            // 
            // btnGetDeviceInfo
            // 
            btnGetDeviceInfo.Location = new Point(403, 195);
            btnGetDeviceInfo.Name = "btnGetDeviceInfo";
            btnGetDeviceInfo.Size = new Size(201, 46);
            btnGetDeviceInfo.TabIndex = 2;
            btnGetDeviceInfo.Text = "دریافت اطلاعات دستگاه";
            btnGetDeviceInfo.UseVisualStyleBackColor = true;
            btnGetDeviceInfo.Click += btnGetDeviceInfo_Click;
            // 
            // btnRestartDevice
            // 
            btnRestartDevice.Location = new Point(403, 91);
            btnRestartDevice.Name = "btnRestartDevice";
            btnRestartDevice.Size = new Size(201, 46);
            btnRestartDevice.TabIndex = 1;
            btnRestartDevice.Text = "راه اندازی مجدد دستگاه";
            btnRestartDevice.UseVisualStyleBackColor = true;
            btnRestartDevice.Click += btnRestartDevice_Click;
            // 
            // btnSyncTime
            // 
            btnSyncTime.Location = new Point(403, 39);
            btnSyncTime.Name = "btnSyncTime";
            btnSyncTime.Size = new Size(201, 46);
            btnSyncTime.TabIndex = 0;
            btnSyncTime.Text = "همگام سازی ساعت";
            btnSyncTime.UseVisualStyleBackColor = true;
            btnSyncTime.Click += btnSyncTime_Click;
            // 
            // groupBoxConnection
            // 
            groupBoxConnection.Controls.Add(lblConnectionStatus);
            groupBoxConnection.Controls.Add(label1);
            groupBoxConnection.Controls.Add(btnDisconnect);
            groupBoxConnection.Controls.Add(btnConnect);
            groupBoxConnection.Controls.Add(txtPort);
            groupBoxConnection.Controls.Add(lblPort);
            groupBoxConnection.Controls.Add(txtIP);
            groupBoxConnection.Controls.Add(lblIP);
            groupBoxConnection.Location = new Point(634, 13);
            groupBoxConnection.Name = "groupBoxConnection";
            groupBoxConnection.Size = new Size(630, 268);
            groupBoxConnection.TabIndex = 0;
            groupBoxConnection.TabStop = false;
            groupBoxConnection.Text = "تنظیمات اتصال";
            // 
            // lblConnectionStatus
            // 
            lblConnectionStatus.Font = new Font("B Nazanin", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblConnectionStatus.ForeColor = Color.DarkRed;
            lblConnectionStatus.Location = new Point(205, 204);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(273, 32);
            lblConnectionStatus.TabIndex = 7;
            lblConnectionStatus.Text = "عدم اتصال";
            lblConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(484, 204);
            label1.Name = "label1";
            label1.Size = new Size(108, 32);
            label1.TabIndex = 6;
            label1.Text = "وضعیت اتصال:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(120, 144);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(225, 48);
            btnDisconnect.TabIndex = 5;
            btnDisconnect.Text = "قطع ارتباط";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(375, 144);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(225, 48);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "اتصال به دستگاه";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(375, 94);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(103, 33);
            txtPort.TabIndex = 3;
            txtPort.TextAlign = HorizontalAlignment.Center;
            // 
            // lblPort
            // 
            lblPort.Location = new Point(484, 92);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(108, 37);
            lblPort.TabIndex = 2;
            lblPort.Text = "پورت دستگاه:";
            lblPort.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtIP
            // 
            txtIP.Location = new Point(233, 46);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(245, 33);
            txtIP.TabIndex = 1;
            txtIP.TextAlign = HorizontalAlignment.Center;
            // 
            // lblIP
            // 
            lblIP.Location = new Point(484, 44);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(116, 37);
            lblIP.TabIndex = 0;
            lblIP.Text = "آدرس IP دستگاه:";
            lblIP.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tabPageWorkHours
            // 
            tabPageWorkHours.Controls.Add(splitContainer1);
            tabPageWorkHours.Location = new Point(4, 35);
            tabPageWorkHours.Name = "tabPageWorkHours";
            tabPageWorkHours.Padding = new Padding(3);
            tabPageWorkHours.Size = new Size(1272, 659);
            tabPageWorkHours.TabIndex = 1;
            tabPageWorkHours.Text = "مدیریت تردد";
            tabPageWorkHours.UseVisualStyleBackColor = true;
            tabPageWorkHours.Enter += tabPageWorkHours_Enter;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel2;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(3, 3);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dgvAttendanceLogs);
            splitContainer1.Panel1.Controls.Add(panel4);
            splitContainer1.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panel5);
            splitContainer1.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer1.Size = new Size(1266, 653);
            splitContainer1.SplitterDistance = 1001;
            splitContainer1.TabIndex = 2;
            // 
            // dgvAttendanceLogs
            // 
            dgvAttendanceLogs.AllowUserToAddRows = false;
            dgvAttendanceLogs.AllowUserToDeleteRows = false;
            dgvAttendanceLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendanceLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendanceLogs.Dock = DockStyle.Fill;
            dgvAttendanceLogs.Location = new Point(0, 68);
            dgvAttendanceLogs.Name = "dgvAttendanceLogs";
            dgvAttendanceLogs.ReadOnly = true;
            dgvAttendanceLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendanceLogs.Size = new Size(1001, 585);
            dgvAttendanceLogs.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.Controls.Add(cmbLogCount);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label13);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1001, 68);
            panel4.TabIndex = 0;
            // 
            // cmbLogCount
            // 
            cmbLogCount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLogCount.FormattingEnabled = true;
            cmbLogCount.Location = new Point(19, 17);
            cmbLogCount.Name = "cmbLogCount";
            cmbLogCount.Size = new Size(121, 34);
            cmbLogCount.TabIndex = 3;
            cmbLogCount.SelectedIndexChanged += cmbLogCount_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(146, 20);
            label7.Name = "label7";
            label7.Size = new Size(82, 26);
            label7.TabIndex = 2;
            label7.Text = "نمایش تعداد:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label13.Location = new Point(881, 15);
            label13.Name = "label13";
            label13.Size = new Size(115, 33);
            label13.TabIndex = 1;
            label13.Text = "آخرین ترددها";
            // 
            // panel5
            // 
            panel5.Controls.Add(btnGeneralWorkLogGenerate);
            panel5.Controls.Add(btnManageGroupLog);
            panel5.Controls.Add(btnManageShifts);
            panel5.Controls.Add(btnSyncLogsFromDevice);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(261, 653);
            panel5.TabIndex = 0;
            // 
            // btnGeneralWorkLogGenerate
            // 
            btnGeneralWorkLogGenerate.Location = new Point(24, 255);
            btnGeneralWorkLogGenerate.Name = "btnGeneralWorkLogGenerate";
            btnGeneralWorkLogGenerate.Size = new Size(212, 52);
            btnGeneralWorkLogGenerate.TabIndex = 2;
            btnGeneralWorkLogGenerate.Text = "تولید گزارش کارکرد کلی";
            btnGeneralWorkLogGenerate.UseVisualStyleBackColor = true;
            btnGeneralWorkLogGenerate.Click += btnGeneralWorkLogGenerate_Click;
            // 
            // btnManageGroupLog
            // 
            btnManageGroupLog.Location = new Point(24, 179);
            btnManageGroupLog.Name = "btnManageGroupLog";
            btnManageGroupLog.Size = new Size(212, 52);
            btnManageGroupLog.TabIndex = 2;
            btnManageGroupLog.Text = "مدیریت ترددهای گروهی";
            btnManageGroupLog.UseVisualStyleBackColor = true;
            // 
            // btnManageShifts
            // 
            btnManageShifts.Location = new Point(24, 102);
            btnManageShifts.Name = "btnManageShifts";
            btnManageShifts.Size = new Size(212, 52);
            btnManageShifts.TabIndex = 1;
            btnManageShifts.Text = "مدیریت شیفت ها";
            btnManageShifts.UseVisualStyleBackColor = true;
            // 
            // btnSyncLogsFromDevice
            // 
            btnSyncLogsFromDevice.Location = new Point(24, 25);
            btnSyncLogsFromDevice.Name = "btnSyncLogsFromDevice";
            btnSyncLogsFromDevice.Size = new Size(212, 52);
            btnSyncLogsFromDevice.TabIndex = 0;
            btnSyncLogsFromDevice.Text = "فراخوانی ترددها از دستگاه";
            btnSyncLogsFromDevice.UseVisualStyleBackColor = true;
            btnSyncLogsFromDevice.Click += btnSyncLogsFromDevice_Click;
            // 
            // tabPageEmployees
            // 
            tabPageEmployees.Controls.Add(splitContainerEmployees);
            tabPageEmployees.Location = new Point(4, 35);
            tabPageEmployees.Name = "tabPageEmployees";
            tabPageEmployees.Size = new Size(1272, 659);
            tabPageEmployees.TabIndex = 2;
            tabPageEmployees.Text = "مدیریت کارمندان";
            tabPageEmployees.UseVisualStyleBackColor = true;
            tabPageEmployees.Enter += tabPageEmployees_Enter;
            // 
            // splitContainerEmployees
            // 
            splitContainerEmployees.Dock = DockStyle.Fill;
            splitContainerEmployees.FixedPanel = FixedPanel.Panel2;
            splitContainerEmployees.IsSplitterFixed = true;
            splitContainerEmployees.Location = new Point(0, 0);
            splitContainerEmployees.Name = "splitContainerEmployees";
            // 
            // splitContainerEmployees.Panel1
            // 
            splitContainerEmployees.Panel1.Controls.Add(dgvEmployees);
            splitContainerEmployees.Panel1.Controls.Add(panel2);
            splitContainerEmployees.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainerEmployees.Panel2
            // 
            splitContainerEmployees.Panel2.Controls.Add(panel3);
            splitContainerEmployees.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainerEmployees.Size = new Size(1272, 659);
            splitContainerEmployees.SplitterDistance = 1008;
            splitContainerEmployees.TabIndex = 0;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.ContextMenuStrip = cmsEmployeeActions;
            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.Location = new Point(0, 77);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(1008, 582);
            dgvEmployees.TabIndex = 1;
            dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
            // 
            // cmsEmployeeActions
            // 
            cmsEmployeeActions.Items.AddRange(new ToolStripItem[] { tsmiEditEmployee, tsmiToggleActive, toolStripSeparator1, tsmiAddManualLog, tsmiViewReports });
            cmsEmployeeActions.Name = "cmsEmployeeActions";
            cmsEmployeeActions.RightToLeft = RightToLeft.Yes;
            cmsEmployeeActions.Size = new Size(193, 98);
            cmsEmployeeActions.Opening += cmsEmployeeActions_Opening;
            // 
            // tsmiEditEmployee
            // 
            tsmiEditEmployee.Name = "tsmiEditEmployee";
            tsmiEditEmployee.Size = new Size(192, 22);
            tsmiEditEmployee.Text = "مشاهده / ویرایش کاربر";
            tsmiEditEmployee.Click += tsmiEditEmployee_Click;
            // 
            // tsmiToggleActive
            // 
            tsmiToggleActive.Name = "tsmiToggleActive";
            tsmiToggleActive.Size = new Size(192, 22);
            tsmiToggleActive.Text = "فعالسازی / غیرفعالسازی";
            tsmiToggleActive.Click += tsmiToggleActive_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(189, 6);
            // 
            // tsmiAddManualLog
            // 
            tsmiAddManualLog.Name = "tsmiAddManualLog";
            tsmiAddManualLog.Size = new Size(192, 22);
            tsmiAddManualLog.Text = "اضافه کردن تردد دستی";
            // 
            // tsmiViewReports
            // 
            tsmiViewReports.Name = "tsmiViewReports";
            tsmiViewReports.Size = new Size(192, 22);
            tsmiViewReports.Text = "دریافت گزارشات";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClearSearch);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label11);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1008, 77);
            panel2.TabIndex = 0;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(19, 17);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(107, 41);
            btnClearSearch.TabIndex = 4;
            btnClearSearch.Text = "حذف فیلتر";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(132, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(107, 41);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "جستجو";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(244, 21);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(262, 33);
            txtSearch.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(512, 24);
            label5.Name = "label5";
            label5.Size = new Size(58, 26);
            label5.TabIndex = 1;
            label5.Text = "جستجو:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label11.Location = new Point(855, 14);
            label11.Name = "label11";
            label11.Size = new Size(143, 33);
            label11.TabIndex = 0;
            label11.Text = "اطلاعات کارمندان";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnSyncAllBiometrics);
            panel3.Controls.Add(btnEditEmployee);
            panel3.Controls.Add(btnSyncFromDevice);
            panel3.Controls.Add(btnAddNewEmployee);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(260, 659);
            panel3.TabIndex = 0;
            // 
            // btnSyncAllBiometrics
            // 
            btnSyncAllBiometrics.Location = new Point(24, 256);
            btnSyncAllBiometrics.Name = "btnSyncAllBiometrics";
            btnSyncAllBiometrics.Size = new Size(212, 68);
            btnSyncAllBiometrics.TabIndex = 3;
            btnSyncAllBiometrics.Text = "دریافت تمام اطلاعات بایومتریک";
            btnSyncAllBiometrics.UseVisualStyleBackColor = true;
            btnSyncAllBiometrics.Click += btnSyncAllBiometrics_Click;
            // 
            // btnEditEmployee
            // 
            btnEditEmployee.Location = new Point(24, 102);
            btnEditEmployee.Name = "btnEditEmployee";
            btnEditEmployee.Size = new Size(212, 52);
            btnEditEmployee.TabIndex = 1;
            btnEditEmployee.Text = "مشاهده / ویرایش کاربر";
            btnEditEmployee.UseVisualStyleBackColor = true;
            btnEditEmployee.Click += btnEditEmployee_Click;
            // 
            // btnSyncFromDevice
            // 
            btnSyncFromDevice.Location = new Point(24, 179);
            btnSyncFromDevice.Name = "btnSyncFromDevice";
            btnSyncFromDevice.Size = new Size(212, 52);
            btnSyncFromDevice.TabIndex = 2;
            btnSyncFromDevice.Text = "دریافت کاربران از دستگاه";
            btnSyncFromDevice.UseVisualStyleBackColor = true;
            btnSyncFromDevice.Click += btnSyncFromDevice_Click;
            // 
            // btnAddNewEmployee
            // 
            btnAddNewEmployee.Location = new Point(24, 25);
            btnAddNewEmployee.Name = "btnAddNewEmployee";
            btnAddNewEmployee.Size = new Size(212, 52);
            btnAddNewEmployee.TabIndex = 0;
            btnAddNewEmployee.Text = "تعریف کاربر جدید";
            btnAddNewEmployee.UseVisualStyleBackColor = true;
            btnAddNewEmployee.Click += btnAddNewEmployee_Click;
            // 
            // tabPageReports
            // 
            tabPageReports.Controls.Add(panel7);
            tabPageReports.Controls.Add(dgvEmployeeWorkLog);
            tabPageReports.Controls.Add(panel6);
            tabPageReports.Location = new Point(4, 35);
            tabPageReports.Name = "tabPageReports";
            tabPageReports.Size = new Size(1272, 659);
            tabPageReports.TabIndex = 3;
            tabPageReports.Text = "گزارشات کارکرد";
            tabPageReports.UseVisualStyleBackColor = true;
            tabPageReports.Enter += tabPageWorkLogs_Enter;
            // 
            // panel7
            // 
            panel7.Controls.Add(label14);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(260, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(1012, 77);
            panel7.TabIndex = 5;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("B Nazanin", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label14.Location = new Point(858, 14);
            label14.Name = "label14";
            label14.Size = new Size(143, 33);
            label14.TabIndex = 0;
            label14.Text = "اطلاعات کارمندان";
            // 
            // dgvEmployeeWorkLog
            // 
            dgvEmployeeWorkLog.AllowUserToAddRows = false;
            dgvEmployeeWorkLog.AllowUserToDeleteRows = false;
            dgvEmployeeWorkLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployeeWorkLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployeeWorkLog.ContextMenuStrip = cmsEmployeeActions;
            dgvEmployeeWorkLog.Dock = DockStyle.Bottom;
            dgvEmployeeWorkLog.Location = new Point(260, 83);
            dgvEmployeeWorkLog.MultiSelect = false;
            dgvEmployeeWorkLog.Name = "dgvEmployeeWorkLog";
            dgvEmployeeWorkLog.ReadOnly = true;
            dgvEmployeeWorkLog.RowHeadersVisible = false;
            dgvEmployeeWorkLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployeeWorkLog.Size = new Size(1012, 576);
            dgvEmployeeWorkLog.TabIndex = 4;
            dgvEmployeeWorkLog.CellDoubleClick += dgvEmployeeWorkLog_CellDoubleClick;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnSearchEmployeeWorkLogClear);
            panel6.Controls.Add(label16);
            panel6.Controls.Add(txtSearchEmployeeWorkLog);
            panel6.Controls.Add(btnSearchEmployeeWorkLog);
            panel6.Controls.Add(label15);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(endDateTimePicker);
            panel6.Controls.Add(startDateTimePicker);
            panel6.Controls.Add(button3);
            panel6.Controls.Add(button2);
            panel6.Controls.Add(button1);
            panel6.Dock = DockStyle.Left;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(260, 659);
            panel6.TabIndex = 3;
            // 
            // btnSearchEmployeeWorkLogClear
            // 
            btnSearchEmployeeWorkLogClear.Location = new Point(24, 225);
            btnSearchEmployeeWorkLogClear.Name = "btnSearchEmployeeWorkLogClear";
            btnSearchEmployeeWorkLogClear.Size = new Size(99, 41);
            btnSearchEmployeeWorkLogClear.TabIndex = 4;
            btnSearchEmployeeWorkLogClear.Text = "حذف فیلتر";
            btnSearchEmployeeWorkLogClear.UseVisualStyleBackColor = true;
            btnSearchEmployeeWorkLogClear.Click += btnSearchEmployeeWorkLogClear_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(146, 131);
            label16.Name = "label16";
            label16.Size = new Size(73, 26);
            label16.TabIndex = 5;
            label16.Text = "تاریخ پایان";
            // 
            // txtSearchEmployeeWorkLog
            // 
            txtSearchEmployeeWorkLog.Location = new Point(24, 175);
            txtSearchEmployeeWorkLog.Name = "txtSearchEmployeeWorkLog";
            txtSearchEmployeeWorkLog.Size = new Size(116, 33);
            txtSearchEmployeeWorkLog.TabIndex = 2;
            // 
            // btnSearchEmployeeWorkLog
            // 
            btnSearchEmployeeWorkLog.Location = new Point(129, 225);
            btnSearchEmployeeWorkLog.Name = "btnSearchEmployeeWorkLog";
            btnSearchEmployeeWorkLog.Size = new Size(107, 41);
            btnSearchEmployeeWorkLog.TabIndex = 3;
            btnSearchEmployeeWorkLog.Text = "جستجو";
            btnSearchEmployeeWorkLog.UseVisualStyleBackColor = true;
            btnSearchEmployeeWorkLog.Click += btnSearchEmployeeWorkLog_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(146, 84);
            label15.Name = "label15";
            label15.Size = new Size(77, 26);
            label15.TabIndex = 5;
            label15.Text = "تاریخ شروع";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(146, 178);
            label9.Name = "label9";
            label9.Size = new Size(99, 26);
            label9.TabIndex = 1;
            label9.Text = "کد کاربری یا نام";
            // 
            // endDateTimePicker
            // 
            endDateTimePicker.Location = new Point(24, 126);
            endDateTimePicker.Name = "endDateTimePicker";
            endDateTimePicker.Size = new Size(116, 33);
            endDateTimePicker.TabIndex = 4;
            endDateTimePicker.Value = new DateTime(2025, 10, 23, 3, 45, 16, 298);
            // 
            // startDateTimePicker
            // 
            startDateTimePicker.Location = new Point(24, 79);
            startDateTimePicker.Name = "startDateTimePicker";
            startDateTimePicker.Size = new Size(116, 33);
            startDateTimePicker.TabIndex = 4;
            startDateTimePicker.Value = new DateTime(2025, 9, 23, 3, 45, 16, 299);
            // 
            // button3
            // 
            button3.Location = new Point(24, 358);
            button3.Name = "button3";
            button3.Size = new Size(212, 52);
            button3.TabIndex = 3;
            button3.Text = "تولید گزارش گروهی";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnGeneralExportWorkSummary_Click;
            // 
            // button2
            // 
            button2.Location = new Point(24, 287);
            button2.Name = "button2";
            button2.Size = new Size(212, 52);
            button2.TabIndex = 3;
            button2.Text = "تولید گزارش فردی";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnExportWorkSummary_Click;
            // 
            // button1
            // 
            button1.Location = new Point(24, 11);
            button1.Name = "button1";
            button1.Size = new Size(212, 52);
            button1.TabIndex = 3;
            button1.Text = "تولید گزارش کارکرد کلی";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnGeneralWorkLogGenerate_Click;
            // 
            // tabPageSettings
            // 
            tabPageSettings.Controls.Add(groupBoxAppSettings);
            tabPageSettings.Controls.Add(groupBoxPassword);
            tabPageSettings.Location = new Point(4, 35);
            tabPageSettings.Name = "tabPageSettings";
            tabPageSettings.Size = new Size(1272, 659);
            tabPageSettings.TabIndex = 4;
            tabPageSettings.Text = "تنظیمات برنامه";
            tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // groupBoxAppSettings
            // 
            groupBoxAppSettings.Controls.Add(btnSaveAppSettings);
            groupBoxAppSettings.Controls.Add(chkShowInOutMode);
            groupBoxAppSettings.Controls.Add(chkEnableLogging);
            groupBoxAppSettings.Location = new Point(840, 157);
            groupBoxAppSettings.Name = "groupBoxAppSettings";
            groupBoxAppSettings.Size = new Size(424, 185);
            groupBoxAppSettings.TabIndex = 1;
            groupBoxAppSettings.TabStop = false;
            groupBoxAppSettings.Text = "تنظیمات عمومی";
            // 
            // btnSaveAppSettings
            // 
            btnSaveAppSettings.Location = new Point(23, 120);
            btnSaveAppSettings.Name = "btnSaveAppSettings";
            btnSaveAppSettings.Size = new Size(155, 49);
            btnSaveAppSettings.TabIndex = 4;
            btnSaveAppSettings.Text = "ذخیره تنظیمات";
            btnSaveAppSettings.UseVisualStyleBackColor = true;
            btnSaveAppSettings.Click += btnSaveAppSettings_Click;
            // 
            // chkShowInOutMode
            // 
            chkShowInOutMode.AutoSize = true;
            chkShowInOutMode.Location = new Point(220, 84);
            chkShowInOutMode.Name = "chkShowInOutMode";
            chkShowInOutMode.Size = new Size(208, 30);
            chkShowInOutMode.TabIndex = 3;
            chkShowInOutMode.Text = "نمایش ستون نوع تردد در گزارش";
            chkShowInOutMode.UseVisualStyleBackColor = true;
            // 
            // chkEnableLogging
            // 
            chkEnableLogging.AutoSize = true;
            chkEnableLogging.Location = new Point(288, 41);
            chkEnableLogging.Name = "chkEnableLogging";
            chkEnableLogging.Size = new Size(117, 30);
            chkEnableLogging.TabIndex = 2;
            chkEnableLogging.Text = "فعال سازی لاگ";
            chkEnableLogging.UseVisualStyleBackColor = true;
            // 
            // groupBoxPassword
            // 
            groupBoxPassword.Controls.Add(btnChangePassword);
            groupBoxPassword.Controls.Add(txtNewPassword);
            groupBoxPassword.Controls.Add(lblNewPassword);
            groupBoxPassword.Location = new Point(640, 17);
            groupBoxPassword.Name = "groupBoxPassword";
            groupBoxPassword.Size = new Size(624, 137);
            groupBoxPassword.TabIndex = 0;
            groupBoxPassword.TabStop = false;
            groupBoxPassword.Text = "تغییر رمز عبور";
            // 
            // btnChangePassword
            // 
            btnChangePassword.Location = new Point(73, 56);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(155, 33);
            btnChangePassword.TabIndex = 2;
            btnChangePassword.Text = "تایید";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(296, 56);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '*';
            txtNewPassword.Size = new Size(225, 33);
            txtNewPassword.TabIndex = 1;
            // 
            // lblNewPassword
            // 
            lblNewPassword.Location = new Point(527, 56);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(91, 37);
            lblNewPassword.TabIndex = 0;
            lblNewPassword.Text = "رمز عبور جدید:";
            lblNewPassword.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tabPageLogs
            // 
            tabPageLogs.Controls.Add(rtbLogContent);
            tabPageLogs.Controls.Add(panel1);
            tabPageLogs.Location = new Point(4, 35);
            tabPageLogs.Name = "tabPageLogs";
            tabPageLogs.Size = new Size(1272, 659);
            tabPageLogs.TabIndex = 5;
            tabPageLogs.Text = "لاگ ها";
            tabPageLogs.UseVisualStyleBackColor = true;
            // 
            // rtbLogContent
            // 
            rtbLogContent.BackColor = Color.FromArgb(28, 28, 28);
            rtbLogContent.BorderStyle = BorderStyle.None;
            rtbLogContent.Dock = DockStyle.Fill;
            rtbLogContent.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbLogContent.ForeColor = Color.White;
            rtbLogContent.Location = new Point(0, 71);
            rtbLogContent.Name = "rtbLogContent";
            rtbLogContent.ReadOnly = true;
            rtbLogContent.RightToLeft = RightToLeft.No;
            rtbLogContent.Size = new Size(1272, 588);
            rtbLogContent.TabIndex = 1;
            rtbLogContent.Text = "";
            // 
            // panel1
            // 
            panel1.Controls.Add(cmbLogFiles);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1272, 71);
            panel1.TabIndex = 0;
            // 
            // cmbLogFiles
            // 
            cmbLogFiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLogFiles.FormattingEnabled = true;
            cmbLogFiles.Location = new Point(941, 20);
            cmbLogFiles.Name = "cmbLogFiles";
            cmbLogFiles.Size = new Size(211, 34);
            cmbLogFiles.TabIndex = 1;
            cmbLogFiles.SelectedIndexChanged += cmbLogFiles_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.Location = new Point(1158, 18);
            label3.Name = "label3";
            label3.Size = new Size(106, 37);
            label3.TabIndex = 0;
            label3.Text = "انتخاب فایل:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tabPageAbout
            // 
            tabPageAbout.Controls.Add(pictureBox1);
            tabPageAbout.Controls.Add(linkLabelSupport);
            tabPageAbout.Controls.Add(labelCopyright);
            tabPageAbout.Controls.Add(labelVersion);
            tabPageAbout.Controls.Add(labelAppName);
            tabPageAbout.Location = new Point(4, 35);
            tabPageAbout.Name = "tabPageAbout";
            tabPageAbout.Size = new Size(1272, 659);
            tabPageAbout.TabIndex = 6;
            tabPageAbout.Text = "درباره نرم افزار";
            tabPageAbout.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = Properties.Resources.pantil_logo;
            pictureBox1.Location = new Point(569, 76);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(142, 135);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // linkLabelSupport
            // 
            linkLabelSupport.Anchor = AnchorStyles.Top;
            linkLabelSupport.Location = new Point(390, 354);
            linkLabelSupport.Name = "linkLabelSupport";
            linkLabelSupport.Size = new Size(500, 33);
            linkLabelSupport.TabIndex = 3;
            linkLabelSupport.TabStop = true;
            linkLabelSupport.Text = "پشتیبانی و راهنما";
            linkLabelSupport.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelCopyright
            // 
            labelCopyright.Anchor = AnchorStyles.Top;
            labelCopyright.Location = new Point(390, 315);
            labelCopyright.Name = "labelCopyright";
            labelCopyright.Size = new Size(500, 33);
            labelCopyright.TabIndex = 2;
            labelCopyright.Text = "© 2025 - DakhmeApps";
            labelCopyright.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelVersion
            // 
            labelVersion.Anchor = AnchorStyles.Top;
            labelVersion.Location = new Point(390, 276);
            labelVersion.Name = "labelVersion";
            labelVersion.Size = new Size(500, 33);
            labelVersion.TabIndex = 1;
            labelVersion.Text = "نسخه 1.0.0";
            labelVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelAppName
            // 
            labelAppName.Anchor = AnchorStyles.Top;
            labelAppName.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            labelAppName.Location = new Point(390, 217);
            labelAppName.Name = "labelAppName";
            labelAppName.Size = new Size(500, 53);
            labelAppName.TabIndex = 0;
            labelAppName.Text = "سامانه مدیریت حضور و غیاب پانتیل";
            labelAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelStartDate
            // 
            labelStartDate.Location = new Point(0, 0);
            labelStartDate.Name = "labelStartDate";
            labelStartDate.Size = new Size(100, 23);
            labelStartDate.TabIndex = 0;
            // 
            // labelEndDate
            // 
            labelEndDate.Location = new Point(0, 0);
            labelEndDate.Name = "labelEndDate";
            labelEndDate.Size = new Size(100, 23);
            labelEndDate.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(tabControlMain);
            Controls.Add(statusStrip1);
            Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6, 7, 6, 7);
            MaximizeBox = false;
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "سامانه مدیریت حضور و غیاب پانتیل";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabPageDevice.ResumeLayout(false);
            groupBoxDeviceInfo.ResumeLayout(false);
            groupBoxDeviceActions.ResumeLayout(false);
            groupBoxConnection.ResumeLayout(false);
            groupBoxConnection.PerformLayout();
            tabPageWorkHours.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceLogs).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            tabPageEmployees.ResumeLayout(false);
            splitContainerEmployees.Panel1.ResumeLayout(false);
            splitContainerEmployees.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerEmployees).EndInit();
            splitContainerEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            cmsEmployeeActions.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            tabPageReports.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployeeWorkLog).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            tabPageSettings.ResumeLayout(false);
            groupBoxAppSettings.ResumeLayout(false);
            groupBoxAppSettings.PerformLayout();
            groupBoxPassword.ResumeLayout(false);
            groupBoxPassword.PerformLayout();
            tabPageLogs.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tabPageAbout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageDevice;
        private System.Windows.Forms.TabPage tabPageWorkHours;
        private System.Windows.Forms.TabPage tabPageEmployees;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.TabPage tabPageLogs;
        private System.Windows.Forms.TabPage tabPageAbout;
        private System.Windows.Forms.GroupBox groupBoxPassword;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbLogFiles;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox rtbLogContent;
        private System.Windows.Forms.CheckBox chkEnableLogging;
        private System.Windows.Forms.GroupBox groupBoxConnection;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxDeviceActions;
        private System.Windows.Forms.Button btnSyncTime;
        private System.Windows.Forms.Button btnRestartDevice;
        private System.Windows.Forms.Button btnGetDeviceInfo;
        private System.Windows.Forms.GroupBox groupBoxDeviceInfo;
        private System.Windows.Forms.Button btnRefreshInfo;
        private System.Windows.Forms.Label lblDeviceName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFirmware;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblDeviceTime;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblUserCount;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblLogCount;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblFingerprintCount;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label labelAppName;
        private System.Windows.Forms.Label labelVersion;
        private System.Windows.Forms.Label labelCopyright;
        private System.Windows.Forms.LinkLabel linkLabelSupport;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.SplitContainer splitContainerEmployees;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnAddNewEmployee;
        private System.Windows.Forms.Button btnSyncFromDevice;
        private System.Windows.Forms.Button btnEditEmployee;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ContextMenuStrip cmsEmployeeActions;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditEmployee;
        private System.Windows.Forms.ToolStripMenuItem tsmiToggleActive;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiAddManualLog;
        private System.Windows.Forms.ToolStripMenuItem tsmiViewReports;
        private System.Windows.Forms.Button btnFetchDeviceDataForLog;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvAttendanceLogs;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnSyncLogsFromDevice;
        private System.Windows.Forms.Button btnManageShifts;
        private System.Windows.Forms.Button btnManageGroupLog;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbLogCount;
        private System.Windows.Forms.GroupBox groupBoxAppSettings;
        private System.Windows.Forms.CheckBox chkShowInOutMode;
        private System.Windows.Forms.Button btnSaveAppSettings;
        private System.Windows.Forms.Button btnSyncAllBiometrics;
        private Button btnGeneralWorkLogGenerate;
        private TabPage tabPageReports;
        private DataGridView dgvEmployeeWorkLog;
        private Panel panel6;
        private Panel panel7;
        private Button btnSearchEmployeeWorkLogClear;
        private Button btnSearchEmployeeWorkLog;
        private TextBox txtSearchEmployeeWorkLog;
        private Label label9;
        private Label label14;
        private Button button1;
        private DateTimePicker endDateTimePicker;
        private DateTimePicker startDateTimePicker;
        private Label label16;
        private Label label15;
        private Button button2;
        private Button button3;
    }
}

