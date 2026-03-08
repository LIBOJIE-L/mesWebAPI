using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
namespace WebApplication1.FunctionClass
{
    public class ImageToBase64
    {

        /// <summary>
        /// 将图片文件转换为 Base64 编码字符串
        /// </summary>
        /// <param name="imagePath">图片文件的完整路径</param>
        /// <param name="includeMimeType">是否包含 MIME 类型前缀（如 "data:image/jpeg;base64,"）</param>
        /// <returns>Base64 编码字符串</returns>
        public static string Converts(string imagePath, bool includeMimeType = true)
        {
            try
            {
                // 检查文件是否存在
                if (!File.Exists(imagePath))
                {
                    throw new FileNotFoundException("图片文件不存在", imagePath);
                }

                // 读取图片文件的二进制数据
                byte[] imageBytes = File.ReadAllBytes(imagePath);

                // 转换为 Base64 字符串
                string base64String = Convert.ToBase64String(imageBytes);

                // 如果需要包含 MIME 类型前缀
                if (includeMimeType)
                {
                    // 获取文件扩展名对应的 MIME 类型
                    string mimeType = GetMimeType(imagePath);
                    return $"data:{mimeType};base64,{base64String}";
                }

                return base64String;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"转换失败: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// 根据文件扩展名获取 MIME 类型
        /// </summary>
        private static string GetMimeType(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".svg" => "image/svg+xml",
                ".webp" => "image/webp",
                _ => "application/octet-stream" // 默认二进制流类型
            };
        }

        ///// <summary>
        ///// 将图片文件转换为Base64编码字符串
        ///// </summary>
        ///// <param name="imagePath">图片文件路径</param>
        ///// <param name="imageFormat">图片格式</param>
        ///// <returns>Base64编码字符串</returns>
        //public static string ConvertImageToBase64(string imagePath, ImageFormat imageFormat)
        //{
        //    // 检查文件是否存在
        //    if (!File.Exists(imagePath))
        //    {
        //        throw new FileNotFoundException("图片文件不存在", imagePath);
        //    }

        //    try
        //    {
        //        // 使用using语句确保资源正确释放
        //        using (Image image = Image.FromFile(imagePath))
        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            // 将图片保存到内存流
        //            image.Save(memoryStream, imageFormat);

        //            // 将内存流中的数据转换为字节数组
        //            byte[] imageBytes = memoryStream.ToArray();

        //            // 转换为Base64编码字符串并返回
        //            return Convert.ToBase64String(imageBytes);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // 捕获并处理所有可能的异常
        //        throw new Exception($"图片转换失败: {ex.Message}", ex);
        //    }
        //}

    }
}