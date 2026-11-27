using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Xml.Serialization;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

/// <summary>
/// Dosya okuma/yazma veya serileştirme işleminin sonucunu taşıyan durum nesnesi.
/// </summary>
public record IslemSonucu(bool Basarili, string Mesaj, string? YedekDosyaYolu = null);

/// <summary>
/// Not koleksiyonunu (List&lt;Not&gt;) yöneten, JSON ve XML serileştirme ile kalıcı depolama sağlayan
/// ve StreamReader/StreamWriter kullanarak düz metin (.txt) içe/dışa aktarma yapan servis sınıfı.
/// </summary>
public class NotDeposuServisi
{
    private readonly List<Not> _notlar = new();
    private readonly JsonSerializerOptions _jsonSecenekleri;

    public string VarsayilanDosyaYolu { get; private set; }

    public bool OtomatikKaydetAcik { get; set; } = true;

    public IReadOnlyList<Not> TumNotlar => _notlar.AsReadOnly();

    public NotDeposuServisi(string? ozelDosyaYolu = null)
    {
        string veriKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(veriKlasoru);

        VarsayilanDosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
            ? Path.Combine(veriKlasoru, "notlar.json")
            : ozelDosyaYolu;

        _jsonSecenekleri = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
    }

    /// <summary>
    /// Uygulama açılışında varsayılan JSON dosyasından notları yükler.
    /// Dosya yoksa örnek başlangıç notlarını oluşturur; dosya bozuksa yedeğini alıp güvenli şekilde sıfırlar.
    /// </summary>
    public IslemSonucu VarsayilanDosyadanYukle()
    {
        if (!File.Exists(VarsayilanDosyaYolu))
        {
            OrnekNotlariOlustur();
            var kaydetSonuc = JsonOlarakKaydet(VarsayilanDosyaYolu);
            return new IslemSonucu(
                kaydetSonuc.Basarili,
                "Varsayılan veri dosyası bulunamadığı için örnek başlangıç notları oluşturuldu ve kaydedildi.");
        }

        return JsonDosyasindanYukle(VarsayilanDosyaYolu);
    }

