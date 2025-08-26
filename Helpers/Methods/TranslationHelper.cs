using Azure;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ODC.Helpers.Methods
{
    public static class TranslationHelper
    {
        public static async Task<string> TranslateToTurkishAsync(string englishText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(englishText))
                    return string.Empty;

                var encodedText = Uri.EscapeDataString(englishText);
                var translateEndpoint = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair=en|tr";

                using var client = new HttpClient();
                var response = await client.GetAsync(translateEndpoint);
                response.EnsureSuccessStatusCode();

                var resultJson = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(resultJson);
                var translatedText = doc.RootElement
                    .GetProperty("responseData")
                    .GetProperty("translatedText")
                    .GetString();

                return translatedText ?? englishText;
            }
            catch (Exception)
            {
                return englishText; // hata durumunda orijinal metni döner
            }
        }
    }
}
