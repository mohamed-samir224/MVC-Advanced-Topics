using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Service.Attachments
{
    public interface IAttachmentServices
    {
        string Upload(IFormFile File, string FolderName);

        bool Delete(string FilePath);
    }
}
