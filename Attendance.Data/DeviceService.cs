// این فایل در زمان 03:30 روز 14-10-2025 - نسخه 17 تولید شده است.
using Attendance.Data.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Attendance.Data.Handlers;
using zkemkeeper;
using static System.Net.Mime.MediaTypeNames;

namespace Attendance.Data
{
    #region Main Class
    public class DeviceService
    {
        #region Fields
        private readonly CZKEM _zk;
        private const int MachineNumber = 1;
        #endregion

        #region Properties
        public bool IsConnected { get; private set; }
        #endregion

        #region Constructor
        public DeviceService()
        {
            _zk = new CZKEM();
            IsConnected = false;
        }
        #endregion

        #region Connection Management
        public (bool Success, string Message) Connect(string ip, int port)
        {
            if (IsConnected)
            {
                return (true, "اتصال از قبل برقرار است.");
            }

            IsConnected = _zk.Connect_Net(ip, port);

            if (IsConnected)
            {
                return (true, $"اتصال به دستگاه {ip} با موفقیت برقرار شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"اتصال به دستگاه برقرار نشد. کد خطا: {errorCode}");
        }

        public void Disconnect()
        {
            if (IsConnected)
            {
                _zk.Disconnect();
                IsConnected = false;
            }
        }
        #endregion

        #region Device Information & Status
        public (bool Success, string Message) GetDeviceInfo()
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            string firmwareVersion = null;
            if (_zk.GetFirmwareVersion(MachineNumber, ref firmwareVersion) && !string.IsNullOrEmpty(firmwareVersion))
            {
                return (true, $"Firmware Version: {firmwareVersion}");
            }

            string sdkVersion = null;
            if (_zk.GetSDKVersion(ref sdkVersion) && !string.IsNullOrEmpty(sdkVersion))
            {
                return (true, $"SDK Version: {sdkVersion}");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در دریافت اطلاعات. کد خطا: {errorCode}");
        }

        public (bool Success, DeviceInfo Info, string Message) GetDeviceStatusInfo()
        {
            if (!IsConnected) return (false, null, "ابتدا به دستگاه متصل شوید.");

            try
            {
                var deviceInfo = new DeviceInfo();
                int userCount = 0, logCount = 0, fpCount = 0, adminCount = 0;

                _zk.GetDeviceStatus(MachineNumber, 6, ref userCount);
                _zk.GetDeviceStatus(MachineNumber, 1, ref logCount);
                _zk.GetDeviceStatus(MachineNumber, 2, ref fpCount);
                _zk.GetDeviceStatus(MachineNumber, 5, ref adminCount);

                deviceInfo.UserCount = userCount;
                deviceInfo.LogCount = logCount;
                deviceInfo.FingerprintCount = fpCount;
                deviceInfo.AdminCount = adminCount;

                string firmware = null;
                _zk.GetFirmwareVersion(MachineNumber, ref firmware);
                deviceInfo.FirmwareVersion = firmware;

                string deviceName = "";
                _zk.GetDeviceStrInfo(MachineNumber, 1, out deviceName);
                deviceInfo.DeviceName = deviceName;

                int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0;
                _zk.GetDeviceTime(MachineNumber, ref year, ref month, ref day, ref hour, ref minute, ref second);
                if (year > 2000) deviceInfo.DeviceTime = new DateTime(year, month, day, hour, minute, second);

                return (true, deviceInfo, "اطلاعات با موفقیت دریافت شد.");
            }
            catch (Exception ex)
            {
                Logger.Error("Error getting device status info.", ex);
                return (false, null, $"یک خطای داخلی رخ داد: {ex.Message}");
            }
        }
        #endregion

        #region Device Control
        public (bool Success, string Message) SyncTime()
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            if (_zk.SetDeviceTime(MachineNumber))
            {
                return (true, "ساعت دستگاه با موفقیت همگام‌سازی شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در همگام‌سازی. کد خطا: {errorCode}");
        }

        public (bool Success, string Message) RestartDevice()
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            if (_zk.RestartDevice(MachineNumber))
            {
                IsConnected = false;
                return (true, "دستور راه‌اندازی مجدد به دستگاه ارسال شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در ارسال دستور. کد خطا: {errorCode}");
        }

        public (bool Success, string Message) ClearAttendanceLogs()
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            if (_zk.ClearGLog(MachineNumber))
            {
                return (true, "تمام رکوردهای تردد از روی حافظه دستگاه پاک شدند.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در پاک کردن ترددها. کد خطا: {errorCode}");
        }
        #endregion

        #region User & Biometric Management
        public (bool Success, List<DeviceUser> Users, string Message) GetAllUsersFromDevice()
        {
            if (!IsConnected) return (false, null, "ابتدا به دستگاه متصل شوید.");

            var users = new List<DeviceUser>();
            _zk.EnableDevice(MachineNumber, false);

            if (_zk.ReadAllUserID(MachineNumber))
            {
                string userId = "", name = "", password = "";
                int privilege = 0;
                bool enabled = false;

                while (_zk.SSR_GetAllUserInfo(MachineNumber, out userId, out name, out password, out privilege, out enabled))
                {
                    users.Add(new DeviceUser
                    {
                        UserId = userId,
                        Name = name,
                        Password = password,
                        Privilege = privilege,
                        IsEnabled = enabled
                    });
                }
            }
            else
            {
                _zk.EnableDevice(MachineNumber, true);
                int errorCode = 0;
                _zk.GetLastError(ref errorCode);
                return (false, null, $"خطا در خواندن کاربران. کد خطا: {errorCode}");
            }

            _zk.EnableDevice(MachineNumber, true);
            return (true, users, $"{users.Count} کاربر از دستگاه خوانده شد.");
        }

        public (bool Success, string Message) SetUserOnDevice(string userid, string name, string Password, bool enabled)
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            if (_zk.SSR_SetUserInfo(0, userid, name, Password, 0, enabled))
            {
                return (true, "اطلاعات کاربر با موفقیت روی دستگاه ثبت شد..");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در ارسال کاربر روی دستگاه. کد خطا: {errorCode}");
        }
        public (bool Success, string Message, Dictionary<int, string> Templates) GetUserBiometricTemplates(string userId)
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.", null);

            var templates = new Dictionary<int, string>();
            _zk.EnableDevice(MachineNumber, false);

            for (int fingerIndex = 0; fingerIndex < 10; fingerIndex++)
            {
                string template = "";
                int templateLength = 0;
                int flag = 0;

                if (_zk.GetUserTmpExStr(MachineNumber, userId, fingerIndex, out flag, out template, out templateLength))
                {
                    if (!string.IsNullOrEmpty(template) && templateLength > 0)
                    {
                        templates[fingerIndex] = template;
                    }
                }
                else
                {
                    int errorCode = 0;
                    _zk.GetLastError(ref errorCode);
                    Logger.Warning($"Could not get template for user {userId}, finger {fingerIndex}. Error code: {errorCode}");
                }
            }


            _zk.EnableDevice(MachineNumber, true);



            if (templates.Any())
            {
                return (true, $"{templates.Count} قالب اثر انگشت برای کاربر دریافت شد.", templates);
            }

            return (false, "هیچ قالب اثر انگشتی برای این کاربر روی دستگاه یافت نشد.", null);
        }


        //public Image Base64ToImage(string base64String)
        //{
        //    // Convert base 64 string to byte[]
        //    byte[] imageBytes = Convert.FromBase64String(base64String);
        //    // Convert byte[] to Image
        //    using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
        //    {
        //        Image image = Image.FromStream(ms, true);
        //        return image;
        //    }
        //}

        public (bool Success, string Message) SetUserBiometricTemplate(string userId, int fingerIndex, string template)
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            _zk.EnableDevice(MachineNumber, false);
            bool result = _zk.SetUserTmpExStr(MachineNumber, userId, fingerIndex, 1, template);
            _zk.EnableDevice(MachineNumber, true);

            if (result)
            {
                return (true, $"اثر انگشت {fingerIndex} برای کاربر با موفقیت روی دستگاه ثبت شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در ثبت اثر انگشت. کد خطا: {errorCode}");
        }
        #endregion

        #region Attendance Log Management
        public (bool Success, List<AttendanceLog> Logs, string Message) GetAttendanceLogsFromDevice()
        {
            if (!IsConnected) return (false, null, "ابتدا به دستگاه متصل شوید.");

            var logs = new List<AttendanceLog>();
            _zk.EnableDevice(MachineNumber, false);

            if (_zk.ReadGeneralLogData(MachineNumber))
            {
                string userId;
                int verifyMode, inOutMode, year, month, day, hour, minute, second, workCode = 0;

                while (_zk.SSR_GetGeneralLogData(MachineNumber, out userId, out verifyMode,
                           out inOutMode, out year, out month, out day, out hour, out minute, out second, ref workCode))
                {
                    if (year > 2000)
                    {
                        logs.Add(new AttendanceLog
                        {
                            UserId = userId,
                            RecordTime = new DateTime(year, month, day, hour, minute, second),
                            VerifyMode = verifyMode,
                            InOutMode = inOutMode
                        });
                    }
                }
            }
            else
            {
                _zk.EnableDevice(MachineNumber, true);
                int errorCode = 0;
                _zk.GetLastError(ref errorCode);
                return (false, null, $"خطا در خواندن ترددها. کد خطا: {errorCode}");
            }

            _zk.EnableDevice(MachineNumber, true);
            return (true, logs, $"{logs.Count} رکورد تردد از دستگاه خوانده شد.");
        }
        #endregion

        #region User Photo Management

        public (bool success, string Message) GetUserPicture(string userId)
        {
            string pictureFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DakhmeApps", "AttPon", "Pictures", $"{userId}.jpg");
            try
            {

                if (_zk.DownloadUserPhotoDataStr(MachineNumber, $"{userId}.jpg", out var dataStr, out _))
                {

                    var bytes = Convert.FromBase64String(dataStr);
                    using (var imageFile = new FileStream(pictureFilePath, FileMode.Create))
                    {
                        imageFile.Write(bytes, 0, bytes.Length);
                        imageFile.Flush();
                    }
                    return (true, "عکس کاربر با موفقیت دریافت و در پوشه مورد نظر ذخیره شد.");

                }

                int errorCode = 0;
                _zk.GetLastError(ref errorCode);
                return (false, $"خطا در دریافت عکس کاربران. کد خطا: {errorCode}");

            }
            catch (Exception e)
            {
                Console.WriteLine(e);


                int errorCode = 0;
                _zk.GetLastError(ref errorCode);
                return (false, $"خطا در دریافت عکس کاربران. کد خطا: {errorCode}");

                throw;
            }


        }
        public (bool Success, string Message) GetAllUserPhotos(string photoDirectory)
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            _zk.EnableDevice(MachineNumber, false);
            bool result = _zk.GetAllUserPhoto(MachineNumber, photoDirectory);
            _zk.EnableDevice(MachineNumber, true);

            if (result)
            {
                return (true, "عکس تمام کاربران با موفقیت دریافت و در پوشه مورد نظر ذخیره شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در دریافت عکس کاربران. کد خطا: {errorCode}");
        }

        public (bool Success, string Message) SetUserPhoto(string userId, string photoPath)
        {
            if (!IsConnected) return (false, "ابتدا به دستگاه متصل شوید.");

            if (!File.Exists(photoPath))
            {
                return (false, "فایل عکس مورد نظر یافت نشد.");
            }

            var base64pic = new ImageProcessor().ProcessImageInMemory(photoPath);


            _zk.EnableDevice(MachineNumber, false);

            //bool result = _zk.UploadUserPhotoDataStr(MachineNumber, $"{userId}.jpg", base64pic, base64pic.Length);
            bool result = _zk.UploadUserPhoto(MachineNumber, photoPath);
            _zk.EnableDevice(MachineNumber, true);

            if (result)
            {
                return (true, "عکس کاربر با موفقیت روی دستگاه ارسال شد.");
            }

            int errorCode = 0;
            _zk.GetLastError(ref errorCode);
            return (false, $"خطا در ارسال عکس. کد خطا: {errorCode}");
        }
        #endregion
    }
    #endregion
}

