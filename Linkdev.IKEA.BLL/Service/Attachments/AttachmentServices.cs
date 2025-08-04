using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Linkdev.IKEA.BLL.Service.Attachments
{
    public class AttachmentServices : IAttachmentServices
    {
        private readonly List<string> _allowedExtension = new  () { ".png" , ".jpg" , ".jpeg" };
        private const int _allowedMaxSize = 2_097_152;
        public string Upload(IFormFile File, string FolderName)
        {

            var Extension = Path.GetExtension(File.FileName);

            if (!_allowedExtension.Contains(Extension))
                return null;

            if (File.Length > _allowedMaxSize)
                return null;


          // var FolderPath = $"{Directory.GetCurrentDirectory()}\\wwwroot\\files{FolderName}";

          var FolderPath = Path.Combine(Directory.GetCurrentDirectory() ,"wwwroot\\files" ,FolderName);
          
            if(!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);
            
            
            var FileName = $"{Guid.NewGuid()}{File.FileName}";

            var FilePath = Path.Combine(FolderName, FileName);


            using var FileStream = new FileStream(FilePath , FileMode.Create);
            File.CopyTo(FileStream);

            return FileName;
        }

        public bool Delete(string FilePath)
        {
            if (File.Exists(FilePath)) 
                File.Delete(FilePath);
            
            return false;
            
        }
    }
}
