using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp;

public partial class MainForm : Form
{
    private readonly NotDeposuServisi _depoServisi;
    private readonly bool _otomatikEkranGoruntusuModu;
    private Guid? _seciliNotId;
    private bool _listeYukleniyor;

    public MainForm(bool otomatikEkranGoruntusuModu = false)
    {
        _otomatikEkranGoruntusuModu = otomatikEkranGoruntusuModu;
        _depoServisi = new NotDeposuServisi();

        InitializeComponent();

        KeyDown += MainForm_KeyDown;
        Shown += MainForm_Shown;
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        _splitContainer.SplitterDistance = 430;
        var yuklemeSonucu = _depoServisi.VarsayilanDosyadanYukle();
        DurumGuncelle(yuklemeSonucu.Mesaj, !yuklemeSonucu.Basarili);
        NotListesiniYenile();

        if (_lstNotlar.Items.Count > 0)
        {
            _lstNotlar.SelectedIndex = 0;
        }

        if (_otomatikEkranGoruntusuModu)
        {
            OtomatikEkranGoruntuleriniUret();
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.F)
        {
            _txtArama.Focus();
            _txtArama.SelectAll();
            e.SuppressKeyPress = true;
        }
    }

    /// <summary>
    /// Arama, kategori, favori ve sıralama filtrelerine göre ListBox içeriğini günceller.
    /// </summary>
    private void NotListesiniYenile(Guid? secilecekId = null)
    {
        _listeYukleniyor = true;
        try
        {
            Guid? hedefId = secilecekId ?? _seciliNotId;
            string? seciliKategori = _cmbFiltreKategori.SelectedItem?.ToString();
            var filtrelenmis = _depoServisi.Filtrele(
                aramaMetni: _txtArama.Text,
                kategori: seciliKategori,
                sadeceFavoriler: _chkSadeceFavoriler.Checked,
                siralamaIndeksi: _cmbSiralama.SelectedIndex);

            _lstNotlar.BeginUpdate();
            _lstNotlar.Items.Clear();
            foreach (var not in filtrelenmis)
            {
                _lstNotlar.Items.Add(not);
            }
            _lstNotlar.EndUpdate();

            int toplam = _depoServisi.TumNotlar.Count;
            int favoriSayisi = _depoServisi.TumNotlar.Count(n => n.Favori);
            _lblIstatistikRozet.Text = $"📚 {toplam} Not | ★ {favoriSayisi} Favori";
            _lblListeSayac.Text = $"Gösterilen: {filtrelenmis.Count} / {toplam} kayıtlı not";
            _lblDosyaYoluDurum.Text = $"📄 Veri Dosyası: {Path.GetFileName(_depoServisi.VarsayilanDosyaYolu)}";

            if (hedefId.HasValue)
            {
                int index = filtrelenmis.FindIndex(n => n.Id == hedefId.Value);
                if (index >= 0)
                {
                    _lstNotlar.SelectedIndex = index;
                }
            }
        }
        finally
        {
            _listeYukleniyor = false;
        }
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_listeYukleniyor)
        {
            return;
        }

