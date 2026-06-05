namespace MyTenants.Infrastructure.Storage;

public static class ImageValidator
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] AllowedMimeTypes = { "image/jpeg", "image/png", "image/webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public static (bool Valid, string? Error) Validate(IFormFile file)
    {
        if (file.Length == 0)
            return (false, "El archivo está vacío");

        if (file.Length > MaxFileSizeBytes)
            return (false, "El archivo no puede superar 5 MB");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return (false, "Solo se permiten imágenes JPG, PNG o WEBP");

        if (!AllowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            return (false, "Tipo de archivo no permitido");

        return (true, null);
    }
}