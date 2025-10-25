// این فایل در زمان 04:15 روز 14-10-2025 - نسخه 20 تولید شده است.
namespace Attendance.UI
{
    partial class EmployeeEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            groupBoxMain = new GroupBox();
            button3 = new Button();
            cmbShift = new ComboBox();
            label6 = new Label();
            cmbDepartment = new ComboBox();
            label5 = new Label();
            chkIsActive = new CheckBox();
            txtNationalCode = new TextBox();
            label3 = new Label();
            txtFullName = new TextBox();
            label2 = new Label();
            txtUserId = new TextBox();
            label1 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            groupBoxPhoto = new GroupBox();
            label4 = new Label();
            button2 = new Button();
            btnSendPhotoToDevice = new Button();
            picPhoto = new PictureBox();
            groupBoxBiometrics = new GroupBox();
            button1 = new Button();
            btnGetBiometrics = new Button();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            groupBoxMain.SuspendLayout();
            groupBoxPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            groupBoxBiometrics.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxMain
            // 
            groupBoxMain.Controls.Add(button3);
            groupBoxMain.Controls.Add(cmbShift);
            groupBoxMain.Controls.Add(label6);
            groupBoxMain.Controls.Add(cmbDepartment);
            groupBoxMain.Controls.Add(label5);
            groupBoxMain.Controls.Add(chkIsActive);
            groupBoxMain.Controls.Add(txtNationalCode);
            groupBoxMain.Controls.Add(label3);
            groupBoxMain.Controls.Add(txtFullName);
            groupBoxMain.Controls.Add(label2);
            groupBoxMain.Controls.Add(txtUserId);
            groupBoxMain.Controls.Add(label1);
            groupBoxMain.Location = new Point(344, 12);
            groupBoxMain.Name = "groupBoxMain";
            groupBoxMain.Size = new Size(622, 355);
            groupBoxMain.TabIndex = 0;
            groupBoxMain.TabStop = false;
            groupBoxMain.Text = "اطلاعات اصلی";
            // 
            // button3
            // 
            button3.Location = new Point(21, 294);
            button3.Name = "button3";
            button3.Size = new Size(281, 40);
            button3.TabIndex = 0;
            button3.Text = "ارسال اطلاعات کارمند به دستگاه";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnSendUserInformation_Click;
            // 
            // cmbShift
            // 
            cmbShift.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbShift.FormattingEnabled = true;
            cmbShift.Location = new Point(21, 240);
            cmbShift.Name = "cmbShift";
            cmbShift.Size = new Size(437, 34);
            cmbShift.TabIndex = 10;
            cmbShift.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(511, 243);
            label6.Name = "label6";
            label6.Size = new Size(81, 26);
            label6.TabIndex = 9;
            label6.Text = "شیفت کاری:";
            label6.Visible = false;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(21, 192);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(437, 34);
            cmbDepartment.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(525, 195);
            label5.Name = "label5";
            label5.Size = new Size(63, 26);
            label5.TabIndex = 7;
            label5.Text = "دپارتمان:";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(506, 300);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 30);
            chkIsActive.TabIndex = 6;
            chkIsActive.Text = "کاربر فعال";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtNationalCode
            // 
            txtNationalCode.Location = new Point(21, 142);
            txtNationalCode.Name = "txtNationalCode";
            txtNationalCode.Size = new Size(437, 33);
            txtNationalCode.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(537, 145);
            label3.Name = "label3";
            label3.Size = new Size(55, 26);
            label3.TabIndex = 4;
            label3.Text = "کد ملی:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(21, 92);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(437, 33);
            txtFullName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(479, 95);
            label2.Name = "label2";
            label2.Size = new Size(113, 26);
            label2.TabIndex = 2;
            label2.Text = "نام و نام خانوادگی:";
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(21, 44);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(437, 33);
            txtUserId.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(521, 51);
            label1.Name = "label1";
            label1.Size = new Size(71, 26);
            label1.TabIndex = 0;
            label1.Text = "کد کاربری:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(179, 383);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(147, 49);
            btnSave.TabIndex = 1;
            btnSave.Text = "ذخیره";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(12, 383);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(147, 49);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "انصراف";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // groupBoxPhoto
            // 
            groupBoxPhoto.Controls.Add(label4);
            groupBoxPhoto.Controls.Add(button2);
            groupBoxPhoto.Controls.Add(btnSendPhotoToDevice);
            groupBoxPhoto.Controls.Add(picPhoto);
            groupBoxPhoto.Location = new Point(12, 12);
            groupBoxPhoto.Name = "groupBoxPhoto";
            groupBoxPhoto.Size = new Size(314, 219);
            groupBoxPhoto.TabIndex = 3;
            groupBoxPhoto.TabStop = false;
            groupBoxPhoto.Text = "عکس کاربر";
            // 
            // label4
            // 
            label4.Font = new Font("B Nazanin", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            label4.Location = new Point(6, 29);
            label4.Name = "label4";
            label4.Size = new Size(127, 26);
            label4.TabIndex = 2;
            label4.Text = "(برای انتخاب دابل کلیک کنید)";
            // 
            // button2
            // 
            button2.Font = new Font("B Nazanin", 10F, FontStyle.Bold);
            button2.Location = new Point(6, 109);
            button2.Name = "button2";
            button2.Size = new Size(147, 49);
            button2.TabIndex = 1;
            button2.Text = "دریافت عکس از دستگاه";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnGetPhotoFromDevice_Click;
            // 
            // btnSendPhotoToDevice
            // 
            btnSendPhotoToDevice.Font = new Font("B Nazanin", 11F, FontStyle.Bold);
            btnSendPhotoToDevice.Location = new Point(6, 164);
            btnSendPhotoToDevice.Name = "btnSendPhotoToDevice";
            btnSendPhotoToDevice.Size = new Size(147, 49);
            btnSendPhotoToDevice.TabIndex = 1;
            btnSendPhotoToDevice.Text = "ارسال عکس به دستگاه";
            btnSendPhotoToDevice.UseVisualStyleBackColor = true;
            btnSendPhotoToDevice.Click += btnSendPhotoToDevice_Click;
            // 
            // picPhoto
            // 
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Location = new Point(157, 29);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(147, 184);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 0;
            picPhoto.TabStop = false;
            picPhoto.DoubleClick += picPhoto_DoubleClick;
            // 
            // groupBoxBiometrics
            // 
            groupBoxBiometrics.Controls.Add(button1);
            groupBoxBiometrics.Controls.Add(btnGetBiometrics);
            groupBoxBiometrics.Location = new Point(12, 237);
            groupBoxBiometrics.Name = "groupBoxBiometrics";
            groupBoxBiometrics.Size = new Size(314, 130);
            groupBoxBiometrics.TabIndex = 4;
            groupBoxBiometrics.TabStop = false;
            groupBoxBiometrics.Text = "اطلاعات بایومتریک";
            // 
            // button1
            // 
            button1.Location = new Point(6, 32);
            button1.Name = "button1";
            button1.Size = new Size(147, 83);
            button1.TabIndex = 0;
            button1.Text = "ارسال اطلاعات بایومتریک به دستگاه";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSendBiometrics_Click;
            // 
            // btnGetBiometrics
            // 
            btnGetBiometrics.Location = new Point(157, 32);
            btnGetBiometrics.Name = "btnGetBiometrics";
            btnGetBiometrics.Size = new Size(147, 83);
            btnGetBiometrics.TabIndex = 0;
            btnGetBiometrics.Text = "دریافت اطلاعات بایومتریک از دستگاه";
            btnGetBiometrics.UseVisualStyleBackColor = true;
            btnGetBiometrics.Click += btnGetBiometrics_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip1.Location = new Point(0, 448);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(978, 22);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(62, 17);
            statusLabel.Text = "آماده به کار";
            // 
            // EmployeeEditForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(11F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(978, 470);
            Controls.Add(statusStrip1);
            Controls.Add(groupBoxBiometrics);
            Controls.Add(groupBoxPhoto);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(groupBoxMain);
            Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmployeeEditForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ویرایش اطلاعات کاربر";
            Load += EmployeeEditForm_Load;
            groupBoxMain.ResumeLayout(false);
            groupBoxMain.PerformLayout();
            groupBoxPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            groupBoxBiometrics.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }
        #endregion

        private System.Windows.Forms.GroupBox groupBoxMain;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNationalCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.GroupBox groupBoxPhoto;
        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Button btnSendPhotoToDevice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxBiometrics;
        private System.Windows.Forms.Button btnGetBiometrics;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbShift;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private Button button2;
        private Button button1;
        private Button button3;
    }
}

