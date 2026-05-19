using MultiLangDicApp.Core.Interfaces;
using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Services
{
    /// <summary>
    /// A simulated translation engine for testing and portfolio demonstration purposes.
    /// </summary>
    public class MockTranslationEngine : ITranslationEngine
    {
        // Explicit contract implementation
        public string ProviderName => "Mock Translation Engine (Demo)";

        public string Translate(string text, Language sourceLang, Language targetLang)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            if (sourceLang.IsoCode == targetLang.IsoCode)
                return text;

            // Simulate a translation by appending the target language code
            // Example: "hello" -> "hello [translated to tr]"
            return $"{text} [translated to {targetLang.IsoCode.ToUpper()}]";
        }
    }
}
