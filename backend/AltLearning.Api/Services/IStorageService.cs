using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AltShop.Api.Services;

public interface IStorageService
{
    Task<string> SaveAvatarAsync(IFormFile file, HttpRequest request);
}

/// <summary>
/// Usa Cloudinary automaticamente quando Cloudinary:CloudName, ApiKey e ApiSecret estiverem configurados;
/// caso contrário, salva em wwwroot/uploads/avatars localmente para desenvolvimento sem fricção.
/// </summary>
public class HybridStorageService(
    IConfiguration config,
    IWebHostEnvironment env,
    IHttpClientFactory httpClientFactory,
    ILogger<HybridStorageService> logger) : IStorageService
{
    public async Task<string> SaveAvatarAsync(IFormFile file, HttpRequest request)
    {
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
                logger.LogWarning(ex, "Falha ao enviar avatar para o Cloudinary; usando fallback local.");
            }
        }

        return await SaveLocallyAsync(file, request);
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

    private async Task<string> SaveLocallyAsync(IFormFile file, HttpRequest request)
    {
        var uploadsDir = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads", "avatars");
        Directory.CreateDirectory(uploadsDir);

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".png";

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"{request.Scheme}://{request.Host}/uploads/avatars/{fileName}";
    }
}
