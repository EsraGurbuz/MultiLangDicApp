using System.Threading.Tasks;
using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for external translation services and API integrations.
    /// </summary>
    public interface ITranslationEngine
    {
        string ProviderName { get; }

        // Existing synchronous method for backward compatibility / fallback
        string Translate(string text, Language sourceLang, Language targetLang);

        // NEW: Asynchronous method for non-blocking network I/O operations
        Task<string> TranslateAsync(string text, Language sourceLang, Language targetLang);
    }
}