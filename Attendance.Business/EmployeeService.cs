// این فایل در زمان 03:30 روز 14-10-2025 - نسخه 17 تولید شده است.
using Attendance.Data;
using Attendance.Data.Models;
using Attendance.Data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Attendance.Business
{
    public class EmployeeService
    {
        #region Fields
        private readonly DatabaseRepository _repository;
        private readonly ImageService _imageService;
        #endregion

        #region Constructor
        public EmployeeService(DatabaseRepository repository, ImageService imageService)
        {
            _repository = repository;
            _imageService = imageService;
        }
        #endregion

        #region Public Methods
        public IEnumerable<Employee> GetAllEmployees()
        {
            return _repository.GetAllEmployees();
        }

        public Employee GetEmployee(int id)
        {
            return _repository.GetEmployee(id);
        }

        public bool DoesUserIdExist(string userId)
        {
            return _repository.DoesUserIdExist(userId);
        }

        public (bool Success, string Message) AddEmployee(Employee employee)
        {
            try
            {
                _repository.AddEmployee(employee);
                return (true, "کارمند جدید با موفقیت اضافه شد.");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to add employee.", ex);
                return (false, $"خطا در افزودن کارمند: {ex.Message}");
            }
        }

        public (bool Success, string Message) UpdateEmployee(Employee employee)
        {
            try
            {
                bool result = _repository.UpdateEmployee(employee);
                if (result)
                {
                    return (true, "اطلاعات کارمند با موفقیت بروز شد.");
                }
                return (false, "بروزرسانی اطلاعات کارمند با خطا مواجه شد.");
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to update employee ID: {employee.Id}", ex);
                return (false, $"خطا در بروزرسانی کارمند: {ex.Message}");
            }
        }

        public IEnumerable<EmployeeViewModel> GetEmployeeViewModels(string searchTerm = null)
        {
            var employees = string.IsNullOrWhiteSpace(searchTerm)
                ? _repository.GetAllEmployees()
                : _repository.SearchEmployees(searchTerm);

            var viewModels = new List<EmployeeViewModel>();

            foreach (var emp in employees)
            {
                var lastLog = _repository.GetLastLogForUser(emp.UserId);

                viewModels.Add(new EmployeeViewModel
                {
                    Id = emp.Id,
                    UserId = emp.UserId,
                    FullName = emp.FullName,
                    IsActive = emp.IsActive,
                    FingerprintCount = emp.GetFingerprintCount(),
                    LastLogTime = lastLog != null ? PersianCalendarHelper.ToPersianDateString(lastLog.RecordTime) : "ترددی ثبت نشده",
                    PresenceStatus = "نامشخص"
                });
            }
            return viewModels;
        }

        public (int newUsers, int duplicateUsers) SyncUsersFromDevice(List<DeviceUser> deviceUsers)
        {
            int newCount = 0;
            int duplicateCount = 0;

            foreach (var deviceUser in deviceUsers)
            {
                if (_repository.DoesUserIdExist(deviceUser.UserId))
                {
                    duplicateCount++;
                }
                else
                {
                    var newEmployee = new Employee
                    {
                        UserId = deviceUser.UserId,
                        FullName = string.IsNullOrWhiteSpace(deviceUser.Name) ? "نامشخص" : deviceUser.Name,
                        IsActive = deviceUser.IsEnabled,
                        Department = "نامشخص"
                    };
                    _repository.AddEmployee(newEmployee);
                    newCount++;
                }
            }
            return (newCount, duplicateCount);
        }

        public (bool Success, string Message) ProcessAndSaveUserPhoto(string sourceImagePath, string destinationJpgPath)
        {
            return _imageService.ProcessAndSaveUserPhoto(sourceImagePath, destinationJpgPath);
        }

        public void UpdateEmployeeBiometrics(Employee employee, Dictionary<int, string> templates)
        {
            if (employee == null || templates == null) return;

            employee.Finger0Template = templates.GetValueOrDefault(0);
            employee.Finger1Template = templates.GetValueOrDefault(1);
            employee.Finger2Template = templates.GetValueOrDefault(2);
            employee.Finger3Template = templates.GetValueOrDefault(3);
            employee.Finger4Template = templates.GetValueOrDefault(4);
            employee.Finger5Template = templates.GetValueOrDefault(5);
            employee.Finger6Template = templates.GetValueOrDefault(6);
            employee.Finger7Template = templates.GetValueOrDefault(7);
            employee.Finger8Template = templates.GetValueOrDefault(8);
            employee.Finger9Template = templates.GetValueOrDefault(9);

            _repository.UpdateEmployee(employee);
        }

        public async Task<(int successCount, int failedCount, string message)> SyncAllBiometricsAsync(DeviceService deviceService)
        {
            if (!deviceService.IsConnected)
            {
                return (0, 0, "ابتدا به دستگاه متصل شوید.");
            }

            var employees = _repository.GetAllEmployees().ToList();
            if (!employees.Any())
            {
                return (0, 0, "هیچ کارمندی در دیتابیس محلی برای همگام‌سازی یافت نشد.");
            }

            int successCount = 0;
            int failedCount = 0;

            await Task.Run(() =>
            {
                foreach (var emp in employees)
                {
                    var (success, _, templates) = deviceService.GetUserBiometricTemplates(emp.UserId);
                    if (success && templates != null && templates.Any())
                    {
                        UpdateEmployeeBiometrics(emp, templates);
                        successCount++;
                    }
                    else
                    {
                        failedCount++;
                    }
                }
            });

            string message = $"همگام‌سازی اطلاعات بایومتریک انجام شد.\n\n" +
                             $"موفق: {successCount} کاربر\n" +
                             $"ناموفق یا بدون قالب: {failedCount} کاربر";

            return (successCount, failedCount, message);
        }
        #endregion
    }
}

