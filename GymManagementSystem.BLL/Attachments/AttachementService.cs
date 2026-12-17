using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace GymManagementSystem.BLL.Attachments
{
    public class AttachementService : IAttachmentService
    {
        private readonly long maxFileSize = 5* 1024*1024; // 5 MB
        private readonly ILogger<AttachementService> log;
        private readonly string[] allowedExtensions = { ".png", ".jpeg", ".jpg" };
        private readonly IWebHostEnvironment webHostEnvironment;

        public AttachementService(ILogger<AttachementService> Logger, IWebHostEnvironment WebHostEnvironment)
        {
            log = Logger;
            webHostEnvironment = WebHostEnvironment;
        }

        public bool DeleteAsync(string fileName, string FolderName)
        {
            var fullPath = Path.Combine(webHostEnvironment.ContentRootPath, FolderName, fileName);
            try
            {
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }

            catch (Exception ex)
            {
                log.LogError(ex, $"Failed To Delete File {fileName}");
                return false;
            }
        }

        public (Stream? stream, string? contentType) GetFile(string fileName, string FolderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(FolderName)) return (null ,null);

            var fullPath = Path.Combine(webHostEnvironment.ContentRootPath, FolderName, fileName);
            if (!File.Exists(fullPath)) return (null,null);

            var stream = new FileStream (fullPath,FileMode.Open,FileAccess.Read);

            var extension = Path.GetExtension(fullPath);

            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" => "image/jpg",
                ".jpeg" => "image/jpeg",
                _ => "Application/octet-stream"
            };

            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream FileStream, string FileName, string FolderName)
        {
            if (FileStream == null || !FileStream.CanRead) return null;

            if (FileStream.Length == 0) return null;

            if (FileStream.Length > maxFileSize)
            {
                log.LogError($"File Rejected, Exceeded Max Size Threshold {maxFileSize}");
                return null;
            }

            var extention = Path.GetExtension(FileName);

            if (string.IsNullOrEmpty(extention) || !allowedExtensions.Contains(extention))
            {
                log.LogError($"File Rejected : File Extension Not Allowed {extention}");
                return null;
            }

            var uploadFolder = Path.Combine(webHostEnvironment.ContentRootPath, FolderName);

            Directory.CreateDirectory(uploadFolder);

            var storedFileName = $"{Guid.NewGuid()}{extention}";

            var filepath = Path.Combine(uploadFolder, storedFileName);

            try
            {
                using var fs = new FileStream(filepath, FileMode.CreateNew, FileAccess.Write);

                await FileStream.CopyToAsync(fs);

                return storedFileName;
            }

            catch (Exception ex)
            {
                log.LogError(ex, $"Failed To Upload File {FileName}");
                return null;
            }
        }
    }
}
