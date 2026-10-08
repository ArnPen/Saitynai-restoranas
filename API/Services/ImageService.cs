namespace RestaurantApi.Services;

public interface IImageService
{
    Task<string> SaveAsync(IFormFile file);
    void Delete(string? url);
}

public class ImageService(IWebHostEnvironment env) : IImageService
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    private string UploadsDir => Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads");

    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file.Length == 0) throw ApiException.BadRequest("File is empty.");
        if (file.Length > MaxBytes) throw ApiException.BadRequest("File is larger than 5 MB.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) throw ApiException.BadRequest("Only jpg, png, webp and gif images are allowed.");

        Directory.CreateDirectory(UploadsDir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var stream = File.Create(Path.Combine(UploadsDir, name));
        await file.CopyToAsync(stream);
        return $"/uploads/{name}";
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/")) return;
        var path = Path.Combine(UploadsDir, Path.GetFileName(url));
        if (File.Exists(path)) File.Delete(path);
    }
}
