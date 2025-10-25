// این فایل در زمان 04:15 روز 14-10-2025 - نسخه 20 تولید شده است.
using Attendance.Business;
using Attendance.Data;
using Attendance.Data.Models;
using Attendance.Data.Shared;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Attendance.Data.Handlers;

namespace Attendance.UI
{
    #region Main Class
    public partial class EmployeeEditForm : Form
    {
        #region Fields
        private readonly EmployeeService _employeeService;
        private readonly DeviceService _deviceService;
        private readonly ImageService _imageService;
        private Employee _currentEmployee;
        private bool _isNewEmployee;
        private string _selectedPhotoPath;
        #endregion

        #region Constructor
        public EmployeeEditForm(EmployeeService employeeService, DeviceService deviceService, ImageService imageService, int? employeeId = null)
        {
            InitializeComponent();
            this.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);

            _employeeService = employeeService;
            _deviceService = deviceService;
            _imageService = imageService;

            _isNewEmployee = !employeeId.HasValue;
            _currentEmployee = _isNewEmployee ? new Employee { IsActive = true } : _employeeService.GetEmployee(employeeId.Value);

            if (_currentEmployee == null)
            {
                MessageBox.Show("کارمند مورد نظر یافت نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.Text = _isNewEmployee ? "ثبت کاربر جدید" : "ویرایش اطلاعات کاربر";
        }
        #endregion

        #region Form Events
        private void EmployeeEditForm_Load(object sender, EventArgs e)
        {
            LoadDepartments();
            PopulateForm();
            SetBiometricButtonsState();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            PopulateEmployeeFromForm();

            if (_isNewEmployee)
            {
                var (addSuccess, addMessage) = _employeeService.AddEmployee(_currentEmployee);
                if (!addSuccess)
                {
                    MessageBox.Show(addMessage, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                var (updateSuccess, updateMessage) = _employeeService.UpdateEmployee(_currentEmployee);
                if (!updateSuccess)
                {
                    MessageBox.Show(updateMessage, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(_selectedPhotoPath))
            {
                var (processSuccess, processMessage) = _employeeService.ProcessAndSaveUserPhoto(_selectedPhotoPath, _currentEmployee.PhotoPath);
                if (!processSuccess)
                {
                    MessageBox.Show(processMessage, "خطا در پردازش عکس", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void picPhoto_DoubleClick(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedPhotoPath = ofd.FileName;
                    LoadEmployeePhoto(_selectedPhotoPath);
                }
            }
        }

        private async void btnSendPhotoToDevice_Click(object sender, EventArgs e)
        {
            if ((string.IsNullOrEmpty(_currentEmployee.PhotoPath)|| !File.Exists(_currentEmployee.PhotoPath)) && string.IsNullOrWhiteSpace(_selectedPhotoPath)) 
            {
                MessageBox.Show("هیچ عکسی برای این کاربر ثبت نشده است.", "اطلاع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetFormEnabled(false, "در حال ارسال عکس به دستگاه...");

            string photoPath = _selectedPhotoPath ?? _currentEmployee.PhotoPath;

            new ImageProcessor().ProcessImageAndSaveToFile(photoPath, _currentEmployee.PhotoPath);

            var (success, message) = await Task.Run(() => _deviceService.SetUserPhoto(_currentEmployee.UserId, _currentEmployee.PhotoPath));
            SetFormEnabled(true);

            MessageBox.Show(message, success ? "موفق" : "خطا", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        private async void btnGetPhotoFromDevice_Click(object sender, EventArgs e)
        {

            SetFormEnabled(false, "در حال دریافت عکس از دستگاه...");



            //new ImageProcessor().ProcessImageAndSaveToFile(_selectedPhotoPath, _currentEmployee.PhotoPath);

            var (success, message) = await Task.Run(() => _deviceService.GetUserPicture(_currentEmployee.UserId));
            SetFormEnabled(true);

            if (success)
            {
                LoadEmployeePhoto(_currentEmployee.PhotoPath);
            }

            MessageBox.Show(message, success ? "موفق" : "خطا", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private async void btnGetBiometrics_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false, "در حال دریافت اطلاعات بایومتریک...");
            var (success, message, templates) = await Task.Run(() => _deviceService.GetUserBiometricTemplates(_currentEmployee.UserId));
            SetFormEnabled(true);

            if (success)
            {
                _employeeService.UpdateEmployeeBiometrics(_currentEmployee, templates);
                MessageBox.Show(message, "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnSendBiometrics_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false, "در حال دریافت اطلاعات بایومتریک...");
            var (success, message, templates) = await Task.Run(() => _deviceService.GetUserBiometricTemplates(_currentEmployee.UserId));
            SetFormEnabled(true);

            if (success)
            {
                _employeeService.UpdateEmployeeBiometrics(_currentEmployee, templates);
                MessageBox.Show(message, "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnSendUserInformation_Click(object sender, EventArgs e)
        {
            SetFormEnabled(false, "در حال ارسال اطلاعات کاربر...");
            var (success, message) = await Task.Run(() => _deviceService.SetUserOnDevice(_currentEmployee.UserId, _currentEmployee.FullName, _currentEmployee.Password, _currentEmployee.IsActive));
            SetFormEnabled(true);

            if (success)
            {
                MessageBox.Show(message, "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Private Helper Methods
        private void PopulateForm()
        {
            txtUserId.Text = _currentEmployee.UserId;
            txtFullName.Text = _currentEmployee.FullName;
            txtNationalCode.Text = _currentEmployee.NationalCode;
            chkIsActive.Checked = _currentEmployee.IsActive;

            if (!string.IsNullOrEmpty(_currentEmployee.Department))
            {
                cmbDepartment.SelectedItem = _currentEmployee.Department;
            }

            LoadEmployeePhoto();
        }

        private void PopulateEmployeeFromForm()
        {
            _currentEmployee.UserId = txtUserId.Text;
            _currentEmployee.FullName = txtFullName.Text;
            _currentEmployee.NationalCode = txtNationalCode.Text;
            _currentEmployee.IsActive = chkIsActive.Checked;
            _currentEmployee.Department = cmbDepartment.SelectedItem.ToString();
            _currentEmployee.ShiftId = null; // Shift is not assigned here anymore
        }

        private void LoadDepartments()
        {
            cmbDepartment.DataSource = Constants.Department.AllDepartments;
            cmbDepartment.SelectedItem = Constants.Department.Unassigned;
        }

        private void LoadEmployeePhoto(string path = null)
        {
            string photoPath = path ?? _currentEmployee.PhotoPath;
            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
            {
                try
                {
                    picPhoto.Image = _imageService.LoadImageFromFile(photoPath);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error loading photo for user {_currentEmployee.UserId}", ex);
                    picPhoto.Image = null;
                }
            }
            else
            {
                picPhoto.Image = null;
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtUserId.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("کد کاربری و نام کامل نمی‌توانند خالی باشند.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_isNewEmployee && _employeeService.DoesUserIdExist(txtUserId.Text))
            {
                MessageBox.Show("این کد کاربری قبلا ثبت شده است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SetBiometricButtonsState()
        {
            bool enabled = !_isNewEmployee && _deviceService.IsConnected;
            btnGetBiometrics.Enabled = enabled;
            btnSendPhotoToDevice.Enabled = enabled;
        }

        private void SetFormEnabled(bool enabled, string statusText = "آماده به کار")
        {
            this.Enabled = enabled;
            this.UseWaitCursor = !enabled;
            statusLabel.Text = statusText;
            Application.DoEvents();
        }
        #endregion
    }
    #endregion
}