        if (_lstNotlar.SelectedItem is Not seciliNot)
        {
            NotuFormaYukle(seciliNot);
        }
    }

    private void NotuFormaYukle(Not not)
    {
        _seciliNotId = not.Id;
        _txtBaslik.Text = not.Baslik;
        _cmbKategori.Text = not.Kategori;
        _txtEtiketler.Text = string.Join(", ", not.Etiketler);
        _chkFavori.Checked = not.Favori;

        if (!string.IsNullOrWhiteSpace(not.ZenginIcerikRtf) && not.ZenginIcerikRtf.TrimStart().StartsWith("{\\rtf", StringComparison.Ordinal))
        {
            try
            {
                _rtbIcerik.Rtf = not.ZenginIcerikRtf;
            }
            catch
            {
                _rtbIcerik.Text = not.Icerik;
            }
        }
        else
        {
            _rtbIcerik.Text = not.Icerik;
        }

        _lblTarihBilgisi.Text =
            $"🕒 Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}   |   " +
            $"🔄 Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}   |   " +
            $"🏷️ {not.EtiketMetni}";

        KelimeSayaciniGuncelle();
    }

    private void FormuYeniNotIcinTemizle()
    {
        _listeYukleniyor = true;
        _lstNotlar.ClearSelected();
        _listeYukleniyor = false;

        _seciliNotId = null;
        _txtBaslik.Clear();
        _cmbKategori.SelectedIndex = 0;
        _txtEtiketler.Clear();
        _chkFavori.Checked = false;
        _rtbIcerik.Clear();
        _rtbIcerik.Font = new Font("Segoe UI", 10.75F, FontStyle.Regular);
        _rtbIcerik.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTarihBilgisi.Text = "🆕 Yeni not oluşturuluyor — Başlık ve içerik girip 'Yeni Not Ekle' butonuna basın.";
        _txtBaslik.Focus();
        DurumGuncelle("Yeni not girişi için form temizlendi.");
    }

    private void YeniNotEkleKomutu()
    {
        if (!FormGirdileriniDogrula(out string baslik, out string icerik, out string kategori, out List<string> etiketler))
        {
            return;
        }

        var (sonuc, eklenen) = _depoServisi.NotEkle(
            baslik: baslik,
            icerik: icerik,
            kategori: kategori,
            etiketler: etiketler,
            favori: _chkFavori.Checked,
            zenginIcerikRtf: _rtbIcerik.Rtf);

        _seciliNotId = eklenen.Id;
        NotListesiniYenile(eklenen.Id);
        NotuFormaYukle(eklenen);
        DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
    }

    private void SeciliNotuGuncelleKomutu()
    {
        if (!_seciliNotId.HasValue)
        {
            YeniNotEkleKomutu();
            return;
        }

        if (!FormGirdileriniDogrula(out string baslik, out string icerik, out string kategori, out List<string> etiketler))
        {
            return;
        }

        var sonuc = _depoServisi.NotGuncelle(
            id: _seciliNotId.Value,
            yeniBaslik: baslik,
            yeniIcerik: icerik,
            yeniKategori: kategori,
            yeniEtiketler: etiketler,
            favori: _chkFavori.Checked,
            zenginIcerikRtf: _rtbIcerik.Rtf);

        NotListesiniYenile(_seciliNotId.Value);
        if (_lstNotlar.SelectedItem is Not guncelNot)
        {
            NotuFormaYukle(guncelNot);
        }

        DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
    }

    private void KaydetVeyaGuncelleKomutu()
    {
        if (_seciliNotId.HasValue)
        {
            SeciliNotuGuncelleKomutu();
        }
        else if (!string.IsNullOrWhiteSpace(_txtBaslik.Text) || !string.IsNullOrWhiteSpace(_rtbIcerik.Text))
        {
            YeniNotEkleKomutu();
        }
        else
        {
            ManuelJsonKaydet();
        }
    }

    private void SeciliNotuSilKomutu()
    {
        if (!_seciliNotId.HasValue || _lstNotlar.SelectedItem is not Not seciliNot)
        {
            MessageBox.Show(
                "Lütfen silmek istediğiniz notu soldaki listeden seçin.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"'{seciliNot.Baslik}' başlıklı notu kalıcı olarak silmek istediğinize emin misiniz?",
            "Not Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        var sonuc = _depoServisi.NotSil(seciliNot.Id);
        _seciliNotId = null;
        NotListesiniYenile();

        if (_lstNotlar.Items.Count > 0)
        {
            _lstNotlar.SelectedIndex = 0;
        }
        else
        {
            FormuYeniNotIcinTemizle();
        }

        DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
    }

    private bool FormGirdileriniDogrula(out string baslik, out string icerik, out string kategori, out List<string> etiketler)
    {
        baslik = _txtBaslik.Text.Trim();
        icerik = _rtbIcerik.Text;
        kategori = string.IsNullOrWhiteSpace(_cmbKategori.Text) ? "Genel" : _cmbKategori.Text.Trim();
        etiketler = _txtEtiketler.Text
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(e => e.Trim().TrimStart('#'))
            .Where(e => !string.IsNullOrEmpty(e))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show(
                "Not başlığı boş bırakılamaz. Lütfen anlamlı bir başlık girin.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _txtBaslik.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(icerik))
        {
            MessageBox.Show(
                "Not içeriği boş bırakılamaz. Lütfen not metnini yazın.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _rtbIcerik.Focus();
            return false;
        }

        return true;
    }

    private void ManuelJsonKaydet()
    {
        var sonuc = _depoServisi.JsonOlarakKaydet();
        DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
        if (!sonuc.Basarili)
        {
            MessageBox.Show(sonuc.Mesaj, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FarkliJsonKaydetDialog()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Notları JSON Dosyası Olarak Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json|Tüm Dosyalar (*.*)|*.*",
            FileName = $"notlar_yedek_{DateTime.Now:yyyyMMdd}.json"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var sonuc = _depoServisi.JsonOlarakKaydet(dialog.FileName);
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
        }
    }

    private void JsonYukleDialog()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "JSON Dosyasından Notları Yükle",
            Filter = "JSON Dosyası (*.json)|*.json|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var sonuc = _depoServisi.JsonDosyasindanYukle(dialog.FileName);
            NotListesiniYenile();
            if (_lstNotlar.Items.Count > 0)
            {
                _lstNotlar.SelectedIndex = 0;
            }
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);

            if (!sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Dosya Yükleme ve Kurtarma Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void XmlKaydetDialog()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Notları XML Dosyası Olarak Dışa Aktar",
            Filter = "XML Dosyası (*.xml)|*.xml",
            FileName = $"notlar_{DateTime.Now:yyyyMMdd}.xml"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var sonuc = _depoServisi.XmlOlarakKaydet(dialog.FileName);
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
        }
    }

    private void XmlYukleDialog()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "XML Dosyasından Notları Yükle",
            Filter = "XML Dosyası (*.xml)|*.xml"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var sonuc = _depoServisi.XmlDosyasindanYukle(dialog.FileName);
            NotListesiniYenile();
            if (_lstNotlar.Items.Count > 0)
            {
                _lstNotlar.SelectedIndex = 0;
            }
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);

            if (!sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "XML Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void SeciliNotuTxtDisaAktar()
    {
        if (_lstNotlar.SelectedItem is not Not seciliNot)
        {
            MessageBox.Show(
                "Düz metin (.txt) olarak dışa aktarmak için önce listeden bir not seçin.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        string guvenliDosyaAdi = string.Join("_", seciliNot.Baslik.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        using var dialog = new SaveFileDialog
        {
            Title = "Seçili Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"{guvenliDosyaAdi}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var sonuc = _depoServisi.NotuTxtOlarakDisaAktar(seciliNot, dialog.FileName);
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);

            if (sonuc.Basarili)
            {
                MessageBox.Show(
                    $"Not başarıyla düz metin (.txt) olarak dışa aktarıldı:\n\n{dialog.FileName}",
                    "Dışa Aktarma Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }

    private void TxtDosyasindanNotIceAktarDialog()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Düz Metin (.txt) Dosyasını Yeni Not Olarak İçe Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            var (sonuc, eklenen) = _depoServisi.TxtDosyasindanNotIceAktar(dialog.FileName);
            if (eklenen != null)
            {
                NotListesiniYenile(eklenen.Id);
                NotuFormaYukle(eklenen);
            }
            DurumGuncelle(sonuc.Mesaj, !sonuc.Basarili);
        }
    }

    /// <summary>
    /// Ödev föyündeki "bozuk/eksik dosya durumlarında hata yönetimi" gereksinimini doğrulamak için
    /// geçici bir bozuk JSON dosyası üretip yükleme servisinin hata yakalama ve yedekleme davranışını test eder.
    /// </summary>
    private void BozukDosyaHataYonetimiTesti()
    {
        string testBozukDosya = Path.Combine(Path.GetDirectoryName(_depoServisi.VarsayilanDosyaYolu)!, "bozuk_test_notlar.json");
        File.WriteAllText(testBozukDosya, "{ \"Baslik\": \"Bozuk JSON Verisi\", [GEÇERSİZ_SÖZDİZİMİ ");

        string anaDosya = _depoServisi.VarsayilanDosyaYolu;
        var sonuc = _depoServisi.JsonDosyasindanYukle(testBozukDosya);
        _depoServisi.JsonDosyasindanYukle(anaDosya);

        DurumGuncelle(sonuc.Mesaj, true);
        MessageBox.Show(
            $"Bozuk Dosya Hata Yönetimi Simülasyonu Sonucu:\n\n{sonuc.Mesaj}",
            "Hata Yönetimi Doğrulaması (JsonException Recovery)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void OtomatikKaydetDurumuDegisti()
    {
        _depoServisi.OtomatikKaydetAcik = _menuOtomatikKaydet.Checked;
        if (_depoServisi.OtomatikKaydetAcik)
        {
            _lblOtomatikKayitRozet.Text = "🟢 Otomatik Kayıt: AÇIK";
            _lblOtomatikKayitRozet.BackColor = Color.FromArgb(22, 101, 52);
            _lblOtomatikKayitRozet.ForeColor = Color.FromArgb(220, 252, 231);
            _depoServisi.JsonOlarakKaydet();
            DurumGuncelle("Otomatik kaydetme etkinleştirildi ve mevcut notlar JSON dosyasına kaydedildi.");
        }
        else
        {
            _lblOtomatikKayitRozet.Text = "🟠 Otomatik Kayıt: KAPALI";
            _lblOtomatikKayitRozet.BackColor = Color.FromArgb(154, 52, 18);
            _lblOtomatikKayitRozet.ForeColor = Color.FromArgb(255, 237, 213);
            DurumGuncelle("Otomatik kaydetme devre dışı bırakıldı. Değişiklikleri Ctrl+S ile manuel kaydedebilirsiniz.");
        }
    }

    // Zengin Metin (RichTextBox) Biçimlendirme İşlemleri
    private void YaziStiliDegistir(FontStyle stil)
    {
        Font mevcutFont = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font;
        FontStyle yeniStil = mevcutFont.Style ^ stil;
        _rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, mevcutFont.Size, yeniStil);
        _rtbIcerik.Focus();
    }

    private void YaziBoyutuDegistir(float delta)
    {
        Font mevcutFont = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font;
        float yeniBoyut = Math.Clamp(mevcutFont.Size + delta, 8f, 28f);
        _rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, yeniBoyut, mevcutFont.Style);
        _rtbIcerik.Focus();
    }

    private void YaziTipiDialogAc()
    {
        using var dialog = new FontDialog
        {
            Font = _rtbIcerik.SelectionFont ?? _rtbIcerik.Font
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _rtbIcerik.SelectionFont = dialog.Font;
        }
    }

    private void YaziRengiDialogAc()
    {
        using var dialog = new ColorDialog
        {
            Color = _rtbIcerik.SelectionColor
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _rtbIcerik.SelectionColor = dialog.Color;
        }
    }

    private void VurguRengiDialogAc()
    {
        using var dialog = new ColorDialog
        {
            Color = _rtbIcerik.SelectionBackColor
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _rtbIcerik.SelectionBackColor = dialog.Color;
        }
    }

    private void MaddeIsaretiDegistir()
    {
        _rtbIcerik.SelectionBullet = !_rtbIcerik.SelectionBullet;
        _rtbIcerik.Focus();
    }

    private void BicimlendirmeyiSifirla()
    {
        string duzMetin = _rtbIcerik.Text;
        _rtbIcerik.Clear();
        _rtbIcerik.Font = new Font("Segoe UI", 10.75F, FontStyle.Regular);
        _rtbIcerik.ForeColor = Color.FromArgb(15, 23, 42);
        _rtbIcerik.Text = duzMetin;
    }

    private void KelimeSayaciniGuncelle()
    {
        string metin = _rtbIcerik.Text;
        int kelime = string.IsNullOrWhiteSpace(metin)
            ? 0
            : metin.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        _lblKelimeSayaci.Text = $"{kelime} kelime | {metin.Length} karakter";
    }

    private void DurumGuncelle(string mesaj, bool uyariMi = false)
    {
        _lblDurumMesaji.Text = $"{(uyariMi ? "⚠️" : "✅")} [{DateTime.Now:HH:mm:ss}] {mesaj}";
        _lblDurumMesaji.ForeColor = uyariMi ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 41, 59);
    }

    private void HakkindaMesajiGoster()
    {
        MessageBox.Show(
            "YMH219 — Nesne Tabanlı Programlama Ek Uygulama Ödevi\n" +
            "Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)\n\n" +
            "• Öğrenci: Fatih Mehmet Albayrak (250542001)\n" +
            "• Depo Adı: YMH219-NotepadApp\n" +
            "• Özellikler: JSON & XML Serileştirme, StreamReader/StreamWriter ile .TXT İçe/Dışa Aktarma, " +
            "Otomatik Kaydetme, Kategori & Etiketleme, Arama/Filtreleme, RichTextBox Zengin Metin Biçimlendirme",
            "Uygulama Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    /// <summary>
    /// ListBox içindeki her bir Not nesnesini kategori rozeti, başlık, içerik özeti ve tarih ile çizer.
    /// </summary>
    private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _lstNotlar.Items.Count)
        {
            return;
        }

        if (_lstNotlar.Items[e.Index] is not Not not)
        {
            return;
        }

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle disAlan = e.Bounds;
        using (var zeminFirca = new SolidBrush(Color.FromArgb(248, 250, 252)))
        {
            g.FillRectangle(zeminFirca, disAlan);
        }

        Rectangle kart = new Rectangle(disAlan.X + 4, disAlan.Y + 3, disAlan.Width - 8, disAlan.Height - 6);
        Color kartArkaPlan = secili ? Color.FromArgb(219, 234, 254) : Color.White;
        Color kenarlikRengi = secili ? Color.FromArgb(37, 99, 235) : Color.FromArgb(226, 232, 240);

        using (var kartFirca = new SolidBrush(kartArkaPlan))
        using (var kenarlikKalem = new Pen(kenarlikRengi, secili ? 1.8f : 1f))
        {
            g.FillRectangle(kartFirca, kart);
            g.DrawRectangle(kenarlikKalem, kart);
        }

        // Sol kategori vurgu şeridi
        Color kategoriRenk = KategoriRengiGetir(not.Kategori);
        using (var seritFirca = new SolidBrush(kategoriRenk))
        {
            g.FillRectangle(seritFirca, new Rectangle(kart.X, kart.Y, 5, kart.Height));
        }

        // Kategori etiketi
        string kategoriMetin = not.Kategori.ToUpperInvariant();
        using var kategoriFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        SizeF katBoyut = g.MeasureString(kategoriMetin, kategoriFont);
        Rectangle katKutusu = new Rectangle(kart.X + 12, kart.Y + 7, (int)katBoyut.Width + 10, 18);
        using (var katArkaFirca = new SolidBrush(Color.FromArgb(30, kategoriRenk)))
        using (var katYaziFirca = new SolidBrush(kategoriRenk))
        {
            g.FillRectangle(katArkaFirca, katKutusu);
            g.DrawString(kategoriMetin, kategoriFont, katYaziFirca, katKutusu.X + 5, katKutusu.Y + 2);
        }

        // Tarih ve Favori Yıldızı (sağ üst)
        string tarihMetin = $"{(not.Favori ? "★ " : "")}{not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        using var tarihFont = new Font("Segoe UI Semibold", 8F);
        SizeF tarihBoyut = g.MeasureString(tarihMetin, tarihFont);
        using (var tarihFirca = new SolidBrush(not.Favori ? Color.FromArgb(180, 83, 9) : Color.FromArgb(100, 116, 139)))
        {
            g.DrawString(tarihMetin, tarihFont, tarihFirca, kart.Right - tarihBoyut.Width - 8, kart.Y + 7);
        }

        // Not Başlığı
        using var baslikFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        Rectangle baslikAlan = new Rectangle(kart.X + 12, kart.Y + 28, kart.Width - 20, 20);
        TextRenderer.DrawText(
            g,
            not.Baslik,
            baslikFont,
            baslikAlan,
            Color.FromArgb(15, 23, 42),
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

        // İçerik önizleme ve etiketler
        string tekSatirOzet = not.Icerik.Replace("\r", " ").Replace("\n", " ").Trim();
        if (not.Etiketler.Count > 0)
        {
            tekSatirOzet = $"{not.EtiketMetni}  •  {tekSatirOzet}";
        }
        using var ozetFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        Rectangle ozetAlan = new Rectangle(kart.X + 12, kart.Y + 48, kart.Width - 20, 18);
        TextRenderer.DrawText(
            g,
            tekSatirOzet,
            ozetFont,
            ozetAlan,
            Color.FromArgb(100, 116, 139),
            TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }

    private static Color KategoriRengiGetir(string kategori) => kategori switch
    {
        "Ders Notu" => Color.FromArgb(37, 99, 235),
        "Proje / İş" => Color.FromArgb(124, 58, 237),
        "Kişisel" => Color.FromArgb(13, 148, 136),
        "Önemli" => Color.FromArgb(220, 38, 38),
        "Yapılacaklar" => Color.FromArgb(217, 119, 6),
        _ => Color.FromArgb(71, 85, 105)
    };

    /// <summary>
    /// README.md için gerçek çalışan formun en az 2 farklı durumunun ekran görüntüsünü üretir.
    /// </summary>
    private void OtomatikEkranGoruntuleriniUret()
    {
        try
        {
            string projeKoku = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string goruntuKlasoru = Path.Combine(projeKoku, "screenshots");
            Directory.CreateDirectory(goruntuKlasoru);

            // 1. Ekran Görüntüsü: Ana ekran, zengin metin biçimlendirme ve seçili ders notu
            if (_lstNotlar.Items.Count > 0)
            {
                _lstNotlar.SelectedIndex = 0;
            }
            _rtbIcerik.Select(0, Math.Min(70, _rtbIcerik.TextLength));
            _rtbIcerik.SelectionFont = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            _rtbIcerik.SelectionColor = Color.FromArgb(30, 64, 175);
            _rtbIcerik.Select(0, 0);

            Application.DoEvents();
            Thread.Sleep(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "01_ana_ekran_ve_not_duzenleme.png"));

            // 2. Ekran Görüntüsü: Arama/filtreleme + düz metin (.txt) dışa aktarma durumu
            string ornekTxtYolu = Path.Combine(Path.GetDirectoryName(_depoServisi.VarsayilanDosyaYolu)!, "YMH219_Ders_Ozeti.txt");
            if (_lstNotlar.SelectedItem is Not secili)
            {
                _depoServisi.NotuTxtOlarakDisaAktar(secili, ornekTxtYolu);
            }

            _txtArama.Text = "json";
            Application.DoEvents();
            if (_lstNotlar.Items.Count > 0)
            {
                _lstNotlar.SelectedIndex = 0;
            }
            DurumGuncelle("'YMH219 - Dosya İşlemleri ve Serileştirme Ders Özeti' başlıklı not .txt olarak dışa aktarıldı -> YMH219_Ders_Ozeti.txt");
            Application.DoEvents();
            Thread.Sleep(250);
            FormuPngOlarakKaydet(Path.Combine(goruntuKlasoru, "02_arama_filtreleme_ve_disa_aktarma.png"));
        }
        finally
        {
            Close();
        }
    }

    private void FormuPngOlarakKaydet(string dosyaYolu)
    {
        using var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        bmp.Save(dosyaYolu, ImageFormat.Png);
    }
}
