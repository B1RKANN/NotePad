namespace NotePad
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem dosyaMenuItem;
        private System.Windows.Forms.ToolStripMenuItem duzenMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bicimMenuItem;

        private System.Windows.Forms.ToolStripMenuItem yeniMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kaydetMenuItem;
        private System.Windows.Forms.ToolStripMenuItem farkliKaydetMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cikisMenuItem;

        private System.Windows.Forms.ToolStripMenuItem kesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kopyalaMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yapistirMenuItem;
        private System.Windows.Forms.ToolStripMenuItem geriAlMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tumunuSecMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bulMenuItem;

        private System.Windows.Forms.ToolStripMenuItem yaziTipiMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yaziBoyutuMenuItem;
        private System.Windows.Forms.ToolStripMenuItem renkSecMenuItem;

        private System.Windows.Forms.TextBox txtEditor;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.FontDialog fontDialog;
        private System.Windows.Forms.ColorDialog colorDialog;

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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.dosyaMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kaydetMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.farkliKaydetMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cikisMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.duzenMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kopyalaMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yapistirMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.geriAlMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tumunuSecMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bulMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bicimMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yaziTipiMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yaziBoyutuMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renkSecMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtEditor = new System.Windows.Forms.TextBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.fontDialog = new System.Windows.Forms.FontDialog();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaMenuItem,
            this.duzenMenuItem,
            this.bicimMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // dosyaMenuItem
            // 
            this.dosyaMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniMenuItem,
            this.acMenuItem,
            this.kaydetMenuItem,
            this.farkliKaydetMenuItem,
            new System.Windows.Forms.ToolStripSeparator(),
            this.cikisMenuItem});
            this.dosyaMenuItem.Name = "dosyaMenuItem";
            this.dosyaMenuItem.Size = new System.Drawing.Size(62, 24);
            this.dosyaMenuItem.Text = "Dosya";
            // 
            // yeniMenuItem
            // 
            this.yeniMenuItem.Name = "yeniMenuItem";
            this.yeniMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.yeniMenuItem.Size = new System.Drawing.Size(224, 26);
            this.yeniMenuItem.Text = "Yeni";
            // 
            // acMenuItem
            // 
            this.acMenuItem.Name = "acMenuItem";
            this.acMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.acMenuItem.Size = new System.Drawing.Size(224, 26);
            this.acMenuItem.Text = "Aç";
            // 
            // kaydetMenuItem
            // 
            this.kaydetMenuItem.Name = "kaydetMenuItem";
            this.kaydetMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.kaydetMenuItem.Size = new System.Drawing.Size(224, 26);
            this.kaydetMenuItem.Text = "Kaydet";
            // 
            // farkliKaydetMenuItem
            // 
            this.farkliKaydetMenuItem.Name = "farkliKaydetMenuItem";
            this.farkliKaydetMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F12;
            this.farkliKaydetMenuItem.Size = new System.Drawing.Size(224, 26);
            this.farkliKaydetMenuItem.Text = "Farklı Kaydet";
            // 
            // cikisMenuItem
            // 
            this.cikisMenuItem.Name = "cikisMenuItem";
            this.cikisMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.cikisMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cikisMenuItem.Text = "Çıkış";
            // 
            // duzenMenuItem
            // 
            this.duzenMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kesMenuItem,
            this.kopyalaMenuItem,
            this.yapistirMenuItem,
            this.geriAlMenuItem,
            this.tumunuSecMenuItem,
            this.bulMenuItem});
            this.duzenMenuItem.Name = "duzenMenuItem";
            this.duzenMenuItem.Size = new System.Drawing.Size(62, 24);
            this.duzenMenuItem.Text = "Düzen";
            // 
            // kesMenuItem
            // 
            this.kesMenuItem.Name = "kesMenuItem";
            this.kesMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.kesMenuItem.Size = new System.Drawing.Size(224, 26);
            this.kesMenuItem.Text = "Kes";
            // 
            // kopyalaMenuItem
            // 
            this.kopyalaMenuItem.Name = "kopyalaMenuItem";
            this.kopyalaMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.kopyalaMenuItem.Size = new System.Drawing.Size(224, 26);
            this.kopyalaMenuItem.Text = "Kopyala";
            // 
            // yapistirMenuItem
            // 
            this.yapistirMenuItem.Name = "yapistirMenuItem";
            this.yapistirMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.yapistirMenuItem.Size = new System.Drawing.Size(224, 26);
            this.yapistirMenuItem.Text = "Yapıştır";
            // 
            // geriAlMenuItem
            // 
            this.geriAlMenuItem.Name = "geriAlMenuItem";
            this.geriAlMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.geriAlMenuItem.Size = new System.Drawing.Size(224, 26);
            this.geriAlMenuItem.Text = "Geri Al";
            // 
            // tumunuSecMenuItem
            // 
            this.tumunuSecMenuItem.Name = "tumunuSecMenuItem";
            this.tumunuSecMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.tumunuSecMenuItem.Size = new System.Drawing.Size(224, 26);
            this.tumunuSecMenuItem.Text = "Tümünü Seç";
            // 
            // bulMenuItem
            // 
            this.bulMenuItem.Name = "bulMenuItem";
            this.bulMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.bulMenuItem.Size = new System.Drawing.Size(224, 26);
            this.bulMenuItem.Text = "Bul";
            // 
            // bicimMenuItem
            // 
            this.bicimMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yaziTipiMenuItem,
            this.yaziBoyutuMenuItem,
            this.renkSecMenuItem});
            this.bicimMenuItem.Name = "bicimMenuItem";
            this.bicimMenuItem.Size = new System.Drawing.Size(58, 24);
            this.bicimMenuItem.Text = "Biçim";
            // 
            // yaziTipiMenuItem
            // 
            this.yaziTipiMenuItem.Name = "yaziTipiMenuItem";
            this.yaziTipiMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.yaziTipiMenuItem.Size = new System.Drawing.Size(224, 26);
            this.yaziTipiMenuItem.Text = "Yazı Tipi Değiştir";
            // 
            // yaziBoyutuMenuItem
            // 
            this.yaziBoyutuMenuItem.Name = "yaziBoyutuMenuItem";
            this.yaziBoyutuMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.P)));
            this.yaziBoyutuMenuItem.Size = new System.Drawing.Size(224, 26);
            this.yaziBoyutuMenuItem.Text = "Yazı Boyutu Ayarla";
            // 
            // renkSecMenuItem
            // 
            this.renkSecMenuItem.Name = "renkSecMenuItem";
            this.renkSecMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.C)));
            this.renkSecMenuItem.Size = new System.Drawing.Size(224, 26);
            this.renkSecMenuItem.Text = "Renk Seç";
            // 
            // txtEditor
            // 
            this.txtEditor.AcceptsReturn = true;
            this.txtEditor.AcceptsTab = true;
            this.txtEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEditor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEditor.Location = new System.Drawing.Point(0, 28);
            this.txtEditor.Multiline = true;
            this.txtEditor.Name = "txtEditor";
            this.txtEditor.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtEditor.WordWrap = false;
            this.txtEditor.Size = new System.Drawing.Size(800, 400);
            this.txtEditor.TabIndex = 1;
            this.txtEditor.TextChanged += new System.EventHandler(this.txtEditor_TextChanged);
            this.txtEditor.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtEditor_KeyUp);
            this.txtEditor.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtEditor_MouseUp);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 428);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(800, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(41, 16);
            this.statusLabel.Text = "Hazır";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtEditor);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notepad – (Kaydedilmedi)";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
