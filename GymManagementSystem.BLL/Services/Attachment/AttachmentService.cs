using GymManagementSystem.BLL.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Attachment
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allowedExtention = { ".jpg", ".jpeg", ".png" };
        public AttachmentService(ILogger<AttachmentService> logger , IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folerName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;

            if (fileName.Length > _maxFileSize)
            {
                _logger.LogError($"File Rejected : File Too Large {fileStream.Length} Bytes");
                return null;
            }

            var extention = Path.GetExtension(fileName);
            if (String.IsNullOrWhiteSpace(extention) || !_allowedExtention.Contains(extention))
            {
                _logger.LogError($"File Rejected : Extention {extention} Not Allowed");
                return null;
            }

            var uploadsFolder = Path.Combine(_environment.ContentRootPath, folerName);
            Directory.CreateDirectory(uploadsFolder);

            var storedFileName = $"{Guid.NewGuid()}{extention}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);
            try
            {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await fileStream.CopyToAsync(fs);
                return storedFileName;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Faild To Upload File {fileName}");
                return null;
            }



        }

        public bool Delete(string fileName, string folderName)
        {
            var fullPath = Path.Combine(_environment.ContentRootPath , folderName, fileName);
            try
            {
                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Failed To Delete Attachment {fileName}");
                return false;
            }

        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (String.IsNullOrWhiteSpace(fileName) || String.IsNullOrWhiteSpace(folderName)) return null;
            var fullPath = Path.Combine(_environment.ContentRootPath, folderName, fileName);
            if(!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var extention = Path.GetExtension(fullPath).ToLower();
            var contentType = extention switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream" // Binary Data
            };

            return (stream, contentType);
        }
    }
}
