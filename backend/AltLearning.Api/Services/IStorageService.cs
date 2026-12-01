using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AltShop.Api.Services;

public interface IStorageService
{
    Task<string> SaveAvatarAsync(IFormFile file, HttpRequest request);
}

/// <summary>
/// Usa Cloudinary se configurado; caso contrário, converte a foto de perfil (até 2 MB)
/// para Data URL Base64 e salva diretamente na coluna AvatarUrl do banco (Neon PostgreSQL / SQLite),
/// garantindo persistência total sem precisar de serviço externo de storage.
/// </summary>
public class HybridStorageService(
    IConfiguration config,
    IHttpClientFactory httpClientFactory,
    ILogger<HybridStorageService> logger) : IStorageService
{
    private const long MaxAvatarBytes = 2 * 1024 * 1024; // 2 MB

    public async Task<string> SaveAvatarAsync(IFormFile file, HttpRequest request)
    {
        if (file.Length > MaxAvatarBytes)
            throw new InvalidOperationException("A foto de perfil deve ter no máximo 2 MB.");

        var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/png" : file.ContentType;
        if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Envie apenas arquivos de imagem (PNG, JPG, WEBP).");

        var cloudName = config["Cloudinary:CloudName"];
        var apiKey = config["Cloudinary:ApiKey"];
        var apiSecret = config["Cloudinary:ApiSecret"];

        if (!string.IsNullOrWhiteSpace(cloudName) &&
            !string.IsNullOrWhiteSpace(apiKey) &&
            !string.IsNullOrWhiteSpace(apiSecret))
        {
            try
            {
                return await UploadToCloudinaryAsync(file, cloudName, apiKey, apiSecret);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Falha ao enviar avatar para o Cloudinary; salvando no banco.");
            }
        }

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var base64 = Convert.ToBase64String(ms.ToArray());
        return $"data:{contentType};base64,{base64}";
    }

    private async Task<string> UploadToCloudinaryAsync(IFormFile file, string cloudName, string apiKey, string apiSecret)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        const string folder = "altlearning/avatars";
        var toSign = $"folder={folder}&timestamp={timestamp}{apiSecret}";
        var signature = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(toSign))).ToLowerInvariant();

        using var content = new MultipartFormDataContent();
        await using var stream = file.OpenReadStream();
        content.Add(new StreamContent(stream), "file", file.FileName);
        content.Add(new StringContent(apiKey), "api_key");
        content.Add(new StringContent(timestamp), "timestamp");
        content.Add(new StringContent(folder), "folder");
        content.Add(new StringContent(signature), "signature");

        var client = httpClientFactory.CreateClient("Cloudinary");
        var resp = await client.PostAsync($"https://api.cloudinary.com/v1_1/{cloudName}/image/upload", content);
        resp.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("secure_url").GetString()!;
    }
}
