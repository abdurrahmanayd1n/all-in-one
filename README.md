<p align="center">
  <img src="docs/simge.png" width="96" alt="All In One simgesi">
</p>

<h1 align="center">All In One</h1>

<p align="center">
  <b>Windows için İsviçre çakısı.</b> Dosyayı seç, <b>Sol Alt</b>'ı basılı tut; imlecin yanında araçlarla dolu bir radyal menü açılsın.<br>
  Görsel ve video araçları, dosya önizleme, ekran görüntüsü ve kaydı, renk seçici. Hepsi bilgisayarında çalışır, internete bağlanmaz.
</p>

<p align="center">
  <a href="https://github.com/abdurrahmanayd1n/all-in-one/releases/latest"><img src="https://img.shields.io/github/v/release/abdurrahmanayd1n/all-in-one?label=s%C3%BCr%C3%BCm&color=0A84FF" alt="Son sürüm"></a>
  <a href="https://github.com/abdurrahmanayd1n/all-in-one/releases"><img src="https://img.shields.io/github/downloads/abdurrahmanayd1n/all-in-one/total?label=indirme&color=0A84FF" alt="İndirme sayısı"></a>
  <a href="https://github.com/abdurrahmanayd1n/all-in-one/actions/workflows/uyumluluk.yml"><img src="https://img.shields.io/github/actions/workflow/status/abdurrahmanayd1n/all-in-one/uyumluluk.yml?branch=main&label=derleme%20ve%20test" alt="Derleme ve test"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 ve 11">
  <a href="LICENSE"><img src="https://img.shields.io/badge/lisans-MIT-4C1" alt="MIT lisansı"></a>
</p>

<p align="center">
  <a href="https://github.com/abdurrahmanayd1n/all-in-one/releases/latest/download/AllInOne.exe"><b>⬇ AllInOne.exe dosyasını indir</b></a>
</p>

<p align="center">
  <img src="docs/ekran/menu-gorsel.png" width="380" alt="Bir görsel için açılmış radyal menü; Sıkıştır seçeneklerini gösteriyor">
  <img src="docs/ekran/menu-klasor.png" width="380" alt="Bir klasör için açılmış radyal menü">
</p>

