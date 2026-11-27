namespace YMH219_NotepadApp.Models;

/// <summary>
/// Not kategorileri ve sıralama seçenekleri için sabit yardımcı tanımlamalar.
/// </summary>
public static class NotKategorileri
{
    public static readonly string[] VarsayilanKategoriler =
    {
        "Genel",
        "Ders Notu",
        "Proje / İş",
        "Kişisel",
        "Önemli",
        "Yapılacaklar"
    };

    public static readonly string[] SiralamaSecenekleri =
    {
        "Son Düzenleme (Yeni -> Eski)",
        "Oluşturma Tarihi (Yeni -> Eski)",
        "Başlık (A -> Z)",
        "Kategori (A -> Z)"
    };
}
