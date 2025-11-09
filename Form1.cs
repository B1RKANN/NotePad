using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace NotePad
{
    public partial class Form1 : Form
    {
        private string? currentFilePath;
        private bool isDirty;
        private bool suppressTextChanged;

        public Form1()
        {
            InitializeComponent();
            // Olay bağlamalarını çalışma zamanında yap
            yeniMenuItem.Click += YeniMenuItem_Click;
            acMenuItem.Click += AcMenuItem_Click;
            kaydetMenuItem.Click += KaydetMenuItem_Click;
            farkliKaydetMenuItem.Click += FarkliKaydetMenuItem_Click;
            cikisMenuItem.Click += CikisMenuItem_Click;

            kesMenuItem.Click += KesMenuItem_Click;
            kopyalaMenuItem.Click += KopyalaMenuItem_Click;
            yapistirMenuItem.Click += YapistirMenuItem_Click;
            geriAlMenuItem.Click += GeriAlMenuItem_Click;
            tumunuSecMenuItem.Click += TumunuSecMenuItem_Click;
            bulMenuItem.Click += BulMenuItem_Click;

            yaziTipiMenuItem.Click += YaziTipiMenuItem_Click;
            yaziBoyutuMenuItem.Click += YaziBoyutuMenuItem_Click;
            renkSecMenuItem.Click += RenkSecMenuItem_Click;
            UpdateTitle();
            UpdateStatus();
        }

        private void UpdateTitle()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                Text = "Notepad – (Kaydedilmedi)";
            }
            else
            {
                var name = Path.GetFileName(currentFilePath);
                Text = isDirty ? $"Notepad – {name} (Kaydedilmedi)" : $"Notepad – {name}";
            }
        }

        private void UpdateStatus()
        {
            if (statusLabel == null || txtEditor == null) return;
            int line = txtEditor.GetLineFromCharIndex(txtEditor.SelectionStart) + 1;
            int col = txtEditor.SelectionStart - txtEditor.GetFirstCharIndexOfCurrentLine() + 1;
            statusLabel.Text = $"Satır: {line}, Sütun: {col} | Uzunluk: {txtEditor.TextLength}";
        }

        private bool OfferSaveIfDirty()
        {
            if (!isDirty) return true;
            var result = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?", "Onay", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes)
            {
                return SaveFile();
            }
            return true;
        }

        private bool SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                return SaveFileAs();
            }

            try
            {
                File.WriteAllText(currentFilePath, txtEditor.Text);
                isDirty = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool SaveFileAs()
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Text Dosyaları (*.txt)|*.txt",
                DefaultExt = "txt",
                AddExtension = true,
                FileName = string.IsNullOrEmpty(currentFilePath) ? "metin.txt" : Path.GetFileName(currentFilePath)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(sfd.FileName, txtEditor.Text);
                    currentFilePath = sfd.FileName;
                    isDirty = false;
                    UpdateTitle();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return false;
        }

        private void YeniMenuItem_Click(object sender, EventArgs e)
        {
            if (!OfferSaveIfDirty()) return;
            suppressTextChanged = true;
            txtEditor.Clear();
            suppressTextChanged = false;
            currentFilePath = null;
            isDirty = false;
            UpdateTitle();
            UpdateStatus();
        }

        private void AcMenuItem_Click(object sender, EventArgs e)
        {
            if (!OfferSaveIfDirty()) return;
            using var ofd = new OpenFileDialog
            {
                Filter = "Text Dosyaları (*.txt)|*.txt",
                Multiselect = false
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    suppressTextChanged = true;
                    var content = File.ReadAllText(ofd.FileName);
                    txtEditor.Text = content;
                    suppressTextChanged = false;
                    currentFilePath = ofd.FileName;
                    isDirty = false;
                    UpdateTitle();
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Açma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void KaydetMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void FarkliKaydetMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void CikisMenuItem_Click(object sender, EventArgs e)
        {
            if (!OfferSaveIfDirty()) return;
            Close();
        }

        private void KesMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Cut();
            UpdateStatus();
        }

        private void KopyalaMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Copy();
            UpdateStatus();
        }

        private void YapistirMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.Paste();
            UpdateStatus();
        }

        private void GeriAlMenuItem_Click(object sender, EventArgs e)
        {
            if (txtEditor.CanUndo)
            {
                txtEditor.Undo();
            }
            UpdateStatus();
        }

        private void TumunuSecMenuItem_Click(object sender, EventArgs e)
        {
            txtEditor.SelectAll();
            UpdateStatus();
        }

        private void BulMenuItem_Click(object sender, EventArgs e)
        {
            string term = Interaction.InputBox("Aranacak metni girin:", "Bul", "");
            if (string.IsNullOrEmpty(term)) return;

            int start = txtEditor.SelectionStart + txtEditor.SelectionLength;
            int index = txtEditor.Text.IndexOf(term, start, StringComparison.CurrentCultureIgnoreCase);
            if (index == -1)
            {
                index = txtEditor.Text.IndexOf(term, 0, StringComparison.CurrentCultureIgnoreCase);
            }
            if (index >= 0)
            {
                txtEditor.SelectionStart = index;
                txtEditor.SelectionLength = term.Length;
                txtEditor.Focus();
            }
            else
            {
                MessageBox.Show("Aranan metin bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateStatus();
        }

        private void YaziTipiMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog.Font = txtEditor.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                txtEditor.Font = fontDialog.Font;
            }
            UpdateStatus();
        }

        private void YaziBoyutuMenuItem_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Yazı boyutu (örn. 12):", "Yazı Boyutu Ayarla", txtEditor.Font.Size.ToString());
            if (string.IsNullOrWhiteSpace(input)) return;
            if (float.TryParse(input, out float size) && size > 0f)
            {
                txtEditor.Font = new Font(txtEditor.Font.FontFamily, size, txtEditor.Font.Style);
            }
            else
            {
                MessageBox.Show("Geçerli bir sayı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateStatus();
        }

        private void RenkSecMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog.Color = txtEditor.ForeColor;
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                txtEditor.ForeColor = colorDialog.Color;
            }
            UpdateStatus();
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            if (!suppressTextChanged)
            {
                isDirty = true;
                UpdateTitle();
            }
            UpdateStatus();
        }

        private void txtEditor_KeyUp(object? sender, KeyEventArgs e)
        {
            UpdateStatus();
        }

        private void txtEditor_MouseUp(object? sender, MouseEventArgs e)
        {
            UpdateStatus();
        }
    }
}
