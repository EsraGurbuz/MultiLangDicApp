using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for external translation services and API integrations.
    /// </summary>
    public interface ITranslationEngine
    {
        // Gets the identifier name of the provider (e.g., "Google API", "Mock Engine")
        string ProviderName { get; }

        // Translates a given text between source and target languages
        string Translate(string text, Language sourceLang, Language targetLang);
    }
}