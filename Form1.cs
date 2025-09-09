using System.Speech.Synthesis;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using NAudio.Wave;
using NAudio.MediaFoundation;

namespace tts
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer _synth = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Load voices
            _installedVoices = _synth.GetInstalledVoices()
                                     .Where(v => v.Enabled)
                                     .ToList();

            if (_installedVoices.Count == 0)
            {
                MessageBox.Show(this,
                    "No TTS voices are installed. Install a speech language in Windows Settings.",
                    "No voices", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Build distinct list of cultures from installed voices
            var cultures = _installedVoices
                .Select(v => v.VoiceInfo.Culture)
                .GroupBy(c => c.Name)
                .Select(g => g.First())
                .OrderBy(c => c.DisplayName)
                .ToList();

            // Bind languages
            languageComboBox.DisplayMember = nameof(CultureInfo.DisplayName);
            languageComboBox.ValueMember = nameof(CultureInfo.Name);
            languageComboBox.DataSource = cultures;

            // Default to current voice's culture if available
            var currentCultureName = _synth.Voice?.Culture?.Name;
            var cultureToSelect = cultures.FirstOrDefault(c => c.Name == currentCultureName) ?? cultures.First();

            languageComboBox.SelectedItem = cultureToSelect;
            UpdateVoicesForCulture(cultureToSelect, _synth.Voice?.Name);
        }

        private void languageComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (languageComboBox.SelectedItem is CultureInfo culture)
            {
                UpdateVoicesForCulture(culture, null);
            }
        }

        private void voiceComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (voiceComboBox.SelectedItem is string voiceName && !string.IsNullOrWhiteSpace(voiceName))
            {
                try
                {
                    _synth.SelectVoice(voiceName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Unable to select voice:\n{ex.Message}", "Voice selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void UpdateVoicesForCulture(CultureInfo culture, string? preferVoiceName)
        {
            var voiceNames = _installedVoices
                .Where(v => v.VoiceInfo.Culture.Name == culture.Name)
                .Select(v => v.VoiceInfo.Name)
                .OrderBy(n => n)
                .ToList();

            voiceComboBox.DataSource = voiceNames;

            // Try to keep or select a voice
            string? toSelect = null;
            if (!string.IsNullOrEmpty(preferVoiceName) && voiceNames.Contains(preferVoiceName))
                toSelect = preferVoiceName;
            else if (voiceNames.Count > 0)
                toSelect = voiceNames[0];

            if (!string.IsNullOrEmpty(toSelect))
            {
                voiceComboBox.SelectedItem = toSelect;
                try { _synth.SelectVoice(toSelect); } catch { /* ignore and let user change */ }
            }
        }

        private void speakButton_Click(object? sender, EventArgs e)
        {
            var text = textBox1.Text;
            if (string.IsNullOrWhiteSpace(text))
                return;

            // Cancel any ongoing speech and speak new text asynchronously
            _synth.SpeakAsyncCancelAll();
            _synth.SpeakAsync(text);
        }

        private void saveWavButton_Click(object? sender, EventArgs e)
        {
            var text = textBox1.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show(this, "Please enter text to save.", "No text", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Save as WAV",
                Filter = "WAV files (*.wav)|*.wav",
                FileName = "speech.wav",
                AddExtension = true,
                DefaultExt = "wav"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _synth.SpeakAsyncCancelAll();
                _synth.SetOutputToWaveFile(sfd.FileName);
                _synth.Speak(text); // synchronous to complete the file
                _synth.SetOutputToDefaultAudioDevice();

                MessageBox.Show(this, "Saved WAV successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _synth.SetOutputToDefaultAudioDevice();
                MessageBox.Show(this, $"Failed to save WAV:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveMp3Button_Click(object? sender, EventArgs e)
        {
            var text = textBox1.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show(this, "Please enter text to save.", "No text", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Save as MP3",
                Filter = "MP3 files (*.mp3)|*.mp3",
                FileName = "speech.mp3",
                AddExtension = true,
                DefaultExt = "mp3"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                // Render TTS to a WAV stream first
                using var wavStream = new MemoryStream();
                _synth.SpeakAsyncCancelAll();
                _synth.SetOutputToWaveStream(wavStream);
                _synth.Speak(text); // synchronous
                _synth.SetOutputToDefaultAudioDevice();

                wavStream.Position = 0;

                // Encode WAV -> MP3 via Media Foundation
                MediaFoundationApi.Startup();
                try
                {
                    using var reader = new WaveFileReader(wavStream);
                    MediaFoundationEncoder.EncodeToMp3(reader, sfd.FileName, 128_000);
                }
                finally
                {
                    MediaFoundationApi.Shutdown();
                }

                MessageBox.Show(this, "Saved MP3 successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _synth.SetOutputToDefaultAudioDevice();
                MessageBox.Show(this, $"Failed to save MP3:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _synth.Dispose();
            base.OnFormClosed(e);
        }
    }
}
