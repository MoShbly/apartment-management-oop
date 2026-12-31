# Windows manuel test raporu

**Tarih:** 31.12.2026  
**Ortam:** .NET SDK 10.0.405, Windows Desktop Runtime 10.0.16, standart WinForms, izole SQLite veritabanı. DevExpress etkin değil. Tüm kişi bilgileri sentetiktir.

| Test | Gerçek gözlem |
|---|---|
| Başlatma / dashboard | Başarılı. İlk açılışta 8 daire, 10 sakin, 12 talep, 7 açık talep; DEMO-TEST eklenince daire sayısı 9. |
| Daire oluşturma | Başarılı. DEMO-TEST kaydı 1. katta oluşturuldu. |
| Daire düzenleme ve arama | Başarılı. Kat 2 olarak güncellendi, DEMO-TEST araması tek doğru kaydı gösterdi. |
| Daire silme | GUI üzerinde doğrulanmadı; servis testleri ayrıdır. |
| Sakinler ekranı | Başarılı. 10 örnek sakin ve daireleri görüntülendi. |
| Sakin oluşturma/düzenleme/silme/atama | GUI üzerinde ayrıca doğrulanmadı. |
| Talepler ekranı | Başarılı. 12 kayıt, filtre seçenekleri, seçili açıklama ve düzenleme formu görüntülendi. |
| Talep oluşturma/silme/durum geçişi | GUI üzerinde ayrıca doğrulanmadı; servis testleri ve konsol akışı ayrı kanıttır. |
| AI önerisi | Başarılı. Asansör metni için gerçek ML.NET tahmini: Asansör %100, Yüksek %90 (yuvarlanmış güven). |
| AI önerisi değiştirme | Son ekran görüntüsünde iki değiştirilmiş kayıt gözlendi; kayıt düzenleme akışının tamamı bu kontrol kapsamında yürütülmedi. |
| Rapor ekranı | Başarılı. Son görüntüde 12 talep, 4 AI önerisi, 2 değiştirilen öneri, %50 kategori kabul oranı ve 3 açık yüksek öncelikli talep. |
| CSV | GUI dışa aktarma diyaloğu açıldı; dosya kaydedilmedi. Güncel DemoConsole CSV dışa aktarma 12 kayıtla başarılı. |
| Rehber | Başarılı. 10 sakin + 1 yönetici farklı Person rol açıklamalarıyla gösterildi. |
| DevExpress GridControl/ChartControl | Lisanslı runtime doğrulaması bekliyor. |
| GUI doğrulama/istisna/yeniden başlatma kalıcılığı | Bu manuel kontrol kapsamında ayrı ayrı doğrulanmadı. |

## Gerçek ekran görüntüleri

[report/screenshots](../report/screenshots) altında yedi özgün JPEG pencere görüntüsü vardır. Hepsinde standart WinForms modu kullanılmıştır; DevExpress kanıtı değildir. Tüm ekranlar ayrı test verileriyle açılmıştır. Tablo sütunlarının bir kısmı 1098×800 pencere genişliğinde kısalır ve yatay kaydırma gerekebilir; düzenleme formunun alt alanları dikey kaydırmayla erişilir.

## DevExpress kaynak incelemesi

Resmi DevExpress 26.2.3 NuGet paketleri indirildi ve restore edildi. USE_DEVEXPRESS koşulu ve gerçek resmi assembly metadata referanslarıyla bağımsız Roslyn semantik incelemesi: 39 kaynak dosyası, 291 referans, 0 hata. Bu inceleme lisanslı derleme veya runtime testi değildir. Resmi deneme/lisans dosyası ve Visual Studio 2026 doğrulaması gereklidir.

## 31.12.2026 — Resmi DevExpress deneme sürümü (güncel)

- DevExpress 26.2.3 resmi deneme kurulumu ve lisans doğrulandı. Arayüzde deneme bitişi 30.01.2027 gösterildi. Lisans dosyası ve DevExpress binary dosyaları depoya eklenmez.
- Güncel çözümün 10 projesi restore/build başarılı: 0 hata, 1 beklenen DX1000 deneme uyarısı (lisans yok hatası DX1001 görülmedi). `System.IO` için üç masaüstü kaynak dosyasında açık using eklendi.
- Dört güncel test projesi: Domain 119, Application 87, Infrastructure 81, AI 92; 379/379 başarılı, 0 başarısız, 0 atlanan.
- İzole SQLite ile gerçek DevExpress ana ekranı, 8 başlangıç dairesi, 10 sakin, 12 talep ve 7 açık talep görüldü. DX-DEMO-01 dairesi eklenerek 9 kayıt doğrulandı. Sakinler (10), talepler (12) ve rehber (10 sakin + 1 yönetici) listelendi.
- Mevcut asansör talebinde AI ile Öner: Asansör %100 ve Yüksek %90 (ekranda yuvarlanmış tahmin güveni). Düzenleme kaydedilmeden kapatıldı. Yeni talep kaydı oluşturma testi tamamlanmadı.
- Rapor ekranı: 12 talep, 4 AI önerisi, 1 değiştirilen öneri, %75 kategori kabulü ve 4 açık/yüksek öncelik. GUI CSV Dışa Aktar başarıyla tamamlandı; dosya UTF-8 BOM, noktalı virgül ayırıcı, 13 sütun ve 12 veri satırı içeriyor. Veritabanında 9 daire ve 12 talep doğrulandı.
- `report/screenshots/08-devexpress-trial.jpg` ile `15-devexpress-contacts.jpg` arasındaki sekiz gerçek DevExpress ekranı, önceki 7 standart WinForms kanıtından ayrıdır. Raporun Ek A bölümünde yer alır.
- Sakin/talep CRUD işlemlerinin bütünü, silme ve durum geçişleri GUI üzerinde ayrıca doğrulanmış değildir. Visual Studio 2026 henüz kurulu değil (Visual Studio 2022 17.12 mevcut); derleme .NET 10 SDK ile tamamlandı. Öğretim elemanına özel GitHub deposu erişimi sağlanmalıdır.

