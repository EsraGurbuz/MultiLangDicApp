using System;
using System.Collections.Generic;

namespace MultiLangDicApp.Core.Models
{
    /// <summary>
    /// Represents a dictionary word entry with its multi-language translations.
    /// </summary>
    public class Word
    {
        // Encapsulation: Read-only ID from outside, securely set during initialization
        public Guid Id { get; private set; }

        // The core text of the word (e.g., "book")
        public string Text { get; set; } = string.Empty;

        // The source language of this specific word
        public Language SourceLanguage { get; set; } = new Language();

        // Dictionary to store translations: Key = Target Language ISO Code, Value = Translated Text
        // Example: Key: "tr", Value: "kitap"
        public Dictionary<string, string> Translations { get; set; }

        // Constructor to enforce clean data initialization
        public Word()
        {
            Id = Guid.NewGuid();
            Translations = new Dictionary<string, string>();
        }
        public override string ToString()
        {
            return $"{Text} ({SourceLanguage.IsoCode})";
        }
    }
}