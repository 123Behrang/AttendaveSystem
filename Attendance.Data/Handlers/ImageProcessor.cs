using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using Image = SixLabors.ImageSharp.Image;

namespace Attendance.Data.Handlers;

public class ImageProcessor
{
    /// <summary>
    /// روش 1: دقیقاً طبق خواسته شما (ذخیره روی فایل و خواندن مجدد)
    /// </summary>
    /// <param name="inputImagePath">مسیر فایل عکس ورودی (مثلا "C:\temp\original.png")</param>
    /// <param name="outputImagePath">مسیر فایل خروجی (مثلا "C:\temp\resized.jpg")</param>
    /// <returns>رشته Base64 از فایل ذخیره شده</returns>
    public string ProcessImageAndSaveToFile(string inputImagePath, string outputImagePath)
    {
        try
        {
            // خواندن فایل ورودی
            using (Image image = Image.Load(inputImagePath))
            {
                // مرحله 1: تغییر سایز
                // این کد به صورت پیش‌فرض تصویر را می‌کِشد (Stretch) تا دقیقاً 240x320 شود
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(240, 320),
                    Mode = ResizeMode.Crop // یا Stretch, Pad, Max
                }));

                // مرحله 2 و 3: تبدیل به JPG و ذخیره فایل
                image.Save(outputImagePath, new JpegEncoder());
            }

            // مرحله 4: خواندن فایلی که سیو شده
            byte[] imageBytes = File.ReadAllBytes(outputImagePath);

            // مرحله 5: تبدیل به Base64
            string base64String = Convert.ToBase64String(imageBytes);

            return base64String;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"خطا در پردازش تصویر: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// روش 2: روش بهینه‌تر (انجام همه‌ی عملیات در حافظه)
    /// </summary>
    /// <param name="inputImagePath">مسیر فایل عکس ورودی</param>
    /// <returns>رشته Base64 از عکس پردازش شده</returns>
    public string ProcessImageInMemory(string inputImagePath)
    {
        try
        {
            // خواندن فایل ورودی
            using (Image image = Image.Load(inputImagePath))
            {
                // مرحله 1: تغییر سایز
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(240, 320),
                    Mode = ResizeMode.Crop // یا Stretch, Pad, Max
                }));

                // مرحله 2: ذخیره به صورت JPG در یک جریان حافظه (MemoryStream)
                using (MemoryStream ms = new MemoryStream())
                {
                    image.SaveAsJpeg(ms);

                    // مرحله 3: تبدیل بایت‌های توی حافظه به Base64
                    byte[] imageBytes = ms.ToArray();
                    string base64String = Convert.ToBase64String(imageBytes);

                    return base64String;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"خطا در پردازش تصویر در حافظه: {ex.Message}");
            return null;
        }
    }
}