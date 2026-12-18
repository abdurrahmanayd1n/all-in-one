**AllInOne.exe** dosyasını indir, kalıcı bir klasöre koy, çift tıkla. Saatin yanında simgesi görünür. Önceki sürümü kullanıyorsan, eski exe'yi kapatıp yenisini aynı yere koyman yeter.

### Bu sürümde

**Toplu video sıkıştırma**
- Farklı klasörlerden istediğin kadar video: saatin yanındaki simgeye sağ tıkla → **Videoları sıkıştır…**
- **H.264** ya da daha küçük dosya için **H.265**; **Hızlı / Dengeli / Yavaş** hız seçimi.
- **Ekran kartıyla hızlandır:** NVIDIA, Intel ya da AMD kodlayıcısı varsa onu kullanır, iki videoyu aynı anda işler; kart videoyu okuyamazsa yalnız kodlamayı kartta yapar, o da olmazsa işlemciye geçer.
- **Kayıt yeri:** videonun yanı ya da seçtiğin bir klasör. Seçimler hatırlanır.

**Radyal menü**
- Fareyle seçim: sol tuşa bas, dilime doğru kaydır, bırak. Ortada bırakmak iptal eder.
- Menü daha hızlı açılır; seçili dilim hafifçe dışa kayar.

**Duraklat, bitir, geri al**
- Her dosya işlemi ekranın altında bir kart açar: ilerleme, kalan süre, duraklat, erken bitir, geri al.
- Son işlemler saatin yanındaki simgenin **Geri al** menüsünden de geri alınır.
- Birden çok görsel aynı anda işlenir; sonuçlar istenirse tek ZIP olarak kaydedilir.

### Bilmen gerekenler

- Windows 11 ya da Windows 10 (22H2), 64 bit.
- Sürüm henüz **imzalı değil**: "bilinmeyen yayıncı" uyarısı çıkabilir (**Ek bilgi → Yine de çalıştır**). **Akıllı Uygulama Denetimi** açık bilgisayarlar engeller. Ayrıntı: [Code signing policy](https://github.com/abdurrahmanayd1n/all-in-one#code-signing-policy).
- Video araçları, ekran kaydı ve WebP için FFmpeg ayrıca kurulmalı: `winget install Gyan.FFmpeg`
- PDF araçları için qpdf gerekir: `winget install QPDF.QPDF`
- Ekran kartıyla sıkıştırma, kartı olmayan test makinelerinde denendi ve işlemciye geçişi doğrulandı; gerçek bir NVIDIA, Intel ya da AMD kartta henüz denenmedi.
- `Alt+S` bazı programlarda kullanılır (Outlook'ta gönder); Ayarlar'dan değiştirebilirsin.
