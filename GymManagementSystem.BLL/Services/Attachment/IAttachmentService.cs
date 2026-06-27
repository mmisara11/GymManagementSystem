using GymManagementSystem.BLL.Common;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Attachment
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream , string fileName , string folerName , CancellationToken ct = default );
        bool Delete(string fileName, string folderName);
        (Stream stream , string contentType)? GetFile(string fileName , string folderName);
    }
}