    /// <summary>
    /// Not listesini System.Text.Json ve StreamWriter kullanarak belirtilen dosyaya serileştirir.
    /// </summary>
    public IslemSonucu JsonOlarakKaydet(string? dosyaYolu = null)
    {
        string hedefYol = string.IsNullOrWhiteSpace(dosyaYolu) ? VarsayilanDosyaYolu : dosyaYolu;

        try
        {
            string? klasor = Path.GetDirectoryName(hedefYol);
            if (!string.IsNullOrEmpty(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string jsonMetni = JsonSerializer.Serialize(_notlar, _jsonSecenekleri);
            using var writer = new StreamWriter(hedefYol, append: false, Encoding.UTF8);
            writer.Write(jsonMetni);
            writer.Flush();

            return new IslemSonucu(true, $"Notlar başarıyla kaydedildi ({_notlar.Count} not) -> {Path.GetFileName(hedefYol)}");
        }
        catch (UnauthorizedAccessException ex)
        {
            return new IslemSonucu(false, $"Dosya yazma izni reddedildi: {ex.Message}");
        }
        catch (IOException ex)
        {
            return new IslemSonucu(false, $"Dosya G/Ç hatası oluştu: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new IslemSonucu(false, $"Kaydetme sırasında beklenmeyen hata: {ex.Message}");
        }
    }

    /// <summary>
    /// Belirtilen JSON dosyasını StreamReader ile okuyup List&lt;Not&gt; koleksiyonuna geri serileştirir.
    /// Bozuk/geçersiz JSON durumunda bozuk dosyayı yedekleyerek veri kaybını ve çökmeyi önler.
    /// </summary>
    public IslemSonucu JsonDosyasindanYukle(string dosyaYolu)
    {
        try
        {
            if (!File.Exists(dosyaYolu))
            {
                return new IslemSonucu(false, $"Yüklenecek dosya bulunamadı: {dosyaYolu}");
            }

            string jsonMetni;
            using (var reader = new StreamReader(dosyaYolu, Encoding.UTF8))
            {
                jsonMetni = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(jsonMetni))
            {
                _notlar.Clear();
                return new IslemSonucu(true, "Dosya boş olduğu için boş bir not listesi yüklendi.");
            }

            var yuklenenNotlar = JsonSerializer.Deserialize<List<Not>>(jsonMetni, _jsonSecenekleri);
            if (yuklenenNotlar == null)
            {
                return new IslemSonucu(false, "JSON içeriği geçerli bir not listesine dönüştürülemedi.");
            }

            _notlar.Clear();
            _notlar.AddRange(yuklenenNotlar);
            VarsayilanDosyaYolu = dosyaYolu;

            return new IslemSonucu(true, $"{_notlar.Count} adet not başarıyla yüklendi ({Path.GetFileName(dosyaYolu)}).");
        }
        catch (JsonException ex)
        {
            string yedekYol = $"{dosyaYolu}.bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            try
            {
                File.Copy(dosyaYolu, yedekYol, overwrite: true);
            }
            catch
            {
                yedekYol = "Yedek oluşturulamadı";
            }

            if (_notlar.Count == 0)
            {
                OrnekNotlariOlustur();
                JsonOlarakKaydet(dosyaYolu);
            }

            return new IslemSonucu(
                false,
                $"Dosya biçimi bozuk veya geçersiz JSON içeriyor ({ex.Message}). Bozuk dosya '{Path.GetFileName(yedekYol)}' olarak yedeklendi ve güvenli varsayılan notlar yüklendi.",
                yedekYol);
        }
        catch (IOException ex)
        {
            return new IslemSonucu(false, $"Dosya okunurken G/Ç hatası oluştu: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new IslemSonucu(false, $"Yükleme sırasında beklenmeyen hata: {ex.Message}");
        }
    }

    /// <summary>
    /// Not listesini XML biçiminde (XmlSerializer + StreamWriter) dışa aktarır.
    /// </summary>
    public IslemSonucu XmlOlarakKaydet(string dosyaYolu)
    {
        try
        {
            var serializer = new XmlSerializer(typeof(List<Not>));
            using var writer = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);
            serializer.Serialize(writer, _notlar);
            return new IslemSonucu(true, $"Notlar XML biçiminde kaydedildi ({_notlar.Count} not) -> {Path.GetFileName(dosyaYolu)}");
        }
        catch (Exception ex)
        {
            return new IslemSonucu(false, $"XML kaydetme hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// XML biçimindeki bir not dosyasını (XmlSerializer + StreamReader) içeri aktarır.
    /// </summary>
    public IslemSonucu XmlDosyasindanYukle(string dosyaYolu)
    {
        try
        {
            if (!File.Exists(dosyaYolu))
            {
                return new IslemSonucu(false, $"XML dosyası bulunamadı: {dosyaYolu}");
            }

            var serializer = new XmlSerializer(typeof(List<Not>));
            using var reader = new StreamReader(dosyaYolu, Encoding.UTF8);
            if (serializer.Deserialize(reader) is List<Not> yuklenenNotlar)
            {
                _notlar.Clear();
                _notlar.AddRange(yuklenenNotlar);
                OtomatikKaydetTetikle();
                return new IslemSonucu(true, $"XML dosyasından {_notlar.Count} not yüklendi.");
            }

            return new IslemSonucu(false, "XML dosyası geçerli bir not listesi içermiyor.");
        }
        catch (InvalidOperationException ex)
        {
            return new IslemSonucu(false, $"Bozuk veya geçersiz XML dosya yapısı: {ex.InnerException?.Message ?? ex.Message}");
        }
        catch (Exception ex)
        {
            return new IslemSonucu(false, $"XML okuma hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// Seçili bir notu düz metin (.txt) dosyası olarak StreamWriter ile dışa aktarır.
    /// </summary>
    public IslemSonucu NotuTxtOlarakDisaAktar(Not not, string dosyaYolu)
    {
        try
        {
            using var writer = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);
            writer.Write(not.DuzMetinRaporuOlustur());
            writer.Flush();
            return new IslemSonucu(true, $"'{not.Baslik}' başlıklı not .txt olarak dışa aktarıldı -> {Path.GetFileName(dosyaYolu)}");
        }
        catch (UnauthorizedAccessException ex)
        {
            return new IslemSonucu(false, $"Dışa aktarma izni reddedildi: {ex.Message}");
        }
        catch (IOException ex)
        {
            return new IslemSonucu(false, $"Dışa aktarma sırasında G/Ç hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new IslemSonucu(false, $"Dışa aktarma hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// Bir düz metin (.txt) dosyasını StreamReader ile okuyup yeni bir Not nesnesi olarak ekler.
    /// </summary>
    public (IslemSonucu Sonuc, Not? EklenenNot) TxtDosyasindanNotIceAktar(string dosyaYolu)
    {
        try
        {
            if (!File.Exists(dosyaYolu))
            {
                return (new IslemSonucu(false, "İçe aktarılacak .txt dosyası bulunamadı."), null);
            }

            string icerik;
            using (var reader = new StreamReader(dosyaYolu, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                icerik = reader.ReadToEnd();
            }

            string baslik = Path.GetFileNameWithoutExtension(dosyaYolu);
            var yeniNot = new Not(
                baslik: string.IsNullOrWhiteSpace(baslik) ? "İçe Aktarılan Not" : baslik,
                icerik: icerik,
                kategori: "Genel",
                etiketler: new[] { "txt-aktarim" });

            _notlar.Add(yeniNot);
            OtomatikKaydetTetikle();

            return (new IslemSonucu(true, $"'{yeniNot.Baslik}' dosyadan içe aktarıldı."), yeniNot);
        }
        catch (Exception ex)
        {
            return (new IslemSonucu(false, $"Metin dosyası içe aktarılamadı: {ex.Message}"), null);
        }
    }

    public (IslemSonucu Sonuc, Not EklenenNot) NotEkle(
        string baslik,
        string icerik,
        string kategori,
        IEnumerable<string>? etiketler,
        bool favori,
        string? zenginIcerikRtf = null)
    {
        var yeniNot = new Not(baslik, icerik, kategori, etiketler, favori, zenginIcerikRtf);
        _notlar.Add(yeniNot);
        var kayitSonuc = OtomatikKaydetTetikle($"'{yeniNot.Baslik}' eklendi.");
        return (kayitSonuc, yeniNot);
    }

    public IslemSonucu NotGuncelle(
        Guid id,
        string yeniBaslik,
        string yeniIcerik,
        string yeniKategori,
        IEnumerable<string>? yeniEtiketler,
        bool favori,
        string? zenginIcerikRtf = null)
    {
        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut == null)
        {
            return new IslemSonucu(false, "Güncellenecek not koleksiyonda bulunamadı.");
        }

        mevcut.Baslik = yeniBaslik.Trim();
        mevcut.Icerik = yeniIcerik;
        mevcut.Kategori = string.IsNullOrWhiteSpace(yeniKategori) ? "Genel" : yeniKategori.Trim();
        mevcut.Etiketler = yeniEtiketler?
            .Select(e => e.Trim().TrimStart('#'))
            .Where(e => !string.IsNullOrEmpty(e))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? new List<string>();
        mevcut.Favori = favori;
        mevcut.ZenginIcerikRtf = zenginIcerikRtf;
        mevcut.DuzenlemeTarihi = DateTime.Now;

        return OtomatikKaydetTetikle($"'{mevcut.Baslik}' güncellendi.");
    }

    public IslemSonucu NotSil(Guid id)
    {
        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut == null)
        {
            return new IslemSonucu(false, "Silinecek not bulunamadı.");
        }

        string baslik = mevcut.Baslik;
        _notlar.Remove(mevcut);
        return OtomatikKaydetTetikle($"'{baslik}' silindi.");
    }

    /// <summary>
    /// Başlık, içerik, etiket, kategori ve favori durumuna göre notları filtreler ve sıralar.
    /// </summary>
    public List<Not> Filtrele(string? aramaMetni = null, string? kategori = null, bool sadeceFavoriler = false, int siralamaIndeksi = 0)
    {
        IEnumerable<Not> sorgu = _notlar;

        if (!string.IsNullOrWhiteSpace(kategori) && !string.Equals(kategori, "Tüm Kategoriler", StringComparison.OrdinalIgnoreCase))
        {
            sorgu = sorgu.Where(n => string.Equals(n.Kategori, kategori, StringComparison.OrdinalIgnoreCase));
        }

        if (sadeceFavoriler)
        {
            sorgu = sorgu.Where(n => n.Favori);
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string aranan = aramaMetni.Trim();
            sorgu = sorgu.Where(n =>
                n.Baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                n.Icerik.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                n.Kategori.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                n.Etiketler.Any(e => e.Contains(aranan, StringComparison.OrdinalIgnoreCase)));
        }

        // Favori notlar her zaman üstte, ardından seçilen sıralama ölçütü
        sorgu = siralamaIndeksi switch
        {
            1 => sorgu.OrderByDescending(n => n.Favori).ThenByDescending(n => n.OlusturmaTarihi),
            2 => sorgu.OrderByDescending(n => n.Favori).ThenBy(n => n.Baslik, StringComparer.CurrentCultureIgnoreCase),
            3 => sorgu.OrderByDescending(n => n.Favori).ThenBy(n => n.Kategori, StringComparer.CurrentCultureIgnoreCase).ThenByDescending(n => n.DuzenlemeTarihi),
            _ => sorgu.OrderByDescending(n => n.Favori).ThenByDescending(n => n.DuzenlemeTarihi)
        };

        return sorgu.ToList();
    }

    private IslemSonucu OtomatikKaydetTetikle(string islemOzeti = "Değişiklik uygulandı.")
    {
        if (!OtomatikKaydetAcik)
        {
            return new IslemSonucu(true, $"{islemOzeti} (Otomatik kaydetme kapalı - kaydetmek için Ctrl+S kullanın)");
        }

        var sonuc = JsonOlarakKaydet(VarsayilanDosyaYolu);
        return sonuc.Basarili
            ? new IslemSonucu(true, $"{islemOzeti} [Otomatik kaydedildi]")
            : sonuc;
    }

    private void OrnekNotlariOlustur()
    {
        _notlar.Clear();
        var simdi = DateTime.Now;

        var not1 = new Not(
            baslik: "YMH219 - Dosya İşlemleri ve Serileştirme Ders Özeti",
            icerik:
                "Nesne Tabanlı Programlama dersinde kalıcı veri saklama (persistence) iki temel bileşenle gerçekleştirilir:\n\n" +
                "1. System.IO İle Dosya İşlemleri:\n" +
                "   • StreamReader ve StreamWriter sınıfları UTF-8 karakter kodlamasıyla metin akışlarını güvenli biçimde okur ve yazar.\n" +
                "   • File ve Directory sınıfları dosya varlık kontrolü ve dizin yönetimini üstlenir.\n\n" +
                "2. System.Text.Json ve XmlSerializer İle Serileştirme:\n" +
                "   • Bellekteki List<Not> koleksiyonu JSON veya XML formatına dönüştürülerek diske yazılır.\n" +
                "   • Uygulama yeniden başlatıldığında Deserialize işlemi ile nesneler tüm özellikleriyle (Başlık, İçerik, Kategori, Etiketler, Tarihler) geri yüklenir.",
            kategori: "Ders Notu",
            etiketler: new[] { "ymh219", "serialization", "json", "file-io" },
            favori: true)
        {
            OlusturmaTarihi = simdi.AddDays(-3).AddHours(-2),
            DuzenlemeTarihi = simdi.AddHours(-4)
        };

        var not2 = new Not(
            baslik: "Not Defteri Uygulaması Özellikler ve Kısayollar",
            icerik:
                "Bu uygulamada yer alan başlıca özellikler ve klavye kısayolları:\n\n" +
                "• Yeni Not Hazırlama : Ctrl + N\n" +
                "• Notu Kaydet / Güncelle : Ctrl + S\n" +
                "• Seçili Notu .TXT Olarak Dışa Aktar : Ctrl + E\n" +
                "• Arama Kutusuna Odaklan : Ctrl + F\n" +
                "• Zengin Metin Biçimlendirme : Kalın (Ctrl+B), İtalik (Ctrl+I), Altı Çizili (Ctrl+U), Renk, Vurgu ve Madde İşareti\n" +
                "• Hata Yönetimi : Bozuk JSON/XML dosyaları otomatik olarak '.bak' uzantısıyla yedeklenir ve veri kaybı önlenir.",
            kategori: "Proje / İş",
            etiketler: new[] { "winforms", "kisayollar", "richtextbox" },
            favori: true)
        {
            OlusturmaTarihi = simdi.AddDays(-2),
            DuzenlemeTarihi = simdi.AddHours(-2)
        };

        var not3 = new Not(
            baslik: "Final Sınavı Çalışma Planı ve Kontrol Listesi",
            icerik:
                "Haftalık tekrar edilecek konular:\n" +
                "- [x] Sınıflar, Kapsülleme (Encapsulation) ve Yapıcı Metotlar\n" +
                "- [x] Kalıtım (Inheritance) ve Çok Biçimlilik (Polymorphism)\n" +
                "- [x] Koleksiyonlar (List<T>, Dictionary<TKey, TValue>) ve LINQ\n" +
                "- [x] Dosya İşlemleri (StreamReader / StreamWriter) ve JSON Serileştirme\n" +
                "- [ ] Örnek laboratuvar sorularının çözümü",
            kategori: "Yapılacaklar",
            etiketler: new[] { "sinav", "calisma-plani", "oop" },
            favori: false)
        {
            OlusturmaTarihi = simdi.AddDays(-1),
            DuzenlemeTarihi = simdi.AddMinutes(-45)
        };

        var not4 = new Not(
            baslik: "Kitap ve Makale Okuma Notları",
            icerik:
                "Clean Code (Robert C. Martin) - Önemli Notlar:\n\n" +
                "• Tek Sorumluluk İlkesi (SRP): Bir sınıfın değişmek için yalnızca tek bir nedeni olmalıdır.\n" +
                "  Örneğin bu projede 'Not' sınıfı veriyi temsil ederken, 'NotDeposuServisi' dosya ve serileştirme işlemlerini yürütür, 'MainForm' ise yalnızca kullanıcı arayüzü etkileşimini yönetir.\n" +
                "• Anlamlı İsimlendirme: Metot ve değişken isimleri niyetini açıkça belli etmelidir.",
            kategori: "Kişisel",
            etiketler: new[] { "kitap", "clean-code", "mimari" },
            favori: false)
        {
            OlusturmaTarihi = simdi.AddHours(-12),
            DuzenlemeTarihi = simdi.AddMinutes(-20)
        };

        _notlar.AddRange(new[] { not1, not2, not3, not4 });
    }
}