*A radial menu for files selected in Explorer (hold Left Alt), a file preview (Alt+Space), screenshots and screen recording (Alt+S), a colour picker and small Windows tools. The interface is in Turkish and English. See [In English](#in-english).*

## İçindekiler

- [Hemen başla](#hemen-başla)
- [Radyal menü](#radyal-menü)
- [Görsel araçları](#görsel-araçları)
- [Toplu video sıkıştırma](#toplu-video-sıkıştırma)
- [Duraklat, bitir, geri al](#duraklat-bitir-geri-al)
- [Dosya önizleme](#dosya-önizleme)
- [Toplu yeniden adlandırma](#toplu-yeniden-adlandırma)
- [Ekran görüntüsü ve kaydı](#ekran-görüntüsü-ve-kaydı)
- [Renk seçici](#renk-seçici)
- [Kısayollar ve ayarlar](#kısayollar-ve-ayarlar)
- [Kaynaktan kurulum](#kaynaktan-kurulum)
- [Gizlilik](#gizlilik)
- [Code signing policy](#code-signing-policy)
- [Geliştirme](#geliştirme)

## Hemen başla

1. **[AllInOne.exe dosyasını indir](https://github.com/abdurrahmanayd1n/all-in-one/releases/latest/download/AllInOne.exe)** (tüm sürümler: [Releases](https://github.com/abdurrahmanayd1n/all-in-one/releases)).
2. Kalıcı duracağı bir klasöre koy ve çift tıkla. Saatin yanında simgesi görünür.
3. Windows ile birlikte açılsın istersen: simgeye çift tıkla → **Ayarlar** → otomatik başlatmayı aç.

**Gereken:** Windows 11 ya da Windows 10 (22H2), 64 bit. Ayrıca bir şey kurman gerekmez. Windows 10'da bildirimler saatin yanındaki simgeden gelir. Windows 10 desteği, ona en yakın sunucu sürümünde (Windows Server 2022) her değişiklikte otomatik olarak derlenip sınanır; masaüstü Windows 10'da henüz elle denenmedi.

**Sürümler henüz imzalı değil** (bkz. [Code signing policy](#code-signing-policy)). Bu yüzden:

- Windows ilk açılışta "bilinmeyen yayıncı" uyarısı gösterebilir (**Ek bilgi → Yine de çalıştır**).
- **Akıllı Uygulama Denetimi** açık bilgisayarlar uygulamayı engeller ve tek bir uygulama için izin verilemez. Kaynaktan derlenen exe de engellenir. İmza gelene kadar bu bilgisayarlarda uygulama çalışmaz.

**İsteğe bağlı programlar.** Yoksa ilgili seçenekler menüde görünmez; kurduktan sonra uygulamayı kapatıp yeniden aç.

| Program | Ne için | Kurulum |
| --- | --- | --- |
| [FFmpeg](https://ffmpeg.org) | Video araçları, ekran kaydı, WebP | `winget install Gyan.FFmpeg` |
| [qpdf](https://qpdf.sourceforge.io) | PDF birleştirme ve sayfa ayırma | `winget install QPDF.QPDF` |
| Windows dil paketleri | Metin tanıma (Ayarlar → Zaman ve dil → Dil) | Windows ile gelir |

**Kaldırmak için:** simgeye çift tıkla → **Ayarlar** → **Uygulamayı kaldır**, sonra açılan klasörde seçili dosyayı sil.

## Radyal menü

Dosya Gezgini'nde ya da masaüstünde dosya seç, **Sol Alt**'ı basılı tut. Menü imlecin yanında açılır; ne seçtiğine göre araçlar değişir.

- İmleci istediğin dilime doğru kaydır ve Alt'ı bırak. Alt seçenekler için dışa doğru kaydır.
- Fareyle de olur: sol tuşa bas, dilime doğru kaydır, bırak (pencerenin dışında bırakman da sayılır).
- Ortada bırakırsan hiçbir şey seçilmez; `Esc` de kapatır.
- Seçili dosya yoksa Alt her zamanki gibi çalışır.

| Seçtiğin | Yapabildiklerin |
| --- | --- |
| Görsel | Format değiştir (JPG, PNG, WebP, BMP, TIFF, GIF), ölçeklendir, kırp, sıkıştır (akıllı kalite veya hedef boyut, önce/sonra karşılaştırma), metni al, hazır ayar |
| Video | Toplu sıkıştır (H.264 / H.265, ekran kartıyla), kes (hızlı ve kayıpsız ya da kare hassasiyetli), birkaç videoyu birleştir, GIF yap, sesi ayır (MP3, M4A, WAV) |
| PDF | Sırasını seçip birleştir, seçtiğin sayfaları ya da her sayfayı ayrı dosya yap |
| Klasör | Boyut dökümü, ZIP yap, içindekileri toplu adlandır, türe veya aya göre alt klasörlere ayır (geri alınabilir), aynı içerikli kopyaları bulup Geri Dönüşüm Kutusu'na at |
| Her dosya | Yolu kopyala, terminal aç, toplu yeniden adlandır (geri alınabilir), "Kim kullanıyor?", doğrulama kodu (SHA-256, SHA-1, MD5) göster ve karşılaştır |

Görsel ve video işlemleri yeni dosya yazar; asıl dosyanın üzerine hiçbir zaman yazılmaz. Birden çok dosya seçersen işlem hepsine uygulanır.

## Görsel araçları

Her araç kendi penceresinde, sonucun canlı önizlemesiyle açılır. Birden çok görsel seçtiysen alttaki şeritten hangisinin gösterileceğini seçersin; **Kaydet** ayarları hepsine uygular. Sonuçlar ayrı dosyalar ya da tek bir ZIP olarak kaydedilebilir.

| Sıkıştır | Kırp |
| --- | --- |
| ![Sıkıştır penceresi: önce/sonra karşılaştırması, kazanılan yer ve dört görselin şeridi](docs/ekran/sikistir.png) | ![Kırp penceresi: şekiller, en-boy oranları ve döndürme](docs/ekran/kirp.png) |
| Önce/sonra çizgisini sürükle, her dosyada ve tüm seçimde ne kadar yer kazandığını gör. **Akıllı** gözle fark edilmeyecek en düşük kaliteyi bulur, **Hedef boyut** dosyayı istediğin boyutun altına indirir. | Dikdörtgen, yuvarlak köşe, daire, kalp gibi şekiller; hazır en-boy oranları; döndürme ve aynalama. |

**Hazır ayar** ile boyut, biçim ve sıkıştırmayı bir tarif olarak kaydedip menüden tek tıkla uygularsın.

## Toplu video sıkıştırma

Videoları seçip menüden **Sıkıştır**'ı aç ya da saatin yanındaki simgeye sağ tıklayıp **Videoları sıkıştır…** ile farklı klasörlerden istediğin kadar video seç. Bunun için [FFmpeg](https://ffmpeg.org) ayrıca kurulmalıdır (`winget install Gyan.FFmpeg`); uygulamayla gelmez.

![Video sıkıştırma penceresi: kalite, biçim, hız, ekran kartı ve kayıt yeri seçenekleri](docs/ekran/video-sikistir.png)

- **Kalite** (Yüksek, Orta, Küçük) ya da **hedef boyut** (MB), istersen daha düşük **çözünürlük**.
- **Biçim:** H.264 her cihazda açılır; H.265 aynı görüntüde belirgin biçimde daha küçük dosya yapar.
- **Hız:** Hızlı, Dengeli ya da Yavaş. Hızlı çok daha çabuk biter ve dosyayı biraz daha küçültür ama görüntüyü biraz bozar; Yavaş aynı ayarda görüntüyü azıcık iyileştirir, uzun sürer.
- **Ekran kartıyla hızlandır:** NVIDIA (NVENC), Intel (Quick Sync) ya da AMD (AMF) kodlayıcısı varsa onu kullanır ve iki videoyu aynı anda işler. Kart videoyu okuyamazsa yalnız kodlamayı kartta yapar; o da olmazsa video kendiliğinden işlemciyle sıkıştırılır.
- **Kayıt yeri:** videonun yanı ya da seçtiğin bir klasör. Asıl video hiç değişmez; aynı adda dosya varsa yenisi numaralı ad alır.

Seçimlerin bir sonraki sefer için hatırlanır. Küçülmeyen video kaydedilmez. Videoyu kesme, birleştirme, GIF yapma ve sesi ayırma da aynı pencere düzeninde açılır.

## Duraklat, bitir, geri al

<img src="docs/ekran/islem-karti.png" align="right" width="300" alt="Ekranın altındaki işlem kartı: yüzde, kalan süre ve duraklat, bitir, geri al düğmeleri">

Tek tıkla başlayan her dosya işlemi ekranın altında küçük bir kart açar: ne kadarının bittiği ve ne kadar süre kaldığı görünür.

- **Duraklat / devam et**
- **Bitir:** süren dosyalar tamamlanır, yenisine başlanmaz.
- **Geri al:** işlemin yazdığı dosyalar silinir, her şey önceki haline döner. Sonradan değiştirdiğin dosyalara dokunulmaz.

Kart iş bitince kendiliğinden kaybolur. Son işlemler saatin yanındaki simgenin **Geri al** menüsünden de geri alınabilir. Birden çok görsel, bilgisayarın çekirdek sayısına ve boş belleğine göre aynı anda işlenir.

<br clear="right">

## Dosya önizleme

Dosya seç, **Alt+Space** bas: Dosya Gezgini görünümünde bir pencere açılır. Görsel, metin, PDF, Word belgesi, ZIP listesi, video ve ses içeriği görünür; klasör ve diğer dosyalar simgesiyle gösterilir. Hiçbir şey değiştirilmez.

`Esc` ya da `Boşluk` kapatır, `← →` seçili diğer dosyaya geçer. Seçili dosya yoksa Alt+Space başka programlara kalır. Ayarlar'dan kapatılabilir.

![Alt+Space önizleme penceresi: bir fotoğraf, adres çubuğu ve dosya bilgileri](docs/ekran/onizleme.png)

## Toplu yeniden adlandırma

Eski ad, sıra numarası ve tarihten bir kalıp kur; her dosyanın yeni adını kaydetmeden önce gör. Ad değişikliği ya hepsine uygulanır ya hiçbirine; **Geri al** eski adları geri getirir.

![Yeniden Adlandır penceresi: dört dosyanın eski ve yeni adları](docs/ekran/adlandir.png)

## Ekran görüntüsü ve kaydı

<p align="center"><img src="docs/ekran/ekran-cubugu.png" width="820" alt="Alt+S ile açılan çubuk: Görüntü, Video, Sabitle, Kayan, Tüm ekran"></p>

**Alt+S**, üstteki çubuktan türü seç, sonra alanı sürükle (`Tab` türler arasında geçer, `Enter` tüm ekranı alır):

- **Görüntü:** panoya kopyalanır ve `Resimler\All In One` klasörüne kaydedilir.
- **Video:** `Videolar\All In One` klasörüne kaydedilir; bilgisayar sesi ve mikrofon ayrı ayrı açılıp kapanır. Bitirmek için `Durdur` ya da yine Alt+S.
- **Sabitle:** seçtiğin parça üstte duran küçük bir pencere olur. Sürükle, tekerlekle büyüt ya da küçült, çift tıkla veya `Esc` ile kapat; sağ tıkta kopyala ve kaydet.
- **Kayan:** yalnız kayan kısmı seç; uygulama sayfayı fare tekerleğiyle kaydırıp tek uzun görüntü yapar. `Bitir`, `Esc` ya da Alt+S durdurur. Kendiliğinden hareket eden içerikte (video, canlandırma) birleştirme yarıda kalabilir.

Ekrandan **metin** (`Alt+Q`) ve **tablo** (`Alt+T`) da alınabilir: tablo önce düzeltmen için açılır, sonra Excel'e yapıştırılır ya da CSV olarak kaydedilir. Metin tanıma Windows'un kendi motoruyla, bilgisayarında yapılır.

## Renk seçici

<img src="docs/ekran/renkler.png" align="right" width="230" alt="Daha önce alınan renklerin listesi">

Saatin yanındaki ayrı simge:

- **Sol tık:** ekranda bir noktaya tıkla, rengi panoya kopyalansın (ok tuşlarıyla piksel piksel ilerlenir).
- **Sağ tık:** daha önce aldığın renkler. Tıklayınca yeniden kopyalanır; biçim HEX ya da RGB olabilir.

<br clear="right">

## Kısayollar ve ayarlar

| Kısayol | İşlev |
| --- | --- |
| `Sol Alt` (basılı tut) | Seçili dosyalar için radyal menü |
| `Alt+S` | Ekran görüntüsü ya da ekran kaydı |
| `Alt+Space` | Seçili dosyayı önizle |
| `Alt+Q` veya `Win+Shift+O` | Ekranda alan seç, içindeki metni kopyala |
| `Alt+T` | Ekrandaki tabloyu seç; düzeltip kopyala ya da CSV kaydet |
| `Win+Shift+U` | Pencereyi üstte sabitle / bırak |
| `Win+Shift+Y` | Düz (biçimsiz) yapıştır |
| `Win+Shift+B` | Büyük/küçük harf çevirip yapıştır |

Saatin yanındaki All In One simgesine çift tıklayınca **Ayarlar** açılır: menünün açılma süresi, kısayol tuşları, arayüz dili (Türkçe / İngilizce), otomatik başlatma ve önizleme buradan değişir. Bir kısayol başka bir programdakiyle çakışırsa (ör. Outlook'ta Alt+S gönder demektir) buradan değiştir.

![Ayarlar penceresi: menü açılma süresi, otomatik başlatma, dil ve kısayollar](docs/ekran/ayarlar.png)

## Kaynaktan kurulum

Uygulama, Windows ile gelen C# derleyicisiyle senin bilgisayarında derlenir; ayrıca bir şey kurman gerekmez.

1. Bu sayfada **Code → Download ZIP** ile indir ve klasöre çıkar (ya da `git clone`).
2. `kur.cmd` dosyasına çift tıkla.

Betik uygulamayı derler, kendi testlerini çalıştırır, `%LOCALAPPDATA%\AllInOne` klasörüne kurar, Windows ile birlikte açılacak şekilde ayarlar ve başlatır. Kaldırmak için, klasörde:

```powershell
.\kur.cmd -Kaldir
```

## Gizlilik

- Uygulama ağ bağlantısı açmaz; hiçbir bilgi başka bir sisteme gönderilmez.
- Sol Alt'ı fark edebilmek için bir klavye kancası kullanır; bastığın tuşları kaydetmez. Bazı güvenlik yazılımları klavye kancalarından uyarı verebilir.
- Mikrofon yalnız ekran kaydında ve sen açarsan alınır. Ekran görüntüleri ve kayıtlar yalnız senin Resimler ve Videolar klasörlerine yazılır.
- Ayarlar ve renk geçmişi `HKCU\Software\AllInOne` altında, hata kaydı `%LOCALAPPDATA%\AllInOne\hata.log` dosyasındadır. Hata kaydında dosya yolları geçebilir; birine göndermeden önce bak.
- Sistemde değiştirdikleri, hepsi yalnız senin kullanıcı hesabında: yukarıdaki iki yer, bildirimlerin adı ve simgesi (`HKCU\Software\Classes\AppUserModelId\AllInOne.App`, `%LOCALAPPDATA%\AllInOne\app.ico`) ve sen açarsan otomatik başlatma kaydı. **Uygulamayı kaldır** hepsini siler.

## Code signing policy

Releases are **not signed yet**. This project intends to apply to the SignPath Foundation program; once accepted, releases will carry: *Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org)*.

- Committers, reviewers and approvers: [abdurrahmanayd1n](https://github.com/abdurrahmanayd1n)
- Release binaries are built only from this repository by [GitHub Actions](.github/workflows/surum.yml), from a version tag.
- Privacy policy: This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it. See [Gizlilik](#gizlilik).
- Optional third-party programs: [FFmpeg](https://ffmpeg.org) and [qpdf](https://qpdf.sourceforge.io), installed by the user and run locally.

## Geliştirme

Kaynak, tek klasörde düz C# dosyalarıdır (C# 5, WinForms döngüsü + WPF pencereleri). Windows ile gelen `csc.exe` derler; Visual Studio ya da .NET SDK gerekmez. `kur.ps1 -Derle` yalnız `bin\AllInOne.exe` dosyasını derler ve `AllInOne.exe --test` ile öz testi çalıştırır. Yeni menü araçları `AllInOne.cs` içindeki `Tools` sınıfına eklenir; arayüz metinleri Türkçe yazılır, İngilizceleri `English.cs` içindedir.

| Dosyalar | Ne yapar |
| --- | --- |
| `AllInOne.cs`, `Menu.cs` | Uygulamanın başlangıcı, Sol Alt kancası, seçili dosyaları bulma, radyal menü ve araç listesi |
| `Images.cs`, `Editor.cs`, `Editor.xaml`, `Presets.cs` | Görsel araçları ve pencereleri |
| `Video.cs`, `VideoWindow.cs`, `VideoEncoders.cs` | FFmpeg ile video araçları, ekran kartı kodlayıcılarını bulma |
| `Pdf.cs`, `PdfWindow.cs` | PDF önizleme, birleştirme ve ayırma |
| `Folders.cs`, `FileSheets.cs`, `Rename.cs`, `Locks.cs` | Klasör, kopya, doğrulama kodu, yeniden adlandırma, "Kim kullanıyor?" |
| `Jobs.cs`, `Hud.cs` | Duraklatılabilir ve geri alınabilir işlemler, ekranın altındaki kart |
| `Snip.cs`, `Screen.cs`, `Record.cs`, `Sound.cs`, `Scroll.cs`, `PinShot.cs` | Ekran görüntüsü, kayıt, ses, kayan görüntü, sabitlenen parça |
| `Reader.cs`, `Table.cs`, `TableWindow.cs` | Görselden ve ekrandan metin ve tablo |
| `Preview.cs`, `Preview.xaml` | Alt+Space önizleme |
| `ColorPicker.cs`, `Paste.cs`, `Pin.cs` | Renk seçici, düz yapıştırma, pencereyi üstte tutma |
| `Settings.cs`, `Shortcuts.cs`, `Lang.cs`, `English.cs` | Ayarlar, kısayollar, arayüz dili |
| `Toast.cs`, `Log.cs`, `Uninstall.cs`, `Version.cs` | Bildirimler, hata kaydı, kaldırma, sürüm bilgisi |
| `Tests.cs` | Öz test |

GitHub Actions iş akışları (`.github/workflows`):

- **Uyumluluk:** her gönderimde Windows Server 2022 ve en yeni Windows'ta derler, öz testi çalıştırır ve uygulamayı açıp hata yazmadan ayakta kaldığını doğrular. Ayrı bir iş FFmpeg kurup video araçlarını gerçek dosyalarla dener.
- **Sürüm:** `v1.3` gibi bir etiket gönderilince exe'yi derler, sınar ve sürüm olarak yayımlar. Etiket, `Version.cs` içindeki sürümle aynı olmalıdır; sürüm notu `.github/surum-notu.md` dosyasından alınır.
- **Ekran:** bu sayfadaki ekran görüntülerini gerçek bir Windows masaüstünde, uygulamanın kendi pencerelerinden alır (`.github/ekran/Ekran.cs`). Yayımlanan exe'ye eklenmez.

## In English

All In One is a small Windows tray app. Select files in File Explorer or on the desktop and hold **Left Alt**: a radial menu opens next to the pointer with tools for what you selected (convert, resize, crop and compress pictures; batch-compress videos to H.264 or H.265, on the graphics card when there is one, trim and join them, make GIFs; join or split PDFs; folder sizes, ZIP, duplicate finder, batch rename, checksums). **Alt+Space** previews the selected file, **Alt+S** takes screenshots, recordings, pinned snippets and scrolling captures, **Alt+Q** and **Alt+T** read text and tables from the screen. Every file operation shows a card that can pause it, finish it early or undo it. Originals are never overwritten and nothing leaves the computer. Choose English in **Settings → Language**.

## Lisans

[MIT](LICENSE) © 2026 abdurrahmanayd1n
