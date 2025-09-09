namespace tts
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.speakButton = new System.Windows.Forms.Button();
            this.saveWavButton = new System.Windows.Forms.Button();
            this.saveMp3Button = new System.Windows.Forms.Button();
            this.languageComboBox = new System.Windows.Forms.ComboBox();
            this.voiceComboBox = new System.Windows.Forms.ComboBox();
            this.languageLabel = new System.Windows.Forms.Label();
            this.voiceLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.PlaceholderText = "Enter text...";
            this.textBox1.Size = new System.Drawing.Size(693, 23);
            this.textBox1.TabIndex = 0;
            // 
            // speakButton
            // 
            this.speakButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.speakButton.Location = new System.Drawing.Point(711, 12);
            this.speakButton.Name = "speakButton";
            this.speakButton.Size = new System.Drawing.Size(77, 23);
            this.speakButton.TabIndex = 1;
            this.speakButton.Text = "Speak";
            this.speakButton.UseVisualStyleBackColor = true;
            this.speakButton.Click += new System.EventHandler(this.speakButton_Click);
            // 
            // saveWavButton
            // 
            this.saveWavButton.Location = new System.Drawing.Point(12, 50);
            this.saveWavButton.Name = "saveWavButton";
            this.saveWavButton.Size = new System.Drawing.Size(90, 27);
            this.saveWavButton.TabIndex = 2;
            this.saveWavButton.Text = "Save WAV";
            this.saveWavButton.UseVisualStyleBackColor = true;
            this.saveWavButton.Click += new System.EventHandler(this.saveWavButton_Click);
            // 
            // saveMp3Button
            // 
            this.saveMp3Button.Location = new System.Drawing.Point(108, 50);
            this.saveMp3Button.Name = "saveMp3Button";
            this.saveMp3Button.Size = new System.Drawing.Size(90, 27);
            this.saveMp3Button.TabIndex = 3;
            this.saveMp3Button.Text = "Save MP3";
            this.saveMp3Button.UseVisualStyleBackColor = true;
            this.saveMp3Button.Click += new System.EventHandler(this.saveMp3Button_Click);
            // 
            // languageComboBox
            // 
            this.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languageComboBox.FormattingEnabled = true;
            this.languageComboBox.Location = new System.Drawing.Point(80, 88);
            this.languageComboBox.Name = "languageComboBox";
            this.languageComboBox.Size = new System.Drawing.Size(220, 23);
            this.languageComboBox.TabIndex = 4;
            this.languageComboBox.SelectedIndexChanged += new System.EventHandler(this.languageComboBox_SelectedIndexChanged);
            // 
            // voiceComboBox
            // 
            this.voiceComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.voiceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.voiceComboBox.FormattingEnabled = true;
            this.voiceComboBox.Location = new System.Drawing.Point(350, 88);
            this.voiceComboBox.Name = "voiceComboBox";
            this.voiceComboBox.Size = new System.Drawing.Size(438, 23);
            this.voiceComboBox.TabIndex = 5;
            this.voiceComboBox.SelectedIndexChanged += new System.EventHandler(this.voiceComboBox_SelectedIndexChanged);
            // 
            // languageLabel
            // 
            this.languageLabel.AutoSize = true;
            this.languageLabel.Location = new System.Drawing.Point(12, 92);
            this.languageLabel.Name = "languageLabel";
            this.languageLabel.Size = new System.Drawing.Size(62, 15);
            this.languageLabel.TabIndex = 6;
            this.languageLabel.Text = "Language";
            // 
            // voiceLabel
            // 
            this.voiceLabel.AutoSize = true;
            this.voiceLabel.Location = new System.Drawing.Point(310, 92);
            this.voiceLabel.Name = "voiceLabel";
            this.voiceLabel.Size = new System.Drawing.Size(36, 15);
            this.voiceLabel.TabIndex = 7;
            this.voiceLabel.Text = "Voice";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.voiceLabel);
            this.Controls.Add(this.languageLabel);
            this.Controls.Add(this.voiceComboBox);
            this.Controls.Add(this.languageComboBox);
            this.Controls.Add(this.saveMp3Button);
            this.Controls.Add(this.saveWavButton);
            this.Controls.Add(this.speakButton);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button speakButton;
        private System.Windows.Forms.Button saveWavButton;
        private System.Windows.Forms.Button saveMp3Button;
        private System.Windows.Forms.ComboBox languageComboBox;
        private System.Windows.Forms.ComboBox voiceComboBox;
        private System.Windows.Forms.Label languageLabel;
        private System.Windows.Forms.Label voiceLabel;
    }
}
