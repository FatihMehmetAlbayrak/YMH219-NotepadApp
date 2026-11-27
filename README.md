# 📝 YMH219 — Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Platform-Windows_Forms-0078D7?logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![C#](https://img.shields.io/badge/Language-C%23_13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Serialization](https://img.shields.io/badge/Serialization-JSON_%26_XML-0F766E)](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi Ek Uygulama Ödevi kapsamında C# ve .NET Windows Forms mimarisi kullanılarak geliştirilmiş kalıcı bir **Not Defteri Uygulaması (NotepadApp)** projesidir.

Uygulamanın temel odak noktası, kullanıcı notlarının **`Not`** sınıfı ve **`List<Not>`** koleksiyonu ile nesne yönelimli olarak modellenmesi, **`System.IO` (`File`, `StreamReader`, `StreamWriter`)** ile dosya okuma/yazma işlemlerinin gerçekleştirilmesi ve **`System.Text.Json` / `XmlSerializer`** serileştirme (serialization) mekanizmaları ile verilerin uygulama kapatılıp açılsa dahi kalıcı olarak saklanmasıdır.

---

## 📸 Ekran Görüntüleri

### 1. Ana Ekran, Zengin Metin Düzenleyici ve Kategori/Etiket Yönetimi
Uygulama açıldığında `Data/notlar.json` dosyasından otomatik geri yüklenen notlar, özel çizimli (`OwnerDrawFixed`) `ListBox` kartları, `RichTextBox` zengin metin biçimlendirme araç çubuğu ve tarih/kelime istatistikleri:

![Ana Ekran ve Not Düzenleme](screenshots/01_ana_ekran_ve_not_duzenleme.png)

---

### 2. Arama / Filtreleme ve Düz Metin (`.txt`) Dışa Aktarma
Başlık, içerik veya `#etiket` üzerinden anlık filtreleme (`"json"` araması) ve seçili notun `StreamWriter` ile `.txt` formatında dışa aktarılması:

![Arama Filtreleme ve Dışa Aktarma](screenshots/02_arama_filtreleme_ve_disa_aktarma.png)

---

## 🚀 Uygulamanın Temel Özellikleri

### ✅ Asgari Uygulama Gereksinimleri
- **Tam CRUD (Ekle / Listele / Düzenle / Sil) Desteği:** Kullanıcılar başlık ve içerikten oluşan yeni notlar ekleyebilir, mevcut notları `ListBox` üzerinden seçerek görüntüleyip güncelleyebilir ve onay penceresi ile silebilir.
- **JSON ve XML Serileştirme & Otomatik Geri Yükleme:** Notlar `System.Text.Json` (ve isteğe bağlı olarak `XmlSerializer`) ile serileştirilerek `Data/notlar.json` dosyasına kaydedilir; uygulama açıldığında otomatik olarak geri yüklenir.
- **Düz Metin (`.txt`) Dışa ve İçe Aktarma:** Seçili herhangi bir not `StreamWriter` (UTF-8) kullanılarak başlık, kategori, etiketler, tarihler ve istatistik başlığıyla birlikte `.txt` dosyası olarak dışa aktarılabilir (`Ctrl+E`); ayrıca harici `.txt` dosyaları `StreamReader` ile yeni not olarak içe aktarılabilir.
- **Kapsamlı Hata Yönetimi (Corrupted/Missing File Recovery):**
  - Veri dosyası bulunamadığında (`FileNotFoundException`) uygulama çökmez; örnek başlangıç notlarını oluşturarak yeni bir `notlar.json` dosyası üretir.
  - Bozuk veya geçersiz JSON/XML dosyası (`JsonException`, `InvalidOperationException`) tespit edildiğinde bozuk dosya `.bozuk_yyyyMMdd_HHmmss.bak` uzantısıyla otomatik yedeklenir ve kullanıcıya anlamlı bir kurtarma bildirimi gösterilir.
  - **Bozuk Dosya Simülasyonu:** `Dosya -> Bozuk JSON Dosyası Hata Yönetimi Testi Çalıştır` menüsü ile hata yakalama mekanizması tek tıkla canlı olarak test edilebilir.
