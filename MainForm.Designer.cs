#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip _menuStrip = null!;
    private ToolStripMenuItem _menuDosya = null!;
    private ToolStripMenuItem _menuYeniNot = null!;
    private ToolStripMenuItem _menuKaydet = null!;
    private ToolStripMenuItem _menuFarkliJsonKaydet = null!;
    private ToolStripMenuItem _menuJsonYukle = null!;
    private ToolStripMenuItem _menuXmlKaydet = null!;
    private ToolStripMenuItem _menuXmlYukle = null!;
    private ToolStripMenuItem _menuTxtDisaAktar = null!;
    private ToolStripMenuItem _menuTxtIceAktar = null!;
    private ToolStripMenuItem _menuBozukDosyaSimulasyonu = null!;
    private ToolStripMenuItem _menuCikis = null!;

    private ToolStripMenuItem _menuBicim = null!;
    private ToolStripMenuItem _menuKalin = null!;
    private ToolStripMenuItem _menuItalik = null!;
    private ToolStripMenuItem _menuAltiCizili = null!;
    private ToolStripMenuItem _menuYaziTipiSec = null!;
    private ToolStripMenuItem _menuYaziRengiSec = null!;
    private ToolStripMenuItem _menuVurguRengiSec = null!;
    private ToolStripMenuItem _menuMaddeIsareti = null!;
    private ToolStripMenuItem _menuBicimTemizle = null!;

    private ToolStripMenuItem _menuAyarlar = null!;
    private ToolStripMenuItem _menuOtomatikKaydet = null!;
    private ToolStripMenuItem _menuHakkinda = null!;

    private Panel _headerPanel = null!;
    private Label _lblUygulamaBaslik = null!;
    private Label _lblUygulamaAltBaslik = null!;
    private Label _lblIstatistikRozet = null!;
    private Label _lblOtomatikKayitRozet = null!;
    private Button _btnHizliJsonKaydet = null!;
    private Button _btnHizliJsonYukle = null!;

    private SplitContainer _splitContainer = null!;

    // Sol Panel (Arama, Filtreleme, ListBox)
    private TextBox _txtArama = null!;
    private Button _btnAramaTemizle = null!;
    private ComboBox _cmbFiltreKategori = null!;
    private ComboBox _cmbSiralama = null!;
    private CheckBox _chkSadeceFavoriler = null!;
    private Label _lblListeSayac = null!;
    private ListBox _lstNotlar = null!;

    // Sağ Panel (Not Detayları, RichTextBox, İşlem Butonları)
    private TextBox _txtBaslik = null!;
    private ComboBox _cmbKategori = null!;
    private TextBox _txtEtiketler = null!;
    private CheckBox _chkFavori = null!;

    private Panel _pnlRichToolbar = null!;
    private Button _btnBold = null!;
    private Button _btnItalic = null!;
    private Button _btnUnderline = null!;
    private Button _btnFontBuyut = null!;
    private Button _btnFontKucult = null!;
    private Button _btnYaziRengi = null!;
    private Button _btnVurguRengi = null!;
    private Button _btnListe = null!;
    private Button _btnBicimSifirla = null!;
    private Label _lblKelimeSayaci = null!;

    private RichTextBox _rtbIcerik = null!;
    private Label _lblTarihBilgisi = null!;

    private Button _btnYeniEkle = null!;
    private Button _btnGuncelle = null!;
    private Button _btnSil = null!;
    private Button _btnTxtAktar = null!;
    private Button _btnFormuTemizle = null!;

    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblDurumMesaji = null!;
    private ToolStripStatusLabel _lblDosyaYoluDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        SuspendLayout();

        Text = "YMH219 - Not Defteri Uygulaması (Dosya İşlemleri & JSON/XML Serileştirme)";
        Size = new Size(1240, 800);
        MinimumSize = new Size(1020, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        KeyPreview = true;

        OlusturMenuStrip();
        OlusturHeaderPanel();
        OlusturStatusStrip();
        OlusturAnaSplitContainer();

        Controls.Add(_splitContainer);
        Controls.Add(_headerPanel);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
        MainMenuStrip = _menuStrip;

        ResumeLayout(false);
        PerformLayout();
    }

    private void OlusturMenuStrip()
    {
        _menuStrip = new MenuStrip
        {
            BackColor = Color.FromArgb(255, 255, 255),
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI Semibold", 9.25F),
            Padding = new Padding(8, 3, 0, 3)
        };

        _menuDosya = new ToolStripMenuItem("📁 &Dosya");
        _menuYeniNot = new ToolStripMenuItem("➕ Yeni Not Hazırla", null, (_, _) => FormuYeniNotIcinTemizle())
        {
            ShortcutKeys = Keys.Control | Keys.N
        };
        _menuKaydet = new ToolStripMenuItem("💾 Seçili Notu Kaydet / Güncelle", null, (_, _) => KaydetVeyaGuncelleKomutu())
        {
            ShortcutKeys = Keys.Control | Keys.S
        };
        _menuFarkliJsonKaydet = new ToolStripMenuItem("📤 Tüm Notları JSON Dosyasına Farklı Kaydet...", null, (_, _) => FarkliJsonKaydetDialog());
        _menuJsonYukle = new ToolStripMenuItem("📥 JSON Dosyasından Notları Yükle...", null, (_, _) => JsonYukleDialog())
        {
            ShortcutKeys = Keys.Control | Keys.O
        };
        _menuXmlKaydet = new ToolStripMenuItem("🗂️ Tüm Notları XML Olarak Dışa Aktar...", null, (_, _) => XmlKaydetDialog());
        _menuXmlYukle = new ToolStripMenuItem("📂 XML Dosyasından Notları Yükle...", null, (_, _) => XmlYukleDialog());
        _menuTxtDisaAktar = new ToolStripMenuItem("📄 Seçili Notu Düz Metin (.txt) Olarak Dışa Aktar...", null, (_, _) => SeciliNotuTxtDisaAktar())
        {
            ShortcutKeys = Keys.Control | Keys.E
        };
        _menuTxtIceAktar = new ToolStripMenuItem("📃 Düz Metin (.txt) Dosyasını Yeni Not Olarak İçe Aktar...", null, (_, _) => TxtDosyasindanNotIceAktarDialog());
        _menuBozukDosyaSimulasyonu = new ToolStripMenuItem("🛡️ Bozuk JSON Dosyası Hata Yönetimi Testi Çalıştır", null, (_, _) => BozukDosyaHataYonetimiTesti());
        _menuCikis = new ToolStripMenuItem("🚪 Çıkış", null, (_, _) => Close());

        _menuDosya.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuYeniNot,
            _menuKaydet,
            new ToolStripSeparator(),
            _menuFarkliJsonKaydet,
            _menuJsonYukle,
            new ToolStripSeparator(),
            _menuXmlKaydet,
            _menuXmlYukle,
            new ToolStripSeparator(),
            _menuTxtDisaAktar,
            _menuTxtIceAktar,
            new ToolStripSeparator(),
            _menuBozukDosyaSimulasyonu,
            new ToolStripSeparator(),
            _menuCikis
        });

        _menuBicim = new ToolStripMenuItem("🎨 &Zengin Metin Biçimlendirme");
        _menuKalin = new ToolStripMenuItem("Kalın (Bold)", null, (_, _) => YaziStiliDegistir(FontStyle.Bold))
        {
            ShortcutKeys = Keys.Control | Keys.B
        };
        _menuItalik = new ToolStripMenuItem("İtalik (Italic)", null, (_, _) => YaziStiliDegistir(FontStyle.Italic))
        {
            ShortcutKeys = Keys.Control | Keys.I
        };
        _menuAltiCizili = new ToolStripMenuItem("Altı Çizili (Underline)", null, (_, _) => YaziStiliDegistir(FontStyle.Underline))
        {
            ShortcutKeys = Keys.Control | Keys.U
        };
        _menuYaziTipiSec = new ToolStripMenuItem("Yazı Tipi ve Boyutu Seç...", null, (_, _) => YaziTipiDialogAc());
        _menuYaziRengiSec = new ToolStripMenuItem("Metin Rengi Seç...", null, (_, _) => YaziRengiDialogAc());
        _menuVurguRengiSec = new ToolStripMenuItem("Vurgu (Arka Plan) Rengi Seç...", null, (_, _) => VurguRengiDialogAc());
        _menuMaddeIsareti = new ToolStripMenuItem("Madde İşaretli Liste Aç/Kapat", null, (_, _) => MaddeIsaretiDegistir());
        _menuBicimTemizle = new ToolStripMenuItem("Biçimlendirmeyi Sıfırla", null, (_, _) => BicimlendirmeyiSifirla());

        _menuBicim.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuKalin,
            _menuItalik,
            _menuAltiCizili,
            new ToolStripSeparator(),
            _menuYaziTipiSec,
            _menuYaziRengiSec,
            _menuVurguRengiSec,
            new ToolStripSeparator(),
            _menuMaddeIsareti,
            _menuBicimTemizle
        });

        _menuAyarlar = new ToolStripMenuItem("⚙️ &Ayarlar ve Yardım");
        _menuOtomatikKaydet = new ToolStripMenuItem("Her İşlemden Sonra Otomatik Kaydet (JSON)")
        {
            Checked = true,
            CheckOnClick = true
        };
        _menuOtomatikKaydet.CheckedChanged += (_, _) => OtomatikKaydetDurumuDegisti();

        _menuHakkinda = new ToolStripMenuItem("ℹ️ Uygulama ve Ödev Bilgisi", null, (_, _) => HakkindaMesajiGoster());
        _menuAyarlar.DropDownItems.AddRange(new ToolStripItem[]
        {
            _menuOtomatikKaydet,
            new ToolStripSeparator(),
            _menuHakkinda
        });

        _menuStrip.Items.AddRange(new ToolStripItem[] { _menuDosya, _menuBicim, _menuAyarlar });
    }

    private void OlusturHeaderPanel()
    {
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(16, 10, 16, 10)
        };

        _lblUygulamaBaslik = new Label
        {
            Text = "📝 YMH219 — Kalıcı Not Defteri Uygulaması",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(16, 8)
        };

        _lblUygulamaAltBaslik = new Label
        {
            Text = "System.IO (StreamReader/StreamWriter) • JSON & XML Serileştirme • RichTextBox • Kategori & Etiketler",
            Font = new Font("Segoe UI", 8.25F, FontStyle.Regular),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(18, 41)
        };

        var sagKontrolLayout = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 7, 0, 0)
        };

        _lblIstatistikRozet = new Label
        {
            Text = "📚 4 Not | ★ 2 Favori",
            Font = new Font("Segoe UI Semibold", 9F),
            ForeColor = Color.FromArgb(224, 242, 254),
            BackColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(4, 3, 6, 3)
        };

        _lblOtomatikKayitRozet = new Label
        {
            Text = "🟢 Otomatik Kayıt: AÇIK",
            Font = new Font("Segoe UI Semibold", 9F),
            ForeColor = Color.FromArgb(220, 252, 231),
            BackColor = Color.FromArgb(22, 101, 52),
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(4, 3, 8, 3),
            Cursor = Cursors.Hand
        };
        _lblOtomatikKayitRozet.Click += (_, _) => _menuOtomatikKaydet.Checked = !_menuOtomatikKaydet.Checked;

        _btnHizliJsonKaydet = new Button
        {
            Text = "💾 JSON Kaydet",
            Font = new Font("Segoe UI Semibold", 9F),
            Size = new Size(118, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Margin = new Padding(4, 0, 4, 0)
        };
        _btnHizliJsonKaydet.FlatAppearance.BorderSize = 0;
        _btnHizliJsonKaydet.Click += (_, _) => ManuelJsonKaydet();

        _btnHizliJsonYukle = new Button
        {
            Text = "📂 Dosya Yükle",
            Font = new Font("Segoe UI Semibold", 9F),
            Size = new Size(118, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(71, 85, 105),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Margin = new Padding(4, 0, 0, 0)
        };
        _btnHizliJsonYukle.FlatAppearance.BorderSize = 0;
        _btnHizliJsonYukle.Click += (_, _) => JsonYukleDialog();

        sagKontrolLayout.Controls.Add(_lblIstatistikRozet);
        sagKontrolLayout.Controls.Add(_lblOtomatikKayitRozet);
        sagKontrolLayout.Controls.Add(_btnHizliJsonKaydet);
        sagKontrolLayout.Controls.Add(_btnHizliJsonYukle);

        _headerPanel.Controls.Add(sagKontrolLayout);
        _headerPanel.Controls.Add(_lblUygulamaBaslik);
        _headerPanel.Controls.Add(_lblUygulamaAltBaslik);
    }

    private void OlusturStatusStrip()
    {
        _statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(226, 232, 240),
            SizingGrip = true
        };

        _lblDurumMesaji = new ToolStripStatusLabel
        {
            Text = "✅ Hazır — Notlar otomatik olarak JSON dosyasından yüklendi.",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 9F)
        };

        _lblDosyaYoluDurum = new ToolStripStatusLabel
        {
            Text = "📄 Veri Dosyası: Data/notlar.json",
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = new Font("Consolas", 8.75F)
        };

        _statusStrip.Items.AddRange(new ToolStripItem[] { _lblDurumMesaji, _lblDosyaYoluDurum });
    }

    private void OlusturAnaSplitContainer()
    {
        _splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 415,
            SplitterWidth = 8,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(10)
        };

        OlusturSolListePaneli(_splitContainer.Panel1);
        OlusturSagEditorPaneli(_splitContainer.Panel2);
    }

    private void OlusturSolListePaneli(SplitterPanel solPanel)
    {
        solPanel.BackColor = Color.White;
        solPanel.Padding = new Padding(12);

        var solTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.White
        };
        solTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        solTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));  // Başlık
        solTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));  // Arama çubuğu
        solTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));  // Kategori, sıralama ve favori filtresi
        solTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // ListBox
        solTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));  // Liste sayaç bilgisi

        var lblSolBaslik = new Label
        {
            Text = "🗂️ Kayıtlı Notlar ve Arama / Filtreleme",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Arama kutusu satırı
        var aramaTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 2, 0, 4)
        };
        aramaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        aramaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));

        _txtArama = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "🔍 Başlık, içerik veya #etiket ara (Ctrl+F)...",
            Font = new Font("Segoe UI", 9.75F)
        };
        _txtArama.TextChanged += (_, _) => NotListesiniYenile();

        _btnAramaTemizle = new Button
        {
            Text = "✕",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(100, 116, 139),
            Margin = new Padding(4, 0, 0, 1),
            Cursor = Cursors.Hand
        };
        _btnAramaTemizle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnAramaTemizle.Click += (_, _) =>
        {
            _txtArama.Clear();
            _cmbFiltreKategori.SelectedIndex = 0;
            _chkSadeceFavoriler.Checked = false;
        };

        aramaTablo.Controls.Add(_txtArama, 0, 0);
        aramaTablo.Controls.Add(_btnAramaTemizle, 1, 0);

        // Filtre ve sıralama satırı
        var filtreTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 4)
        };
        filtreTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        filtreTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        filtreTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        filtreTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

        _cmbFiltreKategori = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            Margin = new Padding(0, 2, 4, 2)
        };
        _cmbFiltreKategori.Items.Add("Tüm Kategoriler");
        _cmbFiltreKategori.Items.AddRange(NotKategorileri.VarsayilanKategoriler);
        _cmbFiltreKategori.SelectedIndex = 0;
        _cmbFiltreKategori.SelectedIndexChanged += (_, _) => NotListesiniYenile();

        _cmbSiralama = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            Margin = new Padding(4, 2, 0, 2)
        };
        _cmbSiralama.Items.AddRange(NotKategorileri.SiralamaSecenekleri);
        _cmbSiralama.SelectedIndex = 0;
        _cmbSiralama.SelectedIndexChanged += (_, _) => NotListesiniYenile();

        _chkSadeceFavoriler = new CheckBox
        {
            Text = "★ Yalnızca Favori Notları Göster",
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(180, 83, 9),
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        _chkSadeceFavoriler.CheckedChanged += (_, _) => NotListesiniYenile();

        filtreTablo.Controls.Add(_cmbFiltreKategori, 0, 0);
        filtreTablo.Controls.Add(_cmbSiralama, 1, 0);
        filtreTablo.Controls.Add(_chkSadeceFavoriler, 0, 1);
        filtreTablo.SetColumnSpan(_chkSadeceFavoriler, 2);

        // Notlar ListBox (OwnerDrawFixed ile zengin kart görünümü)
        _lstNotlar = new ListBox
        {
            Dock = DockStyle.Fill,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 76,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(248, 250, 252),
            IntegralHeight = false
        };
        _lstNotlar.DrawItem += LstNotlar_DrawItem;
        _lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

        _lblListeSayac = new Label
        {
            Text = "Gösterilen: 0 / 0 not",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        solTablo.Controls.Add(lblSolBaslik, 0, 0);
        solTablo.Controls.Add(aramaTablo, 0, 1);
        solTablo.Controls.Add(filtreTablo, 0, 2);
        solTablo.Controls.Add(_lstNotlar, 0, 3);
        solTablo.Controls.Add(_lblListeSayac, 0, 4);

        solPanel.Controls.Add(solTablo);
    }

    private void OlusturSagEditorPaneli(SplitterPanel sagPanel)
    {
        sagPanel.BackColor = Color.White;
        sagPanel.Padding = new Padding(14);

        var sagTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Color.White
        };
        sagTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));  // Bölüm başlığı
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));  // Başlık, Kategori, Etiketler, Favori
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));  // RichTextBox biçimlendirme çubuğu
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // RichTextBox içerik alanı
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // Oluşturma / düzenleme tarihi
        sagTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));  // Ekle / Güncelle / Sil / Dışa Aktar butonları

        var lblSagBaslik = new Label
        {
            Text = "✏️ Not İçeriği ve Zengin Metin Düzenleyici",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Üst form alanları (Başlık, Kategori, Etiketler, Favori)
        var metaTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            Margin = new Padding(0, 2, 0, 4)
        };
        metaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
        metaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        metaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
        metaTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        metaTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        metaTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

        var lblBaslik = new Label
        {
            Text = "Başlık:",
            Font = new Font("Segoe UI Semibold", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _txtBaslik = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10.5F),
            PlaceholderText = "Not başlığını girin...",
            Margin = new Padding(0, 7, 10, 7)
        };

        var lblKategori = new Label
        {
            Text = "Kategori:",
            Font = new Font("Segoe UI Semibold", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _cmbKategori = new ComboBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.75F),
            Margin = new Padding(0, 7, 0, 7)
        };
        _cmbKategori.Items.AddRange(NotKategorileri.VarsayilanKategoriler);
        _cmbKategori.SelectedIndex = 0;

        var lblEtiket = new Label
        {
            Text = "Etiketler:",
            Font = new Font("Segoe UI Semibold", 9.5F),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _txtEtiketler = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            PlaceholderText = "Virgülle ayırın: ymh219, json, odev",
            Margin = new Padding(0, 7, 10, 7)
        };

        _chkFavori = new CheckBox
        {
            Text = "★ Favori (Üste Sabitle)",
            Font = new Font("Segoe UI Semibold", 9.25F),
            ForeColor = Color.FromArgb(180, 83, 9),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        metaTablo.Controls.Add(lblBaslik, 0, 0);
        metaTablo.Controls.Add(_txtBaslik, 1, 0);
        metaTablo.Controls.Add(lblKategori, 2, 0);
        metaTablo.Controls.Add(_cmbKategori, 3, 0);

        metaTablo.Controls.Add(lblEtiket, 0, 1);
        metaTablo.Controls.Add(_txtEtiketler, 1, 1);
        metaTablo.Controls.Add(_chkFavori, 2, 1);
        metaTablo.SetColumnSpan(_chkFavori, 2);

        // Zengin Metin Biçimlendirme Çubuğu
        _pnlRichToolbar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(6, 4, 6, 4),
            Margin = new Padding(0, 2, 0, 4)
        };

        var formatFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _btnBold = OlusturFormatButonu("B", new Font("Segoe UI", 9.5F, FontStyle.Bold), 34, "Kalın (Ctrl+B)");
        _btnBold.Click += (_, _) => YaziStiliDegistir(FontStyle.Bold);

        _btnItalic = OlusturFormatButonu("I", new Font("Georgia", 9.5F, FontStyle.Italic), 34, "İtalik (Ctrl+I)");
        _btnItalic.Click += (_, _) => YaziStiliDegistir(FontStyle.Italic);

        _btnUnderline = OlusturFormatButonu("U", new Font("Segoe UI", 9.5F, FontStyle.Underline), 34, "Altı Çizili (Ctrl+U)");
        _btnUnderline.Click += (_, _) => YaziStiliDegistir(FontStyle.Underline);

        _btnFontBuyut = OlusturFormatButonu("A+", new Font("Segoe UI Semibold", 9F), 40, "Yazı Boyutunu Büyüt");
        _btnFontBuyut.Click += (_, _) => YaziBoyutuDegistir(1.5f);

        _btnFontKucult = OlusturFormatButonu("A-", new Font("Segoe UI Semibold", 9F), 40, "Yazı Boyutunu Küçült");
        _btnFontKucult.Click += (_, _) => YaziBoyutuDegistir(-1.5f);

        _btnYaziRengi = OlusturFormatButonu("🎨 Renk", new Font("Segoe UI", 8.75F), 68, "Seçili Metin Rengi");
        _btnYaziRengi.Click += (_, _) => YaziRengiDialogAc();

        _btnVurguRengi = OlusturFormatButonu("🖍️ Vurgu", new Font("Segoe UI", 8.75F), 74, "Seçili Metin Vurgu Rengi");
        _btnVurguRengi.Click += (_, _) => VurguRengiDialogAc();

        _btnListe = OlusturFormatButonu("• Liste", new Font("Segoe UI", 8.75F), 64, "Madde İşaretli Liste");
        _btnListe.Click += (_, _) => MaddeIsaretiDegistir();

        _btnBicimSifirla = OlusturFormatButonu("🧹 Sadeleştir", new Font("Segoe UI", 8.75F), 92, "Biçimlendirmeyi Sıfırla");
        _btnBicimSifirla.Click += (_, _) => BicimlendirmeyiSifirla();

        formatFlow.Controls.AddRange(new Control[]
        {
            _btnBold, _btnItalic, _btnUnderline,
            _btnFontBuyut, _btnFontKucult,
            _btnYaziRengi, _btnVurguRengi,
            _btnListe, _btnBicimSifirla
        });

        _lblKelimeSayaci = new Label
        {
            Text = "0 kelime | 0 karakter",
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = 175,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI Semibold", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        _pnlRichToolbar.Controls.Add(_lblKelimeSayaci);
        _pnlRichToolbar.Controls.Add(formatFlow);

        // RichTextBox İçerik Alanı
        _rtbIcerik = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.75F),
            BackColor = Color.FromArgb(252, 253, 255),
            ForeColor = Color.FromArgb(15, 23, 42),
            BorderStyle = BorderStyle.FixedSingle,
            AcceptsTab = true,
            DetectUrls = true,
            HideSelection = false
        };
        _rtbIcerik.TextChanged += (_, _) => KelimeSayaciniGuncelle();

        // Tarih bilgisi satırı
        _lblTarihBilgisi = new Label
        {
            Text = "🕒 Oluşturma Tarihi: -   |   🔄 Son Düzenleme Tarihi: -",
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(100, 116, 139),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Alt işlem butonları satırı
        var butonTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            Margin = new Padding(0, 4, 0, 0)
        };
        butonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        butonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        butonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        butonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        butonTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));

        _btnYeniEkle = OlusturAksiyonButonu("➕ Yeni Not Ekle", Color.FromArgb(22, 163, 74));
        _btnYeniEkle.Click += (_, _) => YeniNotEkleKomutu();

        _btnGuncelle = OlusturAksiyonButonu("💾 Notu Güncelle", Color.FromArgb(37, 99, 235));
        _btnGuncelle.Click += (_, _) => SeciliNotuGuncelleKomutu();

        _btnSil = OlusturAksiyonButonu("🗑️ Notu Sil", Color.FromArgb(220, 38, 38));
        _btnSil.Click += (_, _) => SeciliNotuSilKomutu();

        _btnTxtAktar = OlusturAksiyonButonu("📄 .TXT Dışa Aktar", Color.FromArgb(124, 58, 237));
        _btnTxtAktar.Click += (_, _) => SeciliNotuTxtDisaAktar();

        _btnFormuTemizle = OlusturAksiyonButonu("🧹 Yeni / Temizle", Color.FromArgb(100, 116, 139));
        _btnFormuTemizle.Click += (_, _) => FormuYeniNotIcinTemizle();

        butonTablo.Controls.Add(_btnYeniEkle, 0, 0);
        butonTablo.Controls.Add(_btnGuncelle, 1, 0);
        butonTablo.Controls.Add(_btnSil, 2, 0);
        butonTablo.Controls.Add(_btnTxtAktar, 3, 0);
        butonTablo.Controls.Add(_btnFormuTemizle, 4, 0);

        sagTablo.Controls.Add(lblSagBaslik, 0, 0);
        sagTablo.Controls.Add(metaTablo, 0, 1);
        sagTablo.Controls.Add(_pnlRichToolbar, 0, 2);
        sagTablo.Controls.Add(_rtbIcerik, 0, 3);
        sagTablo.Controls.Add(_lblTarihBilgisi, 0, 4);
        sagTablo.Controls.Add(butonTablo, 0, 5);

        sagPanel.Controls.Add(sagTablo);
    }

    private static Button OlusturFormatButonu(string metin, Font font, int genislik, string ipucu)
    {
        var btn = new Button
        {
            Text = metin,
            Font = font,
            Size = new Size(genislik, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(2, 0, 2, 0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        var tip = new ToolTip();
        tip.SetToolTip(btn, ipucu);
        return btn;
    }

    private static Button OlusturAksiyonButonu(string metin, Color arkaPlan)
    {
        var btn = new Button
        {
            Text = metin,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 9.25F),
            FlatStyle = FlatStyle.Flat,
            BackColor = arkaPlan,
            ForeColor = Color.White,
            Margin = new Padding(3, 2, 3, 2),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
