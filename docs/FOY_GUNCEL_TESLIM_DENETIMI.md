# Dönem Projesi Föyü — Güncel Teslim Denetimi

Tarih: 30.12.2026
Kaynak: Öğrencinin sağladığı dört sayfalık Donem_Projesi_Foyu.pdf (proje üst klasöründe). Bu belge, önceki metin kopyasından farklı olarak gerçek PDF üzerinden kontrol edildi.

## Zorunlu teslim kalemleri

| Föy maddesi | Kanıt / güncel durum | Sonraki adım |
|---|---|---|
| §1, §8 Bireysel proje ve akademik dürüstlük | Kullanıcı, projenin Muhammed Elşibli'ye ait bireysel proje olduğunu ve diğer öğrencinin ayrı proje hazırladığını açıkladı. | AI kullanımını raporda belirtin. Git geçmişini değiştirmeyin. |
| §2.1 Visual Studio 2026 ve C# Windows Forms | .NET 10 SDK 10.0.405, Windows Desktop Runtime 10.0.16 kurulu. C# WinForms kaynakları mevcut. VS 2026 kullanımı henüz doğrulanmadı. | VS 2026 ile gerçek çözümü açın ve derleyin. |
| §2.2 DevExpress zorunlu | XtraForm, GridControl/GridView, form kontrolleri, AccordionControl ve ChartControl için koşullu kaynak entegrasyonu hazır; lisanslı derleme henüz doğrulanmadı. | Resmî deneme ve paket geri yükleme. Standart WinForms önizlemesi şartı karşılamaz. |
| §2.3 Veritabanı | SQLite + EF Core, üç ilişkili iş tablosu. InitialCreate migration. | Gerçek GUI ile CRUD ve veritabanı kalıcılığı kontrolü. |
| §2.4 GitHub | 12 yerel commit, README ve MoShbly hesabı kullanıcı tarafından teyit edildi. Uzak depo henüz yok. | Kullanıcının isteğiyle nihai doğrulamadan sonra özel depo ve öğretim elemanı erişimi. |
| §2.5 Yapay zekâ zorunlu | ML.NET kategori/öncelik sınıflandırma; gerçek DemoConsole çıktısı mevcut. | Lisanslı GUI üzerinden öneri üretimi ve elle değiştirme demo testi. |
| §3 OOP | Sınıflar, private set, Person kalıtımı, GetRoleDescription override, IRepository<T>, Dictionary, LINQ, istisna yönetimi ve katman ayrımı kaynakta mevcut. | Öğrenci örnekleri açıklayabilmeli. |
| §5 Asgari kapsam | Daire/sakin/talep CRUD, ilişkisel veri, doğrulama, Türkçe hata mesajları, rapor/CSV kaynakta yer alıyor. | Güncel lisanslı derleme ve gerçek GUI etkileşimleri. |
| §6.2 Yazılı rapor | Ön rapor sekiz başlığı içerir. Gerçek ekran kanıtı ve GitHub bağlantısı eksik; nihai rapor değildir. | Ekran görüntüleri, gerçek sonuçlar ve depo linkini ekleyin. |
| §6.3 Sunum / canlı demo | Akademik teknik anlatım ve canlı demo akışı yeniden hazırlanıyor. | Demo önceden izole veritabanında prova edilmeli. |

§5'te AI opsiyonel bonus olarak anılsa da §2.5 ve §7 açıkça zorunlu der; bu nedenle zorunlu kabul edilmiştir.

## Föydeki değerlendirme rubriği (s. 4)

| Ölçüt | Puan |
|---|---:|
| İşlevsellik ve tamlık | 25 |
| OOP ilkeleri ve kod kalitesi | 20 |
| Veritabanı tasarımı ve entegrasyonu | 15 |
| DevExpress arayüz kalitesi | 10 |
| GitHub kullanımı | 10 |
| Yazılı rapor | 10 |
| Sunum / canlı demo | 10 |
| Toplam | 100 |
| Yapay zekâ entegrasyonu (zorunlu, ek) | +10 |

Bu tablo hocanın rubriğidir; proje için not tahmini veya tamamlanma yüzdesi değildir.

## Doğrulanmış test sınırları

