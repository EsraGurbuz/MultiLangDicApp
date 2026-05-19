namespace MultiLangDicApp.Core.Models
{
    /// <summary>
    /// Represents a language supported by the application.
    /// </summary>
    public class Language
    {
        // Encapsulation: ISO 639-1 Language Code (e.g., "en", "tr")
        public string IsoCode { get; set; } = string.Empty;

        // Friendly name of the language (e.g., "English", "Turkish")
        public string DisplayName { get; set; } = string.Empty;

        // Polymorphism: Overriding ToString to integration easily with UI ComboBoxes
        public override string ToString()
        {
            return DisplayName;
        }
    }
}