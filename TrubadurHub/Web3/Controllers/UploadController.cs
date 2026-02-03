using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web3.Controllers;

[ApiController]
[Route("api/upload")]
public sealed class UploadController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    public UploadController(IWebHostEnvironment env) => _env = env;

    [HttpPost("product-image")]
    [Authorize(Roles = "Admin")]
    [RequestSizeLimit(10_000_000)] // 10 MB
    public async Task<IActionResult> UploadProductImage([FromForm] IFormFile file, CancellationToken ct)

    {
        if (file is null || file.Length == 0)
            return BadRequest("No file.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowed.Contains(ext))
            return BadRequest("Invalid file type.");

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(uploadsDir, fileName);

        await using var fs = System.IO.File.Create(path);
        await file.CopyToAsync(fs, ct);

        var url = $"/uploads/{fileName}";
        return Ok(new { url });
    }

    [HttpPost("news-media")]
    [Authorize(Roles = "Admin")]
    [RequestSizeLimit(50_000_000)] // 50 MB (video kan bli större, justera vid behov)
    public async Task<IActionResult> UploadNewsMedia([FromForm] IFormFile file, CancellationToken ct)

    {
        if (file is null || file.Length == 0)
            return BadRequest("No file.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        var imageExt = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var videoExt = new[] { ".mp4", ".webm" };

        string mediaType;
        if (imageExt.Contains(ext)) mediaType = "image";
        else if (videoExt.Contains(ext)) mediaType = "video";
        else return BadRequest("Invalid file type.");

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "news");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(uploadsDir, fileName);

        await using var fs = System.IO.File.Create(path);
        await file.CopyToAsync(fs, ct);

        var url = $"/uploads/news/{fileName}";
        return Ok(new { url, mediaType });
    }

}

