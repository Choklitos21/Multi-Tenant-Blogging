using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MyTenants.Application.Services;

public static class SlugService
{
    public static string Generate(string input)
    {
        // Normalizar unicode para separar letras de acentos
        var normalized = input.Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();

        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        var slug = builder.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        // Reemplazar espacios y caracteres no permitidos por guiones
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-");

        return slug.Trim('-');
    }
}