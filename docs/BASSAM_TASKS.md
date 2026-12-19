# Bassam İçin Görev Listesi (UI Developer Tasks)

**Tarih:** 2026-12-19 · **Hazırlayan:** proje ekibi · **Ana referans:** `docs/UI_HANDOFF.md` (ekranlar, DTO'lar,
kapsam kuralı, hata deseni, DevExpress notları)

Merhaba Bassam. İş mantığı, veritabanı ve yapay zeka hazır ve test edildi (379 test). WinForms arayüzü yazıldı ve
**derleniyor**, ama **hiç çalıştırılmadı**: geliştirme Linux'ta yapıldı. Senin ilk işin Windows'ta açıp denemek.

Temel kural: **arayüzde iş kuralı veya veritabanı kodu yazma.** Her şey `ServiceRunner` üzerinden `I*Service`
arayüzleriyle yapılır (`docs/UI_HANDOFF.md` §8–10). Bir kural eksikse arayüze değil Application/Domain'e eklenmeli,
testiyle birlikte.

---

## 1. Tamamlananlar

| Parça | Dosya(lar) | Durum |
|---|---|---|
| Bileşim kökü, DB başlatma, genel hata yakalayıcılar | `src/ApartmentManagement.Desktop/Program.cs` | Derleniyor, çalıştırılmadı |
| Ana pencere + sol menü | `src/ApartmentManagement.Desktop/MainForm.cs` | Derleniyor |
| Ortak altyapı | `Common/ServiceRunner.cs` (işlem başına DI kapsamı), `UiOperation.cs`, `UiErrorHandler.cs`, `AppLog.cs`, `GridStyler.cs`, `OptionItem.cs` | Derleniyor |
| Ekranlar (`ViewBase`'den türeyen) | `Views/DashboardView`, `ApartmentsView`, `ResidentsView`, `MaintenanceRequestsView`, `ReportsView`, `ContactsView` | Derleniyor |
| Formlar | `Forms/ApartmentEditForm`, `ResidentEditForm`, `RequestEditForm` ("AI ile Öner", "Öneriyi Kabul Et"), `SelectOptionForm` | Derleniyor |
| Kontroller | `Controls/StatCard.cs` | Derleniyor |
| Tüm servisler | `src/ApartmentManagement.Application/Services/` | Test edildi |
| Linux karşılığı (referans davranış) | `src/ApartmentManagement.DemoConsole` | Çalıştırıldı, doğrulandı |

**Referans davranış:** bir ekranın ne göstermesi gerektiğinden emin değilsen aynı veriyi DemoConsole ile gör:
`dotnet run --project src/ApartmentManagement.DemoConsole -- --db .\demo\demo.db requests` (ya da `dashboard`,
`report`, `contacts`, `demo`).

## 2. Hemen yapılabilecekler (servis hazır, sadece arayüz)

| # | İş | Dosya | Kullanılacak servis / veri |
|---|---|---|---|
| R1 | **Raporlar ekranında filtreli CSV dışa aktarma.** Şu an `ReportsView.cs:63` `ExportRequestsCsvAsync()` filtresiz çağrılıyor. Kategori / öncelik / durum ComboBox'ları ve arama kutusu ekle. | `Views/ReportsView.cs` (+ `.Designer.cs`) | `IReportService.ExportRequestsCsvAsync(RequestFilterDto? filter)`. `RequestFilterDto(Category?, Priority?, Status?, SearchText?)`. ComboBox'lar için `MaintenanceRequestsView`'daki "Tümü" + `OptionItem` desenini kullan. |
| R2 | **Sakinler ekranında daireye göre filtre** | `Views/ResidentsView.cs` | `IResidentService.GetByApartmentAsync(int apartmentId)`, daire listesi `IApartmentService.GetAllAsync()` |
| R3 | **"Model Bilgisi" penceresi** (son eğitim metrikleri: doğruluk, LogLoss, sınıf sayıları, eğitim tarihi) | Yeni `Forms/ModelInfoForm.cs` | `IModelTrainingService.GetLastTrainingReportAsync()` (AI projesi, `Training/IModelTrainingService.cs`). DI'da singleton olarak zaten kayıtlı. DemoConsole `train` çıktısı örnek olabilir. |
| R4 | **"Modeli Yeniden Eğit" butonu** (R3 penceresinde, onay sorarak) | `Forms/ModelInfoForm.cs` | `IModelTrainingService.RetrainAsync()`. Uzun sürer: `UiOperation`/`RunSafeAsync` ile meşgul göster. |
| R5 | **Talep listesinde renklendirme** (Yüksek = kırmızımsı, Tamamlandı = gri) | `Views/MaintenanceRequestsView.cs`, `Common/GridStyler.cs` | `MaintenanceRequestDto.Priority`, `Status` (`CellFormatting` olayı) |
| R6 | **Yenilemede seçili satırı koruma** (tüm listelerde; şu an `DataSource = ...ToList()` sonrası seçim kayboluyor) | `Views/*View.cs` | Yenilemeden önce seçili `Id`'yi sakla, sonra o satırı seç |
| R7 | **Alan bazlı hata gösterimi** (`ErrorProvider`). Mesajlar zaten Türkçe `DomainException`'dan geliyor. | `Forms/*EditForm.cs` | Değişiklik gerekmez, sadece gösterim |
| R8 | **Dashboard'dan hızlı geçiş** (örn. "Açık Yüksek Öncelikli" kartına tıklayınca filtreli talep listesi) | `Views/DashboardView.cs`, `MainForm.cs` | `RequestFilterDto(Priority: High, ...)`. Not: "açık" = Beklemede + İşlemde; filtre tek durum alıyor, iki çağrı veya ayrı bir sekme gerekebilir. |

## 3. Arayüz iyileştirmeleri

- Uzun Türkçe metinlerin taşmasını kontrol et ("Kapanmış (tamamlanan veya iptal edilen) bir talep düzenlenemez.").
- %125 / %150 ölçekte yerleşim. Proje `ApplicationHighDpiMode = SystemAware` (csproj). Gerekirse `PerMonitorV2` dene.
- Sekme (Tab) sırası ve Enter/Esc tuşları (`AcceptButton`/`CancelButton`) tüm formlarda.
- Renk paleti (`docs/UI_HANDOFF.md` §11): menü `#252F3F`, aktif `#3465A4`, arka plan `#F0F3F7`.
- Boş liste durumları ("Henüz talep yok"), yükleniyor göstergesi.
- Uygulama simgesi (`ApplicationIcon`) ve pencere başlığı.
- Günlük dosyalarını (`%LOCALAPPDATA%\ApartmentManagement\logs\`) 30 günden eski olanları silerek temizleme
  (`Common/AppLog.cs`). Şu an hiç temizlenmiyor.

## 4. Bekleyen entegrasyonlar (arayüz dışı değişiklik gerektirir; önce ekiple konuş)

| # | İş | Gerekli değişiklik |
|---|---|---|
| P1 | **Düzenlemede alınan AI önerisini saklamak.** Şu an `RequestEditForm` düzenleme kipinde öneri gösterilir ama kaydedilmez. | `UpdateMaintenanceRequestDto` (`src/ApartmentManagement.Application/DTOs/MaintenanceRequestDtos.cs`) AI alanı içermiyor. Alan eklemek + `MaintenanceRequestService.UpdateAsync` + Domain metodu + testler gerekir. |
| P2 | **DevExpress'e geçiş** (yalnızca ödev föyü istiyorsa ve lisans varsa) | Sadece Desktop projesi değişir. Kontrol eşleme tablosu: `docs/UI_HANDOFF.md` §12. Servis çağrıları aynı kalır. |
| P3 | Dashboard'da "açık" filtresi (R8) için çoklu durum filtresi | `RequestFilterDto` tek `Status?` alıyor. Çoklu durum için DTO + depo değişikliği gerekir. |
| P4 | PDF/Excel rapor (yalnızca hoca isterse) | Yeni bir paket ve servis. Şu an yalnızca CSV var. |

## 5. Gerekli testler (Windows'ta, elle) — ÖNCE BUNU YAP

Ortam: Windows 10/11, .NET 10 SDK, Visual Studio 2022 17.14+ veya 2026. Gerçek veritabanını bozmamak için önce
`appsettings.json` içinde `"Default": "Data Source=C:\\Temp\\am-test.db;Foreign Keys=True"` yapabilirsin. İşin
bitince boş bırak.

1. **Derleme ve testler:** `.\scripts\build-and-test.ps1` (bu betik hiç denenmedi; çalışmazsa
   `dotnet build` + `dotnet test`). Beklenen: 0 hata, 379 test geçti.
2. **Açılış:** `dotnet run --project src/ApartmentManagement.Desktop`. Pencere açılmalı, Gösterge Paneli'nde
   8 daire / 10 sakin / 12 talep, Açık 7, Açık yüksek öncelikli 4 görünmeli.
3. **Designer:** Visual Studio'da `.Designer.cs` dosyası olan 12 sınıfı (MainForm, StatCard, 6 ekran, 4 form) tasarımcıda aç. Hata veren
   olursa not al.
4. **Daireler:** ekle ("a-9" → "A-9" olmalı), aynı numarayı tekrar ekle ("Daire zaten kayıtlı: A-9."), düzenle,
   sakini olan daireyi sil (uyarı), durum değiştir.
5. **Sakinler:** "12345" telefonu (uyarı), "+90 555 000 12 34" ("0555 000 12 34" görünmeli), "sahin" araması
   (Şahin'ler bulunmalı), talebi olan sakini sil (uyarı).
6. **Arıza Talepleri:** Yeni → "15. katta asansör çalışmıyor ve kapısı açılmıyor." → "AI ile Öner". Beklenen:
   Asansör ≈ %99,9, Yüksek. "Öneriyi Kabul Et" → Kaydet → listede "Öneri Değişti" boş. Bir talep daha oluştur,
   bu sefer kategoriyi değiştir → işaretli olmalı. "asdkj qwe zxc" → düşük güven uyarısı.
7. **Durum:** Beklemede → İşlemde → Tamamlandı. Sonra tekrar değiştirmeyi dene: bilgi mesajı / uyarı. Tamamlanan
   talebi düzenlemeyi dene: "Kapanmış … düzenlenemez."
8. **Raporlar:** sayılar DemoConsole `report` ile aynı mı? CSV dışa aktar → Excel'de aç (Türkçe karakterler ve
   sütunlar doğru mu?). Salt okunur bir klasöre kaydetmeyi dene → "Dosya Hatası".
9. **Rehber:** Murat Öztürk "Bina Yöneticisi" + sakinler "Daire Sakini".
10. **Hata günlüğü:** beklenmeyen bir hata olursa `%LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log`
    dosyasına bak.
11. **Betikler:** `.\scripts\run-demo.ps1 --db .\demo\demo.db --models .\demo\models` ve
    `.\scripts\reset-database.ps1 -DatabasePath .\demo\demo.db` (önce "h" ile iptal, sonra "e" ile sil).
12. **Ekran görüntüleri:** her ekranın görüntüsünü `docs/images/` klasörüne koy ve `README.md` → "Ekran Görüntüleri"
    tablosunu güncelle.

Sonuçları `docs/PROJECT_STATUS.md` içindeki "DOĞRULANMADI" maddelerine işle. Yalnızca gerçekten denediklerini [x] yap.

## 6. Dikkat edilecekler

- `ServiceRunner` **her işlem için yeni kapsam** açar. Servisi bir alanda (field) saklayıp tekrar kullanma
  (`docs/UI_HANDOFF.md` §9).
- Uzun işlemlerde `RunSafeAsync` kullan: hem meşgul gösterir hem hataları tek tip gösterir.
- Enum'ların Türkçe adları için `EnumDisplayNames` (Domain) kullan. Metinleri arayüzde tekrar yazma.
- Commit atmadan önce `dotnet build` ve `dotnet test` çalıştır.