- Önceki derlenmiş Windows test DLL'leri: 379/379 başarılı (Domain 119, Application 87, Infrastructure 81, AI 92). Güncel tam çözümün yeniden derlemesi değildir.
- Güncel Domain ve önceki bağımlılık DLL'leriyle bağımsız standart WinForms önizlemesi 0 hata ile derlendi; izole veritabanı başlatıldı.
- Önceki derlenmiş DemoConsole Windows uçtan uca denemesi tamamlandı.
- Tam restore, build, test, lisanslı DevExpress ve öğretim elemanına erişimli GitHub deposu tamamlanmadan teslim hazır sayılmaz.

## 31.12.2026 — Güncel durum (önceki denetimlerin yerine geçer)
- .NET SDK 10.0.405 ve WindowsDesktop Runtime 10.0.16 kurulu; Visual Studio 2022 mevcut, 2026 ve yetkili DevExpress kurulumu bekliyor.
- Standart WinForms yapılandırmasında güncel 10 proje restore/build başarılı, 0 hata ve 0 uyarı.
- Dört güncel test projesi VSTest ile çalıştırıldı: 119 + 87 + 81 + 92 = 379/379 başarılı, 0 başarısız, 0 atlanan.
- Güncel DemoConsole, izole SQLite ve model dosyalarıyla 11 adımlı gösterimi tamamladı; AI tahmini ve 12 kayıtlık CSV dışa aktarma başarılı.
- Lisanslı DevExpress modu ve etkileşimli GUI henüz doğrulanmadı; gerçek ekran görüntüleri bekliyor.
- Özel geliştirme sürümü https://github.com/MoShbly/apartment-management-oop adresine yüklendi. GitHub API üzerinden MoShbly sahipliği ve PRIVATE görünürlük, Git ile uzak ve yerel commit SHA eşitliği doğrulandı. İlk 12 commit korundu; öğretim elemanı erişim daveti bekliyor.

## 31.12.2026 — Resmi DevExpress deneme sürümü (güncel)

- DevExpress 26.2.3 resmi deneme kurulumu ve lisans doğrulandı. Arayüzde deneme bitişi 30.01.2027 gösterildi. Lisans dosyası ve DevExpress binary dosyaları depoya eklenmez.
- Güncel çözümün 10 projesi restore/build başarılı: 0 hata, 1 beklenen DX1000 deneme uyarısı (lisans yok hatası DX1001 görülmedi). `System.IO` için üç masaüstü kaynak dosyasında açık using eklendi.
- Dört güncel test projesi: Domain 119, Application 87, Infrastructure 81, AI 92; 379/379 başarılı, 0 başarısız, 0 atlanan.
- İzole SQLite ile gerçek DevExpress ana ekranı, 8 başlangıç dairesi, 10 sakin, 12 talep ve 7 açık talep görüldü. DX-DEMO-01 dairesi eklenerek 9 kayıt doğrulandı. Sakinler (10), talepler (12) ve rehber (10 sakin + 1 yönetici) listelendi.
- Mevcut asansör talebinde AI ile Öner: Asansör %100 ve Yüksek %90 (ekranda yuvarlanmış tahmin güveni). Düzenleme kaydedilmeden kapatıldı. Yeni talep kaydı oluşturma testi tamamlanmadı.
- Rapor ekranı: 12 talep, 4 AI önerisi, 1 değiştirilen öneri, %75 kategori kabulü ve 4 açık/yüksek öncelik. GUI CSV Dışa Aktar başarıyla tamamlandı; dosya UTF-8 BOM, noktalı virgül ayırıcı, 13 sütun ve 12 veri satırı içeriyor. Veritabanında 9 daire ve 12 talep doğrulandı.
- `report/screenshots/08-devexpress-trial.jpg` ile `15-devexpress-contacts.jpg` arasındaki sekiz gerçek DevExpress ekranı, önceki 7 standart WinForms kanıtından ayrıdır. Raporun Ek A bölümünde yer alır.
- Sakin/talep CRUD işlemlerinin bütünü, silme ve durum geçişleri GUI üzerinde ayrıca doğrulanmış değildir. Visual Studio 2026 henüz kurulu değil (Visual Studio 2022 17.12 mevcut); derleme .NET 10 SDK ile tamamlandı. Öğretim elemanına özel GitHub deposu erişimi sağlanmalıdır.

