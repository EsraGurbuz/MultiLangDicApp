using MultiLangDicApp.Core.Interfaces;
using MultiLangDicApp.Core.Models;
using MultiLangDicApp.Services;
using System;
using System.Collections.Specialized;
using System.Windows.Forms;

namespace MultiLangDicApp.UI
{
    public partial class MainForm : Form
    {
        // Concrete dependencies handled via abstraction
        private readonly IDictionaryService _dictionaryService;
        private readonly ITranslationEngine _translationEngine;

        public MainForm()
        {
            InitializeComponent();

            _dictionaryService = DictionaryService.Instance;

            // LOOSE COUPLING IN ACTION: Just swap the concrete implementation here!
            _translationEngine = new MyMemoryTranslationEngine();
        }

        /// <summary>
        /// Event handler triggered when the form is loaded.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadLanguages();
            RefreshDictionaryList();
        }

        private void LoadLanguages()
        {
            var languages = _dictionaryService.GetSupportedLanguages();

            foreach (var lang in languages)
            {
                cmbSourceLang.Items.Add(lang);
                cmbTargetLang.Items.Add(lang);
            }

            // Set default selections safely if elements exist
            if (cmbSourceLang.Items.Count > 0) cmbSourceLang.SelectedIndex = 0; // English
            if (cmbTargetLang.Items.Count > 1) cmbTargetLang.SelectedIndex = 1; // Turkish
        }

        private void RefreshDictionaryList()
        {
            // Clear items to prevent duplication
            lstDictionary.Items.Clear();

            // Fetch current state from Singleton
            var words = _dictionaryService.GetAllWords();

            foreach (var word in words)
            {
                // Add the WHOLE object, not just a string!
                lstDictionary.Items.Add(word);
            }
        }

        /// <summary>
        /// Event handler for the Translate button click.
        /// </summary>
        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            var sourceLang = cmbSourceLang.SelectedItem as Language;
            var targetLang = cmbTargetLang.SelectedItem as Language;
            string input = txtWordInput.Text.Trim();

            if (sourceLang == null || targetLang == null || string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please select languages and enter a valid word.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Visual Cue: Show loading state so user knows it's fetching data from cloud
            txtTranslationResult.Text = "Translating via Cloud API...";
            btnTranslate.Enabled = false;

            // AWAIT non-blocking async operations gracefully
            string result = await _translationEngine.TranslateAsync(input, sourceLang, targetLang);

            txtTranslationResult.Text = result;
            btnTranslate.Enabled = true; // Restore button control
        }

        /// <summary>
        /// Event handler to save the current word and its mock translation to the local dictionary state.
        /// </summary>
        private void btnAddWord_Click(object sender, EventArgs e)
        {
            var sourceLang = cmbSourceLang.SelectedItem as Language;
            var targetLang = cmbTargetLang.SelectedItem as Language;
            string input = txtWordInput.Text.Trim();
            string translation = txtTranslationResult.Text.Trim();

            if (sourceLang == null || targetLang == null || string.IsNullOrEmpty(input) || string.IsNullOrEmpty(translation))
            {
                MessageBox.Show("Translate the word first before saving it to the dictionary.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Create model encapsulating states
            var newWord = new Word
            {
                Text = input,
                SourceLanguage = sourceLang
            };
            newWord.Translations.Add(targetLang.IsoCode, translation);

            // Persist using Singleton service
            _dictionaryService.AddWord(newWord);

            RefreshDictionaryList();
            MessageBox.Show($"'{input}' successfully added to portfolio dictionary database!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteWord_Click(object sender, EventArgs e)
        {
            // Try to safely cast the selected item to Word object
            var selectedWord = lstDictionary.SelectedItem as Word;

            if (selectedWord == null)
            {
                MessageBox.Show("Please select a word from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialogResult = MessageBox.Show($"Are you sure you want to delete '{selectedWord.Text}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                // Send the unique Guid to our Singleton Service
                bool isRemoved = _dictionaryService.RemoveWord(selectedWord.Id);

                if (isRemoved)
                {
                    // UI Update Reactive Call
                    RefreshDictionaryList();
                    MessageBox.Show("Word successfully removed from the dictionary.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
