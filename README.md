# YMH219 - Key Event Logger

**Öğrenci:** Mehmet Can Cankuş
**Öğrenci No:** 240541075
**Ders:** YMH219

## Amaç

Bu proje, C# ve Windows Forms'ta klavye olaylarının (`KeyDown` / `KeyUp`) nasıl çalıştığını öğrenmek amacıyla geliştirilmiş eğitim amaçlı bir uygulamadır. Uygulama, **yalnızca kendi penceresi odaktayken** basılan tuşları zaman bilgisiyle listeler, isteğe bağlı olarak bir metin dosyasına kaydeder ve basit istatistikler gösterir. Projede nesne yönelimli programlama, olay (event) tabanlı programlama, dosya işlemleri ve hata yönetimi (try-catch) konuları uygulanmıştır.

## Güvenlik Sınırları

Bu uygulama bir "keylogger" değildir; föyde belirtilen güvenlik sınırlarına uyar:

- **Global keyboard hook YOK:** `SetWindowsHookEx` gibi sistem genelinde tuş dinleyen API'ler kullanılmaz. Tuşlar yalnızca formun kendi `KeyDown` / `KeyUp` olaylarından (`KeyPreview = true`) alınır.
- **Sadece pencere odaktayken çalışır:** Başka bir uygulamaya geçildiğinde hiçbir tuş yakalanmaz; ek olarak her olayda formun aktif pencere olduğu kontrol edilir.
- **Arka planda / gizli çalışma YOK:** Uygulama normal, görünür bir penceredir; sistem tepsisine gizlenmez, pencere kapanınca tamamen kapanır.
- **Başlangıçta otomatik çalışma YOK:** Kayıt defterine (Registry) veya Başlangıç klasörüne hiçbir şey eklenmez.
- **Ağ üzerinden gönderme YOK:** Uygulama hiçbir ağ bağlantısı kurmaz.
- **Kullanıcı kontrolünde:** Kayıt varsayılan olarak **KAPALI** başlar; kullanıcı "Başlat"a basmadan hiçbir tuş kaydedilmez. Kayıtlar yalnızca kullanıcı "Dosyaya Kaydet" ile kendi seçtiği konuma kaydederse diske yazılır.

## Kullanılan Teknolojiler

- **C#**
- **.NET 8** (`net8.0-windows`)
- **Windows Forms** (ListBox, Button, GroupBox, FlowLayoutPanel, SaveFileDialog, MessageBox)
- **System.IO.StreamWriter** (dosyaya kaydetme)
- **LINQ** (istatistik hesaplama)
- **Git & GitHub** (sürüm kontrolü)

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `KeyEventLogger/Program.cs` | Uygulamanın giriş noktası |
| `KeyEventLogger/MainForm.cs` | Ana pencere: tuş olayları, butonlar, liste, kayıt göstergesi, istatistikler |
| `KeyEventLogger/KeyLogEntry.cs` | Tek bir tuş olayı: tuş adı, olay türü, zaman |
| `KeyEventLogger/KeyLogger.cs` | Kayıt listesi, `IsRecording` durumu, istatistikler ve dosyaya kaydetme |

## Çalıştırma Adımları

> Windows Forms yalnızca **Windows** üzerinde çalışır.

### Visual Studio ile
1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/MehmetCanCankus1/YMH219-KeyEventLogger.git
   ```
2. `KeyEventLogger.sln` dosyasını Visual Studio 2022 ile açın.
3. **F5** ile çalıştırın.

### Komut satırı ile
1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) kurulu olmalıdır.
2. Repo klasöründe:
   ```bash
   dotnet run --project KeyEventLogger
   ```

### Kullanım
1. **Başlat** butonuna basın (gösterge yeşil "Kayıt: AÇIK" olur).
2. Uygulama penceresi odaktayken tuşlara basın; her olay zamanıyla listeye eklenir.
3. **Durdur** ile kaydı durdurun, **Temizle** ile listeyi silin.
4. **Dosyaya Kaydet** ile kayıtları `.txt` dosyası olarak kaydedin.

## Özellikler

- `KeyDown` ve `KeyUp` olaylarının zaman bilgisiyle (`HH:mm:ss.fff`) kaydedilmesi
- Basılı tutulan tuşun tekrar eden `KeyDown` olaylarının filtrelenmesi (her basış bir kez kaydedilir)
- Kayıtların ListBox'ta gösterilmesi ve otomatik olarak en yeni kayda kaydırma
- **Başlat / Durdur / Temizle** butonları
- Renkli kayıt durumu göstergesi: **Kayıt: AÇIK** (yeşil) / **Kayıt: KAPALI** (kırmızı)
- **Dosyaya Kaydet:** `SaveFileDialog` + `StreamWriter` ile UTF-8 `.txt` dosyası; hata durumunda `try-catch` ile kullanıcıya mesaj
- **İstatistikler:** toplam tuş sayısı ve en sık basılan 5 tuş

## Ekran Görüntüsü

Mac kullandığım için çalıştırıp ekran görüntüsü alamadım.

## Bilinen Sınırlamalar

- Mac kullandığım için çalıştırıp ekran görüntüsü alamadım. Proje Mac üzerinde `EnableWindowsTargeting` ayarı ile yalnızca **derlenmiş** (`dotnet build`), Windows üzerinde çalıştırılarak test edilmemiştir.
- Uygulama yalnızca Windows üzerinde çalışır (Windows Forms kısıtı).
- **Tab** tuşu Windows Forms'ta kontroller arası geçiş için kullanıldığından forma olay olarak ulaşmaz ve kaydedilmez. Alt gibi bazı sistem tuş kombinasyonları da Windows tarafından işlendiği için kaydedilmeyebilir.
- Tuş adları Windows Forms `Keys` adlarıyla gösterilir (ör. `D1`, `Oemcomma`); klavye düzenine göre girilen karakter (ör. Türkçe `ğ`) ayrıca gösterilmez.
- Kayıtlar yalnızca bellekte tutulur; "Dosyaya Kaydet" kullanılmadan uygulama kapatılırsa kayıtlar silinir.
