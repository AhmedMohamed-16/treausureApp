using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace TreasuryApp.Server.Services
{
    /// <summary>
    /// Handles file storage for attachments.
    /// </summary>
    public class FileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public FileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<(string Url, string PhysicalPath)> SaveFileAsync(IFormFile file)
        {
            var now = DateTime.UtcNow;
            var folder = Path.Combine("data", "attachments", now.Year.ToString(), now.Month.ToString("D2"));
            var guid = Guid.NewGuid().ToString("N");
            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{guid}_{Path.GetFileName(file.FileName)}";
            var relativePath = Path.Combine(folder, fileName);
            var physicalPath = Path.Combine(_env.WebRootPath, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(physicalPath));

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var url = "/" + relativePath.Replace("\\", "/");
            return (url, physicalPath);
        }

        public string MapPath(string url)
        {
            var relative = url.TrimStart('/');
            return Path.Combine(_env.WebRootPath, relative.Replace("/", Path.DirectorySeparatorChar.ToString()));
        }
    }
}