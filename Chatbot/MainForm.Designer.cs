namespace Chatbot;

partial class MainForm
{
    /// <summary>
    /// Tasarımcı değişkeni.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Kullanılan kaynakları temizler.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuAc = new ToolStripMenuItem();
        mnuMetinDisaAktar = new ToolStripMenuItem();
        mnuAyirac1 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuSohbet = new ToolStripMenuItem();
        mnuTemizle = new ToolStripMenuItem();
        mnuDurdur = new ToolStripMenuItem();
        mnuAyirac2 = new ToolStripSeparator();
        mnuModelYenile = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuKomutlar = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();
        pnlUst = new Panel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnModelYenile = new Button();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblSistem = new Label();
        txtSistem = new TextBox();
        pnlSohbet = new Panel();
        rtbSohbet = new RichTextBox();
        pnlAlt = new Panel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        lblIpucu = new Label();
        lblKarakter = new Label();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgBekleme = new ToolStripProgressBar();
        lblMesajSayisi = new ToolStripStatusLabel();
        lblHiz = new ToolStripStatusLabel();
        tmrBekleme = new System.Windows.Forms.Timer(components);
        ipucu = new ToolTip(components);
        menuStrip.SuspendLayout();
        pnlUst.SuspendLayout();
        pnlSohbet.SuspendLayout();
        pnlAlt.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuSohbet, mnuYardim });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(900, 24);
        menuStrip.TabIndex = 0;
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuKaydet, mnuAc, mnuMetinDisaAktar, mnuAyirac1, mnuCikis });
        mnuDosya.Name = "mnuDosya";
        mnuDosya.Text = "&Dosya";
        //
        // mnuKaydet
        //
        mnuKaydet.Name = "mnuKaydet";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Text = "Sohbeti &Kaydet (.json)...";
        mnuKaydet.Click += MnuKaydet_Click;
        //
        // mnuAc
        //
        mnuAc.Name = "mnuAc";
        mnuAc.ShortcutKeys = Keys.Control | Keys.O;
        mnuAc.Text = "Sohbet &Aç (.json)...";
        mnuAc.Click += MnuAc_Click;
        //
        // mnuMetinDisaAktar
        //
        mnuMetinDisaAktar.Name = "mnuMetinDisaAktar";
        mnuMetinDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
        mnuMetinDisaAktar.Text = "&Metin Olarak Dışa Aktar (.txt)...";
        mnuMetinDisaAktar.Click += MnuMetinDisaAktar_Click;
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += (_, _) => Close();
        //
        // mnuSohbet
        //
        mnuSohbet.DropDownItems.AddRange(new ToolStripItem[] { mnuTemizle, mnuDurdur, mnuAyirac2, mnuModelYenile });
        mnuSohbet.Name = "mnuSohbet";
        mnuSohbet.Text = "&Sohbet";
        //
        // mnuTemizle
        //
        mnuTemizle.Name = "mnuTemizle";
        mnuTemizle.ShortcutKeys = Keys.Control | Keys.L;
        mnuTemizle.Text = "Geçmişi &Temizle (Yeni Sohbet)";
        mnuTemizle.Click += BtnTemizle_Click;
        //
        // mnuDurdur
        //
        mnuDurdur.Name = "mnuDurdur";
        mnuDurdur.ShortcutKeyDisplayString = "Esc";
        mnuDurdur.Text = "Cevabı &Durdur";
        mnuDurdur.Click += BtnDurdur_Click;
        //
        // mnuModelYenile
        //
        mnuModelYenile.Name = "mnuModelYenile";
        mnuModelYenile.ShortcutKeys = Keys.F5;
        mnuModelYenile.Text = "&Modelleri Yenile";
        mnuModelYenile.Click += BtnModelYenile_Click;
        //
        // mnuYardim
        //
        mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuKomutlar, mnuHakkinda });
        mnuYardim.Name = "mnuYardim";
        mnuYardim.Text = "&Yardım";
        //
        // mnuKomutlar
        //
        mnuKomutlar.Name = "mnuKomutlar";
        mnuKomutlar.ShortcutKeys = Keys.F1;
        mnuKomutlar.Text = "&Komutlar ve Kısayollar";
        mnuKomutlar.Click += MnuKomutlar_Click;
        //
        // mnuHakkinda
        //
        mnuHakkinda.Name = "mnuHakkinda";
        mnuHakkinda.Text = "&Hakkında";
        mnuHakkinda.Click += MnuHakkinda_Click;
        //
        // pnlUst
        //
        pnlUst.Controls.Add(lblModel);
        pnlUst.Controls.Add(cmbModel);
        pnlUst.Controls.Add(btnModelYenile);
        pnlUst.Controls.Add(lblRol);
        pnlUst.Controls.Add(cmbRol);
        pnlUst.Controls.Add(lblSistem);
        pnlUst.Controls.Add(txtSistem);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Location = new Point(0, 24);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(900, 106);
        pnlUst.TabIndex = 1;
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 14);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Location = new Point(76, 10);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(270, 25);
        cmbModel.TabIndex = 1;
        cmbModel.SelectedIndexChanged += CmbModel_SelectedIndexChanged;
        //
        // btnModelYenile
        //
        btnModelYenile.Location = new Point(352, 9);
        btnModelYenile.Name = "btnModelYenile";
        btnModelYenile.Size = new Size(80, 27);
        btnModelYenile.TabIndex = 2;
        btnModelYenile.Text = "Yenile";
        btnModelYenile.UseVisualStyleBackColor = true;
        btnModelYenile.Click += BtnModelYenile_Click;
        //
        // lblRol
        //
        lblRol.AutoSize = true;
        lblRol.Location = new Point(452, 14);
        lblRol.Name = "lblRol";
        lblRol.Text = "Bot rolü:";
        //
        // cmbRol
        //
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Location = new Point(520, 10);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(240, 25);
        cmbRol.TabIndex = 3;
        cmbRol.SelectedIndexChanged += CmbRol_SelectedIndexChanged;
        //
        // lblSistem
        //
        lblSistem.AutoSize = true;
        lblSistem.Location = new Point(12, 50);
        lblSistem.Name = "lblSistem";
        lblSistem.Text = "Sistem talimatı:";
        //
        // txtSistem
        //
        txtSistem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSistem.Location = new Point(120, 44);
        txtSistem.MaxLength = 2000;
        txtSistem.Multiline = true;
        txtSistem.Name = "txtSistem";
        txtSistem.ScrollBars = ScrollBars.Vertical;
        txtSistem.Size = new Size(766, 54);
        txtSistem.TabIndex = 4;
        txtSistem.TextChanged += TxtSistem_TextChanged;
        //
        // pnlSohbet
        //
        pnlSohbet.BackColor = Color.White;
        pnlSohbet.BorderStyle = BorderStyle.FixedSingle;
        pnlSohbet.Controls.Add(rtbSohbet);
        pnlSohbet.Dock = DockStyle.Fill;
        pnlSohbet.Name = "pnlSohbet";
        pnlSohbet.Padding = new Padding(12, 8, 6, 8);
        pnlSohbet.TabIndex = 2;
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.DetectUrls = true;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.HideSelection = false;
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.TabIndex = 0;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(txtMesaj);
        pnlAlt.Controls.Add(btnGonder);
        pnlAlt.Controls.Add(btnDurdur);
        pnlAlt.Controls.Add(btnTemizle);
        pnlAlt.Controls.Add(lblIpucu);
        pnlAlt.Controls.Add(lblKarakter);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(900, 104);
        pnlAlt.TabIndex = 3;
        //
        // txtMesaj
        //
        txtMesaj.AcceptsReturn = true;
        txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Location = new Point(12, 10);
        txtMesaj.MaxLength = 4000;
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajını yaz ve Enter'a bas...";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.Size = new Size(648, 64);
        txtMesaj.TabIndex = 0;
        txtMesaj.TextChanged += TxtMesaj_TextChanged;
        txtMesaj.KeyDown += TxtMesaj_KeyDown;
        //
        // btnGonder
        //
        btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGonder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnGonder.Location = new Point(670, 10);
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(106, 32);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += BtnGonder_Click;
        //
        // btnDurdur
        //
        btnDurdur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDurdur.Enabled = false;
        btnDurdur.Location = new Point(782, 10);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(106, 32);
        btnDurdur.TabIndex = 2;
        btnDurdur.Text = "Durdur";
        btnDurdur.UseVisualStyleBackColor = true;
        btnDurdur.Click += BtnDurdur_Click;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Location = new Point(670, 46);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(218, 28);
        btnTemizle.TabIndex = 3;
        btnTemizle.Text = "Yeni sohbet (geçmişi temizle)";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += BtnTemizle_Click;
        //
        // lblIpucu
        //
        lblIpucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblIpucu.AutoSize = true;
        lblIpucu.ForeColor = Color.DimGray;
        lblIpucu.Location = new Point(12, 80);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = "Enter: gönder  ·  Shift+Enter: yeni satır  ·  Esc: durdur  ·  /yardim: komutlar";
        //
        // lblKarakter
        //
        lblKarakter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblKarakter.ForeColor = Color.DimGray;
        lblKarakter.Location = new Point(560, 80);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Size = new Size(98, 17);
        lblKarakter.Text = "0 / 4000";
        lblKarakter.TextAlign = ContentAlignment.MiddleRight;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, prgBekleme, lblMesajSayisi, lblHiz });
        statusStrip.Name = "statusStrip";
        statusStrip.SizingGrip = true;
        statusStrip.TabIndex = 4;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgBekleme
        //
        prgBekleme.MarqueeAnimationSpeed = 30;
        prgBekleme.Name = "prgBekleme";
        prgBekleme.Size = new Size(100, 16);
        prgBekleme.Style = ProgressBarStyle.Marquee;
        prgBekleme.Visible = false;
        //
        // lblMesajSayisi
        //
        lblMesajSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblMesajSayisi.Name = "lblMesajSayisi";
        lblMesajSayisi.Text = "Geçmiş: 0 mesaj";
        //
        // lblHiz
        //
        lblHiz.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblHiz.Name = "lblHiz";
        lblHiz.Text = "";
        //
        // tmrBekleme
        //
        tmrBekleme.Interval = 500;
        tmrBekleme.Tick += TmrBekleme_Tick;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 680);
        Controls.Add(pnlSohbet);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(760, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 – LLM ile Sohbet Botu";
        FormClosing += MainForm_FormClosing;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        pnlSohbet.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripMenuItem mnuAc;
    private ToolStripMenuItem mnuMetinDisaAktar;
    private ToolStripSeparator mnuAyirac1;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuSohbet;
    private ToolStripMenuItem mnuTemizle;
    private ToolStripMenuItem mnuDurdur;
    private ToolStripSeparator mnuAyirac2;
    private ToolStripMenuItem mnuModelYenile;
    private ToolStripMenuItem mnuYardim;
    private ToolStripMenuItem mnuKomutlar;
    private ToolStripMenuItem mnuHakkinda;
    private Panel pnlUst;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnModelYenile;
    private Label lblRol;
    private ComboBox cmbRol;
    private Label lblSistem;
    private TextBox txtSistem;
    private Panel pnlSohbet;
    private RichTextBox rtbSohbet;
    private Panel pnlAlt;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnDurdur;
    private Button btnTemizle;
    private Label lblIpucu;
    private Label lblKarakter;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgBekleme;
    private ToolStripStatusLabel lblMesajSayisi;
    private ToolStripStatusLabel lblHiz;
    private System.Windows.Forms.Timer tmrBekleme;
    private ToolTip ipucu;
}
