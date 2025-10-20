using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace Demo.PL.helpers
{
    public class DecomentSettingcs
    {
        public static string Upload(IFormFile file, string FolderName)
        {
            var FolderPath= Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", FolderName);
            string FileName = $"{Guid.NewGuid()}{file.FileName}";
            string Filepath = Path.Combine(FolderPath, FileName);

             using var fs = new FileStream(Filepath, FileMode.Create);

            file.CopyTo(fs);

             return FileName;

        }
        public static void Delete(string FileName, string FolderName)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", FolderName, FileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