- **Nesne Tabanlı Koleksiyon Yönetimi:** Tüm notlar `Not` sınıfı ve `List<Not>` koleksiyonu üzerinden `NotDeposuServisi` katmanında yönetilir.
- **Oluşturma ve Düzenleme Tarihleri:** Her notun ilk oluşturulma zamanı (`OlusturmaTarihi`) ve son güncellenme zamanı (`DuzenlemeTarihi`) otomatik tutulur ve arayüzde gösterilir.

### 🌟 İsteğe Bağlı Geliştirmeler (Bonus Özellikler)
- 🔍 **Başlığa, İçeriğe ve Etikete Göre Anlık Arama / Filtreleme:** Arama çubuğuna (`Ctrl+F`) yazılan anahtar kelimeye, seçilen kategoriye, sıralama ölçütüne ve `★ Yalnızca Favori Notları Göster` seçeneğine göre liste anlık olarak filtrelenir.
- ⚡ **Her İşlemden Sonra Otomatik Kaydetme:** Not ekleme, düzenleme ve silme işlemlerinden sonra değişiklikler otomatik olarak `Data/notlar.json` dosyasına yazılır. Üst bardaki `🟢 Otomatik Kayıt: AÇIK` rozetine veya `Ayarlar` menüsüne tıklanarak otomatik kayıt açılıp kapatılabilir.
- 🏷️ **Kategori, Çoklu Etiket ve Favori (Sabitleme) Desteği:** Her nota kategori (`Ders Notu`, `Proje / İş`, `Yapılacaklar`, `Kişisel`, `Önemli`, `Genel`), virgülle ayrılmış etiketler (`#ymh219, #json, #file-io`) ve üst sıraya sabitleyen `★ Favori` işareti atanabilir.
- 🎨 **Zengin Metin (`RichTextBox`) Biçimlendirme:** Seçili metin üzerinde **Kalın (`Ctrl+B`)**, *İtalik (`Ctrl+I`)*, <u>Altı Çizili (`Ctrl+U`)</u>, yazı boyutu büyütme/küçültme (`A+` / `A-`), metin rengi, arka plan vurgu rengi ve madde işaretli liste (`• Liste`) biçimlendirmeleri uygulanabilir; RTF biçimlendirmesi JSON içinde `ZenginIcerikRtf` alanında korunur.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

- **Programlama Dili:** C# 13
- **Çalışma Zamanı & SDK:** .NET 10.0 Windows Desktop SDK (`net10.0-windows`)
- **Arayüz Teknolojisi:** Windows Forms (WinForms) & GDI+ (`OwnerDrawFixed ListBox`, `RichTextBox`, `SplitContainer`, `MenuStrip`, `StatusStrip`)
- **Dosya İşlemleri:** `System.IO` (`File`, `Directory`, `Path`, `StreamReader`, `StreamWriter`, `Encoding.UTF8`)
- **Serileştirme Kütüphaneleri:**
  - `System.Text.Json` (`JsonSerializer`, `JsonSerializerOptions`, `JavaScriptEncoder`)
  - `System.Xml.Serialization` (`XmlSerializer`)
- **Harici NuGet Paketi:** Harici üçüncü parti NuGet bağımlılığı yoktur; tamamen .NET standart sınıf kütüphaneleri (BCL) ile geliştirilmiştir.

---

## 🏗️ Sınıf Mimarisi ve OOP Tasarımı

