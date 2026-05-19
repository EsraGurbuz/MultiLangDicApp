using System;
using System.Collections.Generic;
using MultiLangDicApp.Core.Models;

namespace MultiLangDicApp.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for core dictionary operations and word management.
    /// </summary>
    public interface IDictionaryService
    {
        // Adds a new word to the dictionary
        void AddWord(Word word);

        // Removes a word by its unique identifier
        bool RemoveWord(Guid wordId);

        // Retrieves all words currently in the dictionary
        List<Word> GetAllWords();

        // Searches for words matching the query text
        List<Word> SearchWords(string query);

        // Gets all supported languages in the system
        List<Language> GetSupportedLanguages();

        // Adds a new supported language dynamically
        void AddLanguage(Language language);
    }
}