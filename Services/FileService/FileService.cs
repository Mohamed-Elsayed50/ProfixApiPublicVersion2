namespace ProfixApi.Services.FileService;

public class FileService(IWebHostEnvironment _env) : IFileService
{

    public async Task<string> SaveImage(IFormFile file)
    {
        if (file.Length > 2_000_000_000)
            throw new Exception("Image too large");

        var allowedTypes = new[] { "image/jpeg", "image/png" };
        if (!allowedTypes.Contains(file.ContentType))
            throw new Exception("Invalid image type");

        var folderPath = Path.Combine(_env.WebRootPath, "uploads");

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var fullPath = Path.Combine(folderPath, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }
}
