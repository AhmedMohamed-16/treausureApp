using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Data;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Server.Services;
using Microsoft.AspNetCore.Http;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/attachments")]
    [Authorize]
    public class AttachmentsController : ControllerBase
    {
        private readonly TreasuryDbContext _db;
        private readonly FileStorageService _fileStorage;

        public AttachmentsController(TreasuryDbContext db, FileStorageService fileStorage)
        {
            _db = db;
            _fileStorage = fileStorage;
        }

        // POST /api/attachments/upload
        [HttpPost("upload")]
        [RequestSizeLimit(10_000_000)] // 10 MB
        public async Task<ActionResult<AttachmentDto>> Upload([FromForm] IFormFile file, [FromForm] int transactionId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var allowedMimeTypes = new[] { "application/pdf", "image/jpeg", "image/png" };
            if (!allowedMimeTypes.Contains(file.ContentType))
                return BadRequest("Invalid file type.");

            var transaction = await _db.Transactions.FindAsync(transactionId);
            if (transaction == null)
                return BadRequest("Transaction not found.");

            var saveResult = await _fileStorage.SaveFileAsync(file);

            var attachment = new Attachment
            {
                FileName = file.FileName,
                FilePath = saveResult.Url,
                UploadedAt = DateTime.UtcNow,
                TransactionId = transactionId
            };

            await _db.Attachments.AddAsync(attachment);
            await _db.SaveChangesAsync();

            var dto = new AttachmentDto
            {
                AttachmentId = attachment.AttachmentId,
                FileName = attachment.FileName,
                Url = saveResult.Url,
                UploadedAt = attachment.UploadedAt
            };

            return Ok(dto);
        }

        // GET /api/attachments/{id}/download
        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> Download(int id)
        {
            var attachment = await _db.Attachments.FindAsync(id);
            if (attachment == null)
                return NotFound();

            var filePath = _fileStorage.MapPath(attachment.FilePath);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(filePath, out var contentType))
                contentType = "application/octet-stream";

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return File(stream, contentType, attachment.FileName);
        }
    }
}