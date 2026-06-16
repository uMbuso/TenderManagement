using Microsoft.AspNetCore.Http; using TenderManagementAPI.Services.Interfaces;
namespace TenderManagementAPI.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _basePath;
        public FileStorageService(IWebHostEnvironment env) { _basePath = Path.Combine(env.ContentRootPath, "Uploads"); Directory.CreateDirectory(_basePath); }
        public async Task<string> SaveFileAsync(IFormFile file, string subDir)
        {
            var dir = Path.Combine(_basePath, subDir); Directory.CreateDirectory(dir);
            var fileName = $"{Guid.NewGuid()}_{file.FileName}"; var path = Path.Combine(dir, fileName);
            using var stream = new FileStream(path, FileMode.Create); await file.CopyToAsync(stream);
            return Path.Combine(subDir, fileName);
        }
        public void DeleteFile(string path) { var full = Path.Combine(_basePath, path); if (File.Exists(full)) File.Delete(full); }
        public string GetFileUrl(string path) => $"/uploads/{path.Replace("\\", "/")}";
    }
    public interface IFileStorageService { Task<string> SaveFileAsync(IFormFile file, string subDirectory); void DeleteFile(string filePath); string GetFileUrl(string filePath); }
}
