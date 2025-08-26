using System.Security.Cryptography;
using System.Text.Json;

namespace ODC.Helpers.Methods
{
    public static class ImageHelper
    {
        public static async Task<string> ConvertToBase64Async(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                throw new ArgumentException("EKG görseli gönderilmedi veya boş.");

            await using var ms = new MemoryStream();
            await imageFile.CopyToAsync(ms);
            return Convert.ToBase64String(ms.ToArray());
        }
        public static async Task<string> SaveImageAndGetUrlAsync(
        IFormFile imageFile,
        IHostEnvironment hostingEnvironment,
        IHttpContextAccessor httpContextAccessor)
        {
            ArgumentNullException.ThrowIfNull(imageFile, nameof(imageFile));

            var uploadsFolder = Path.Combine(hostingEnvironment.ContentRootPath, "wwwroot", "uploads", "ekg");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Uzantıyı güvenilir şekilde al
            var extension = Path.GetExtension(imageFile.FileName);
            if (string.IsNullOrEmpty(extension))
            {
                extension = imageFile.ContentType switch
                {
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    "image/gif" => ".gif",
                    _ => ".bin"
                };
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            // HttpContext kontrolü
            var httpContext = httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HttpContext is null.");

            var url = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/uploads/ekg/{fileName}";
            return url;
        }
        public static async Task<string> UploadToImgBBAsync(IFormFile imageFile)
        {
            using var httpClient = new HttpClient();
            using var content = new MultipartFormDataContent();

            await using var ms = new MemoryStream();
            await imageFile.CopyToAsync(ms);
            var fileBytes = ms.ToArray();
            content.Add(new ByteArrayContent(fileBytes), "image", imageFile.FileName);

            var apiKey = "29a6007b0b1b7c7a604f973c3ab7cc74";
            var expiration = 86400; // 1 gün = 86400 saniye
            var response = await httpClient.PostAsync($"https://api.imgbb.com/1/upload?key={apiKey}&expiration={expiration}", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var url = doc.RootElement.GetProperty("data").GetProperty("url").GetString();
            return url;
        }
    }
}
