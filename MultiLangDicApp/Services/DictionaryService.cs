using System;
using System.Collections.Generic;
using System.Linq;
using MultiLangDicApp.Core.Interfaces;
using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Services
{
    /// <summary>
    /// Manages in-memory dictionary data, implementing the Singleton pattern.
    /// </summary>
    public class DictionaryService : IDictionaryService
    {
        // 1. Thread-safe Lazy Singleton instance initialization
        private static readonly Lazy<DictionaryService> _instance =
            new Lazy<DictionaryService>(() => new DictionaryService());

        // 2. Global access point to the single instance
        public static DictionaryService Instance => _instance.Value;

        // In-memory data store for words and languages
        private readonly List<Word> _words;
        private readonly List<Language> _languages;

        // 3. Private constructor to prevent direct external instantiation
        private DictionaryService()
        {
            _words = new List<Word>();
            _languages = new List<Language>();

            // Seed initial developer data for demonstration
            SeedDefaultData();
        }

        private void SeedDefaultData()
        {
            var en = new Language { IsoCode = "en", DisplayName = "English" };
            var tr = new Language { IsoCode = "tr", DisplayName = "Turkish" };
            var de = new Language { IsoCode = "de", DisplayName = "German" };

            _languages.Add(en);
            _languages.Add(tr);
            _languages.Add(de);

            // Seed a sample word
            var sampleWord = new Word { Text = "developer", SourceLanguage = en };
            sampleWord.Translations.Add("tr", "geliştirici");
            sampleWord.Translations.Add("de", "entwickler");

            _words.Add(sampleWord);
        }

        // --- IDictionaryService Contract Implementations ---

        public void AddWord(Word word)
        {
            if (word == null) throw new ArgumentNullException(nameof(word));
            _words.Add(word);
        }

        public bool RemoveWord(Guid wordId)
        {
            var word = _words.FirstOrDefault(w => w.Id == wordId);
            if (word != null)
            {
                return _words.Remove(word);
            }
            return false;
        }

        public List<Word> GetAllWords() => _words.ToList();

        public List<Word> SearchWords(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllWords();

            string lowerQuery = query.ToLower();
            return _words.Where(w =>
                w.Text.ToLower().Contains(lowerQuery) ||
                w.Translations.Values.Any(t => t.ToLower().Contains(lowerQuery))
            ).ToList();
        }

        public List<Language> GetSupportedLanguages() => _languages.ToList();

        public void AddLanguage(Language language)
        {
            if (language == null) throw new ArgumentNullException(nameof(language));
            if (!_languages.Any(l => l.IsoCode.Equals(language.IsoCode, StringComparison.OrdinalIgnoreCase)))
            {
                _languages.Add(language);
            }
        }
    }
}