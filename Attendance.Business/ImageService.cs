// این فایل در زمان 04:00 روز 14-10-2025 - نسخه 19 تولید شده است.
using Attendance.Data;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using Attendance.Data.Models;

namespace Attendance.Business
{
    #region Main Class
    public class ImageService
    {
        #region Public Methods
        public (bool Success, string Message) ProcessAndSaveUserPhoto(string sourceImagePath, string destinationJpgPath)
        {
            try
            {
                const int targetWidth = 240;
                const int targetHeight = 320;

                using (var sourceImage = Image.FromFile(sourceImagePath))
                {
                    using (var newImage = new Bitmap(targetWidth, targetHeight))
                    {
                        using (var graphics = Graphics.FromImage(newImage))
                        {
                            graphics.SmoothingMode = SmoothingMode.AntiAlias;
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            graphics.DrawImage(sourceImage, new Rectangle(0, 0, targetWidth, targetHeight));
                        }

                        if (File.Exists(destinationJpgPath))
                        {
                            File.Delete(destinationJpgPath);
                        }
                        newImage.Save(destinationJpgPath, ImageFormat.Jpeg);
                    }
                }
                return (true, "عکس با موفقیت پردازش و ذخیره شد.");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error processing image {sourceImagePath}.", ex);
                return (false, $"خطا در پردازش عکس: {ex.Message}");
            }
        }

        public (bool Success, string Message) ConvertBmpToJpg(string bmpPath, string jpgPath)
        {
            try
            {
                using (Image bmpImage = Image.FromFile(bmpPath))
                {
                    if (File.Exists(jpgPath))
                    {
                        File.Delete(jpgPath);
                    }
                    bmpImage.Save(jpgPath, ImageFormat.Jpeg);
                }
                File.Delete(bmpPath);
                return (true, $"فایل {Path.GetFileName(bmpPath)} با موفقیت به JPG تبدیل شد.");
            }
            catch (Exception ex)
            {
                Logger.Error($"Error converting BMP to JPG for {bmpPath}.", ex);
                return (false, $"خطا در تبدیل فرمت عکس: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> DownloadAndConvertAllUserPhotos(DeviceService deviceService, List<DeviceUser> deviceUsers)
        {
            //var downloadResult = await Task.Run(() => deviceService.GetAllUserPhotos(photoDirectory));

            //if (!downloadResult.Success)
            //{
            //    return downloadResult;
            //}

            int conversionSuccessCount = 0;
            int conversionFailedCount = 0;

            //var bmpFiles = Directory.GetFiles(photoDirectory, "*.bmp");

            foreach (var deviceUser in deviceUsers)
            {
                var convertResult = await Task.Run(() => deviceService.GetUserPicture(deviceUser.UserId));
                if (convertResult.success)
                {
                    conversionSuccessCount++;
                }
                else
                {
                    conversionFailedCount++;
                }
            }

            string message = $"دریافت عکس‌ها انجام شد. تبدیل به JPG: {conversionSuccessCount} موفق, {conversionFailedCount} ناموفق.";
            return (true, message);
        }

        public Image LoadImageFromFile(string path)
        {
            if (!File.Exists(path)) return null;

            byte[] bytes = File.ReadAllBytes(path);
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }
        #endregion
    }
    #endregion
}

