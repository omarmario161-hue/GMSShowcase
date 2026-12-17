using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Attachments
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream FileStream , string FileName , string FolderName);

        bool DeleteAsync(string fileName, string FolderName);

        (Stream stream , string contentType) GetFile(string fileName, string FolderName);
    }
}
