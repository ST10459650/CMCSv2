using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMCSv2.Data;
using CMCSv2.Models;
using System.IO;

namespace CMCSv2.Services
{
    public interface IFileStorageService
    {
        Task<Document> SaveFileAsync(int claimId, string originalName, Stream content, string contentType, long size);
        Task<Stream> OpenReadAsync(string storedFileName);
        Task<string?> GetFilePathAsync(Document document);
    }

    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _basePath;
        private readonly CMCSContext _db;

        // Allowed file types and maximum size (1 GB)
        private static readonly string[] AllowedExtensions = { ".pdf", ".docx", ".xlsx", ".doc", ".xls", ".png", ".jpg", ".jpeg" };
        private const long MaxFileSizeBytes = 1_073_741_824L;

        public LocalFileStorageService(string basePath, CMCSContext db)
        {
            _basePath = basePath;
            _db = db;

            // Ensure the storage directory exists
            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);
        }

        public async Task<Document> SaveFileAsync(int claimId, string originalName, Stream content, string contentType, long size)
        {
            var ext = Path.GetExtension(originalName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
                throw new InvalidOperationException("File type not allowed. Only .pdf, .docx, .xlsx, .png, and .jpg files are supported.");

            if (size > MaxFileSizeBytes)
                throw new InvalidOperationException("File too large. Maximum allowed size is 1 GB.");

            // Generate a unique stored name and compute the storage path
            var storedFileName = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(_basePath, storedFileName);

            // Save to disk
            using (var fs = File.Create(fullPath))
            {
                await content.CopyToAsync(fs);
            }

            // Create and persist Document entity
            var doc = new Document
            {
                ClaimId = claimId,
                OriginalFileName = originalName,
                StoredFileName = storedFileName,
                ContentType = contentType,
                SizeBytes = size,
                UploadedAt = DateTime.UtcNow
            };

            _db.Documents.Add(doc);
            await _db.SaveChangesAsync();

            return doc;
        }

        public Task<Stream> OpenReadAsync(string storedFileName)
        {
            var path = Path.Combine(_basePath, storedFileName);
            if (!File.Exists(path))
                throw new FileNotFoundException("The requested file was not found.", storedFileName);

            return Task.FromResult<Stream>(File.OpenRead(path));
        }

        public Task<string?> GetFilePathAsync(Document document)
        {
            var path = Path.Combine(_basePath, document.StoredFileName);
            return Task.FromResult<string?>(File.Exists(path) ? path : null);
        }
    }
}
