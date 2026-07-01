
namespace ProfixApi.Services.FileService;

public interface IFileService
{
    Task<string> SaveImage(IFormFile file);
}