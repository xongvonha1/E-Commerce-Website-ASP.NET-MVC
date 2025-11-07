using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ECommerceMVC.Helpers;

public class MyUtil
{
    public static string UploadHinh(IFormFile Hinh, string folder)
    {
        try
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Hinh", folder);

            // Tạo thư mục nếu chưa tồn tại
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // Đường dẫn đầy đủ của file
            var fullPath = Path.Combine(uploadPath, Hinh.FileName);

            // ❗Nếu file đã tồn tại => không cần tạo mới
            if (!System.IO.File.Exists(fullPath))
            {
                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    Hinh.CopyTo(fileStream);
                }
            }

            // Trả về tên file để lưu vào DB
            return Hinh.FileName;

        }
        catch (Exception ex)
        {
            return string.Empty;
        }
    }
    public static string GenerateRandomKey(int length = 5)
    {
        var pattern = "hsfaoidjiefiewhfohIDSIFSDIOJFIEIRJWE#*$^#&$#@#^#^^";
        var sb = new StringBuilder();
        var rb = new Random();
        for (int i = 0; i < length; i++)
        {
            sb.Append(pattern[rb.Next(0, pattern.Length)]);
        }
        return sb.ToString();
    }
}
