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

        /// <summary>
        /// Asynchronous simulation wrapper that encapsulates the synchronous mock logic.
        /// </summary>
        public Task<string> TranslateAsync(string text, Language sourceLang, Language targetLang)
        {
            // Task.FromResult wrapped the plain string inside a Task container 
            // to instantly satisfy the asynchronous contract without spinning up a thread.
            return Task.FromResult(Translate(text, sourceLang, targetLang));
        }
    }
}
