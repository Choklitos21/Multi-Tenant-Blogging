namespace MyTenants.Infrastructure.Storage;

public interface IStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string folder);
    Task DeleteFileAsync(string relativePath);
}