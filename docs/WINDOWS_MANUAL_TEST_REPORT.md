# Windows manuel test raporu

**Tarih:** 31.12.2026
**Durum:** Lisanslı DevExpress ve etkileşimli GUI kontrolleri bekliyor. .NET 10 SDK/Windows Desktop Runtime kurulu; standart WinForms çözüm derlemesi başarılı.
Gerçek etkileşimli GUI ekran görüntüsü veya başarı sonucu henüz üretilmedi.

## Test ortamı (kurulum sonrası)

- Windows + .NET 10 SDK + Visual Studio 2026 ve yetkili DevExpress WinForms kurulumu.
- Çözümü uygun DevExpress yapılandırmasıyla derleyin.
- Derleme çıktı klasörünü yeni bir geçici klasöre kopyalayın. Çalışan uygulamanın gerçek veritabanı ve model
  klasörünü değiştirmeyin. Kopyadaki appsettings.json dosyasında ConnectionStrings:Default değerini
  `Data Source=<geçici-klasör>/manual-test.db` ve Ai:ModelDirectory değerini
  `<geçici-klasör>/models` olarak ayarlayın. Gerçek kullanıcı verilerini kullanmayın.
- Uygulamayı yalnız geçici kopyadan açın; veritabanının bu klasörde oluşturulduğunu doğrulayın.
- Aşağıdaki testlere gözlenen sonucu, gerekirse ekran görüntüsü veya hata metnini ekleyin.

| No | Test | Beklenen davranış | Gerçek sonuç |
|---|---|---|---|
| 1 | Başlatma | Pencere açılır, migration ve örnek veri hazırlanır | Çalıştırılmadı |
| 2 | Dashboard | Sayılar ve grafikler gerçek test kayıtlarıyla uyuşur | Çalıştırılmadı |
| 3 | Daire oluşturma | Benzersiz numara, kat, durum kaydedilir | Çalıştırılmadı |
| 4 | Daire düzenleme | Değişiklik kaydedilir ve liste yenilenir | Çalıştırılmadı |
| 5 | Daire silme | Bağımlı kayıt varsa silme engellenir; uygun kayıt onayla silinir | Çalıştırılmadı |
| 6 | Sakin oluşturma | Geçerli ad, telefon, e-posta, daire kaydedilir | Çalıştırılmadı |
| 7 | Sakin düzenleme | Bilgiler güncellenir | Çalıştırılmadı |
| 8 | Sakin silme | Bağlı talepler için kural korunur | Çalıştırılmadı |
| 9 | Daire atama | Sakin yeni geçerli daireye atanır | Çalıştırılmadı |
| 10 | Talep oluşturma | Geçerli başlık, açıklama, kategori, öncelik ve ilişkiler kaydedilir | Çalıştırılmadı |
| 11 | Talep düzenleme | Alanlar güncellenir, durum kuralları korunur | Çalıştırılmadı |
| 12 | Durum değişimi | Geçerli geçiş yapılır, geçersiz geçiş reddedilir | Çalıştırılmadı |
| 13 | Arama ve filtre | Sorguya uyan kayıtlar listelenir | Çalıştırılmadı |
| 14 | AI sınıflandırma | Gerçek ML.NET tahmini ve güven bilgisi gösterilir | Çalıştırılmadı |
| 15 | AI önerisini değiştirme | Manuel seçim korunur ve override kaydedilir | Çalıştırılmadı |
| 16 | Raporlar | Kategori, öncelik ve durum dağılımları test verisiyle uyuşur | Çalıştırılmadı |
| 17 | CSV | Dosya oluşur ve içerik kayıtlarla uyuşur | Çalıştırılmadı |
| 18 | DevExpress grid | Gerçek GridControl/GridView, seçim, sıralama ve arama çalışır | Çalıştırılmadı |
| 19 | Doğrulama | Boş/geçersiz veriye Türkçe hata gösterilir | Çalıştırılmadı |
| 20 | İstisna | İş kuralı/teknik hata kullanıcıya kontrollü bildirilir | Çalıştırılmadı |
| 21 | Kalıcılık | Kapatıp açınca test kayıtları korunur | Çalıştırılmadı |

## Kanıt

Bu aşamada hiçbir manuel test başarılı veya başarısız olarak işaretlenmedi: test çalıştırılamadı.
Ekran görüntüleri yalnız gerçek çalışan uygulamadan çekilecek; rapor/screenshots/ klasörüne eklenecek.


## 30.12.2026 - bağımsız başlangıç denemesi

Standart WinForms kaynaklarından, önceki bağımlılık DLL'leriyle oluşturulan önizleme uygulaması geçici veritabanıyla başlatıldı. Migration ve örnek veri doğrulandı; uygulama başlangıç günlüğü kaydedildi. Görsel/pencere etkileşimi ve lisanslı DevExpress modu doğrulanmadığı için yukarıdaki manuel senaryoların durumu değişmedi.


## 31.12.2026 önizleme penceresi

Ayrı test klasöründeki standart WinForms önizlemesi etkileşimli olarak başlatıldı. Başlatılan süreç 5 sn sonra çalışıyordu, MainWindowHandle 3018196 ve pencere başlığı standart WinForms olarak gözlendi. Kullanıcının masaüstü otomasyon erişimi onaylanmadığından gerçek pencere görseli, tıklama ve CRUD testi doğrulanmadı. Lisanslı DevExpress değildir. Gerçek ekran görüntüsü üretilmedi.
