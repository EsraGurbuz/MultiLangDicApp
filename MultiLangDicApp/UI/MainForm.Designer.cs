namespace MultiLangDicApp.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbSourceLang = new ComboBox();
            cmbTargetLang = new ComboBox();
            txtWordInput = new TextBox();
            txtTranslationResult = new TextBox();
            btnTranslate = new Button();
            lstDictionary = new ListBox();
            btnAddWord = new Button();
            btnDeleteWord = new Button();
            SuspendLayout();
            // 
            // cmbSourceLang
            // 
            cmbSourceLang.FormattingEnabled = true;
            cmbSourceLang.Location = new Point(74, 83);
            cmbSourceLang.Name = "cmbSourceLang";
            cmbSourceLang.Size = new Size(123, 28);
            cmbSourceLang.TabIndex = 0;
            // 
            // cmbTargetLang
            // 
            cmbTargetLang.FormattingEnabled = true;
            cmbTargetLang.Location = new Point(534, 83);
            cmbTargetLang.Name = "cmbTargetLang";
            cmbTargetLang.Size = new Size(188, 28);
            cmbTargetLang.TabIndex = 1;
            // 
            // txtWordInput
            // 
            txtWordInput.Location = new Point(74, 117);
            txtWordInput.Multiline = true;
            txtWordInput.Name = "txtWordInput";
            txtWordInput.Size = new Size(259, 34);
            txtWordInput.TabIndex = 2;
            // 
            // txtTranslationResult
            // 
            txtTranslationResult.Location = new Point(439, 117);
            txtTranslationResult.Multiline = true;
            txtTranslationResult.Name = "txtTranslationResult";
            txtTranslationResult.ReadOnly = true;
            txtTranslationResult.Size = new Size(283, 34);
            txtTranslationResult.TabIndex = 3;
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(339, 122);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(94, 29);
            btnTranslate.TabIndex = 4;
            btnTranslate.Text = "Translate";
            btnTranslate.UseVisualStyleBackColor = true;
            btnTranslate.Click += btnTranslate_Click;
            // 
            // lstDictionary
            // 
            lstDictionary.FormattingEnabled = true;
            lstDictionary.Location = new Point(74, 194);
            lstDictionary.Name = "lstDictionary";
            lstDictionary.Size = new Size(259, 244);
            lstDictionary.TabIndex = 5;
            // 
            // btnAddWord
            // 
            btnAddWord.Location = new Point(339, 194);
            btnAddWord.Name = "btnAddWord";
            btnAddWord.Size = new Size(201, 29);
            btnAddWord.TabIndex = 6;
            btnAddWord.Text = "Add to Dictionary";
            btnAddWord.UseVisualStyleBackColor = true;
            btnAddWord.Click += btnAddWord_Click;
            // 
            // btnDeleteWord
            // 
            btnDeleteWord.Location = new Point(339, 229);
            btnDeleteWord.Name = "btnDeleteWord";
            btnDeleteWord.Size = new Size(201, 29);
            btnDeleteWord.TabIndex = 7;
            btnDeleteWord.Text = "Delete Selected";
            btnDeleteWord.UseVisualStyleBackColor = true;
            btnDeleteWord.Click += btnDeleteWord_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteWord);
            Controls.Add(btnAddWord);
            Controls.Add(lstDictionary);
            Controls.Add(btnTranslate);
            Controls.Add(txtTranslationResult);
            Controls.Add(txtWordInput);
            Controls.Add(cmbTargetLang);
            Controls.Add(cmbSourceLang);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSourceLang;
        private ComboBox cmbTargetLang;
        private TextBox txtWordInput;
        private TextBox txtTranslationResult;
        private Button btnTranslate;
        private ListBox lstDictionary;
        private Button btnAddWord;
        private Button btnDeleteWord;
    }
}
