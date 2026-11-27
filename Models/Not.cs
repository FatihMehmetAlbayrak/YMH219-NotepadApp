using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace YMH219_NotepadApp.Models;

/// <summary>
/// Not defteri uygulamasındaki her bir not kaydını temsil eden veri modeli sınıfı.
/// Hem JSON (System.Text.Json) hem de XML (XmlSerializer) serileştirmesini destekler.
/// </summary>
[Serializable]
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Baslik { get; set; } = string.Empty;

    public string Icerik { get; set; } = string.Empty;

    /// <summary>
    /// RichTextBox biçimlendirmesini (kalın, italik, renk, boyut vb.) korumak için kullanılan RTF metni.
    /// </summary>
    public string? ZenginIcerikRtf { get; set; }

    public string Kategori { get; set; } = "Genel";

    public List<string> Etiketler { get; set; } = new();

    public bool Favori { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    public Not()
    {
    }

    public Not(string baslik, string icerik, string kategori = "Genel", IEnumerable<string>? etiketler = null, bool favori = false, string? zenginIcerikRtf = null)
    {
        Id = Guid.NewGuid();
        Baslik = baslik.Trim();
        Icerik = icerik;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        Etiketler = etiketler?.Select(e => e.Trim()).Where(e => !string.IsNullOrEmpty(e)).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? new List<string>();
        Favori = favori;
        ZenginIcerikRtf = zenginIcerikRtf;
        OlusturmaTarihi = DateTime.Now;
        DuzenlemeTarihi = DateTime.Now;
    }

    [JsonIgnore]
    [XmlIgnore]
    public string EtiketMetni => Etiketler.Count > 0
        ? string.Join(", ", Etiketler.Select(e => $"#{e}"))
        : "Etiket yok";

    [JsonIgnore]
    [XmlIgnore]
    public int KelimeSayisi => string.IsNullOrWhiteSpace(Icerik)
        ? 0
        : Icerik.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

    [JsonIgnore]
    [XmlIgnore]
    public int KarakterSayisi => Icerik?.Length ?? 0;

    /// <summary>
    /// ListBox üzerinde görüntüleme için özet satır üretir.
    /// </summary>
    public override string ToString()
    {
        string yıldız = Favori ? "★ " : "";
        return $"{yıldız}[{Kategori}] {Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
    }

    /// <summary>
    /// Notu düz metin (.txt) dosyası olarak dışa aktarmak için biçimlendirilmiş içerik döndürür.
    /// </summary>
    public string DuzMetinRaporuOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("========================================================================");
        sb.AppendLine($"  NOT BAŞLIĞI      : {Baslik}");
        sb.AppendLine($"  KATEGORİ         : {Kategori}");
        sb.AppendLine($"  ETİKETLER        : {(Etiketler.Count > 0 ? string.Join(", ", Etiketler) : "-")}");
        sb.AppendLine($"  FAVORİ           : {(Favori ? "Evet" : "Hayır")}");
        sb.AppendLine($"  OLUŞTURMA TARİHİ : {OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"  SON DÜZENLEME    : {DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"  İSTATİSTİK       : {KelimeSayisi} kelime, {KarakterSayisi} karakter");
        sb.AppendLine("========================================================================");
        sb.AppendLine();
        sb.AppendLine(Icerik);
        sb.AppendLine();
        sb.AppendLine("------------------------------------------------------------------------");
        sb.AppendLine("  YMH219 Not Defteri Uygulaması tarafından dışa aktarıldı.");
        sb.AppendLine("========================================================================");
        return sb.ToString();
    }
}
