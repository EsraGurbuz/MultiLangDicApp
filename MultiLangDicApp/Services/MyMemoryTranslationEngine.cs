using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json; // Used for parsing modern REST API JSON payloads
using MultiLangDicApp.Core.Interfaces;
using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Services
{
    /// <summary>
    /// Production-ready translation engine using the MyMemory REST API via HttpClient.
    /// </summary>
    public class MyMemoryTranslationEngine : ITranslationEngine
    {
        public string ProviderName => "MyMemory REST API (Cloud)";

        // Single shared HttpClient instance to prevent socket exhaustion
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Synchronous fallback wrapper calling the async implementation internally
        public string Translate(string text, Language sourceLang, Language targetLang)
        {
            try
            {
                return Task.Run(() => TranslateAsync(text, sourceLang, targetLang)).Result;
            }
            catch
            {
                return "Translation Failed (Sync Timeout)";
            }
        }

        /// <summary>
        /// Fetches real-time translation from the web service asynchronously without freezing the UI.
        /// </summary>
        public async Task<string> TranslateAsync(string text, Language sourceLang, Language targetLang)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            if (sourceLang.IsoCode == targetLang.IsoCode) return text;

            try
            {
                // Build the standardized REST query endpoint
                // Format: https://api.mymemory.translated.net/get?q=hello&langpair=en|tr
                string encodedText = Uri.EscapeDataString(text);
                string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={sourceLang.IsoCode}|{targetLang.IsoCode}";

                // Fire the network request asynchronously
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                // Read response string payload
                string jsonResponse = await response.Content.ReadAsStringAsync();

                // Parse the JSON document safely to extract nested property: responseData.translatedText
                using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
                {
                    JsonElement root = doc.RootElement;
                    if (root.TryGetProperty("responseData", out JsonElement responseData))
                    {
                        if (responseData.TryGetProperty("translatedText", out JsonElement translatedText))
                        {
                            return translatedText.GetString() ?? "No translation found.";
                        }
                    }
                }

                return "Error parsing API structure.";
            }
            catch (Exception ex)
            {
                // Return descriptive message to the portolio analyzer user
                return $"API Error: {ex.Message}";
            }
        }
    }
}