```mermaid
classDiagram
    class MainForm {
        -NotDeposuServisi _depoServisi
        -Guid? _seciliNotId
        -ListBox _lstNotlar
        -TextBox _txtBaslik
        -RichTextBox _rtbIcerik
        +NotListesiniYenile()
        +YeniNotEkleKomutu()
        +SeciliNotuGuncelleKomutu()
        +SeciliNotuSilKomutu()
        +SeciliNotuTxtDisaAktar()
        +BozukDosyaHataYonetimiTesti()
    }

    class NotDeposuServisi {
        -List~Not~ _notlar
        +string VarsayilanDosyaYolu
        +bool OtomatikKaydetAcik
        +VarsayilanDosyadanYukle() IslemSonucu
        +JsonOlarakKaydet(string? dosyaYolu) IslemSonucu
        +JsonDosyasindanYukle(string dosyaYolu) IslemSonucu
        +XmlOlarakKaydet(string dosyaYolu) IslemSonucu
        +XmlDosyasindanYukle(string dosyaYolu) IslemSonucu
        +NotuTxtOlarakDisaAktar(Not not, string dosyaYolu) IslemSonucu
        +TxtDosyasindanNotIceAktar(string dosyaYolu)
        +NotEkle(...)
        +NotGuncelle(...) IslemSonucu
        +NotSil(Guid id) IslemSonucu
        +Filtrele(...) List~Not~
    }

    class Not {
        +Guid Id
        +string Baslik
        +string Icerik
        +string? ZenginIcerikRtf
        +string Kategori
        +List~string~ Etiketler
        +bool Favori
        +DateTime OlusturmaTarihi
        +DateTime DuzenlemeTarihi
        +int KelimeSayisi
        +int KarakterSayisi
        +DuzMetinRaporuOlustur() string
    }

    MainForm --> NotDeposuServisi
    NotDeposuServisi "1" *-- "many" Not
```

---

## 💻 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11 işletim sistemi
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022+ `.NET Masaüstü Geliştirme` iş yükü)

### 1. Komut Satırı (CLI) ile Çalıştırma

```bash
# 1. Depoyu klonlayın
git clone https://github.com/FatihMehmetAlbayrak/YMH219-NotepadApp.git
cd YMH219-NotepadApp

# 2. Projeyi derleyin
dotnet build

# 3. Uygulamayı çalıştırın
dotnet run
```

### 2. Visual Studio ile Çalıştırma
1. Visual Studio'yu açın ve **`YMH219_NotepadApp.csproj`** dosyasını seçin.
2. Üst menüden **Start (`F5`)** tuşuna basarak uygulamayı derleyip başlatın.

---

## 📁 Proje Dizin Yapısı

```text
YMH219-NotepadApp/
├── .gitignore                                         # bin/, obj/, .vs/ derleme çıktılarını dışlayan kurallar
├── README.md                                          # Proje dokümantasyonu ve kullanım kılavuzu
├── EkOdev6_NotDefteri_Foyu.pdf                        # Ödev yönergesi föyü
├── YMH219_NotepadApp.csproj                           # .NET Windows Forms proje yapılandırma dosyası
├── Program.cs                                         # Uygulama giriş noktası (Main)
├── MainForm.cs                                        # Arayüz olay yöneticileri, biçimlendirme ve iş mantığı bağlantısı
├── MainForm.Designer.cs                               # Windows Forms kontrolleri ve yerleşim tasarımı
├── Models/
│   ├── Not.cs                                         # Not veri modeli (Başlık, İçerik, RTF, Kategori, Etiket, Tarihler)
│   └── NotKategorileri.cs                             # Varsayılan kategoriler ve sıralama sabitleri
├── Services/
│   └── NotDeposuServisi.cs                            # List<Not> yönetimi, JSON/XML serileştirme ve StreamReader/Writer I/O
└── screenshots/
    ├── 01_ana_ekran_ve_not_duzenleme.png              # Ana ekran ve zengin metin düzenleyici görüntüsü
    └── 02_arama_filtreleme_ve_disa_aktarma.png        # Arama/filtreleme ve .txt dışa aktarma görüntüsü
```

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- **Platform Bağımlılığı:** Uygulama `System.Windows.Forms` (`net10.0-windows`) kullandığı için yalnızca Windows işletim sisteminde çalışır.
- **Düz Metin (`.txt`) Dışa Aktarma:** `.txt` formatı yapısı gereği yazı rengi veya kalın/italik gibi RTF stillerini barındırmaz; zengin metin biçimlendirmeleri `JSON` ve `XML` serileştirmelerinde (`ZenginIcerikRtf` alanı ile) tam olarak korunur.
- **Yerel Depolama:** Varsayılan kayıt dosyası uygulamanın çalışma dizinindeki `Data/notlar.json` konumunda tutulur; kullanıcı dilerse `Dosya` menüsünden farklı bir konuma JSON veya XML yedeklemesi yapabilir.

---

## 👤 Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Fatih Mehmet Albayrak |
| **Öğrenci Numarası** | 250542001 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Ödev** | Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme) |
| **GitHub Depo Adı** | `YMH219-NotepadApp` |
