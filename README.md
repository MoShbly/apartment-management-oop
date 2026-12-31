# Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi

*AI-Assisted Apartment Maintenance and Request Management System*
> **Windows teslim durumu (31.12.2026):** .NET 10 SDK ve GitHub CLI kurulu.
> Güncel standart WinForms çözümünün 10 projesi restore ve build işlemlerini tamamladı (0 uyarı, 0 hata);
> dört güncel test projesinde 379/379 test geçti. İzole DemoConsole senaryosu, AI tahmini ve CSV dışa aktarma başarılı.
> Resmi DevExpress 26.2.3 deneme lisansı ile güncel 10 proje derlendi (0 hata, 1 beklenen DX1000 uyarısı); 379/379 test başarılı. Gerçek DevExpress GUI, AI tahmini ve CSV dışa aktarma doğrulandı. Visual Studio 2026 bekliyor. Geliştirme sürümü [özel GitHub deposuna](https://github.com/MoShbly/apartment-management-oop) yüklendi ve doğrulandı.
> Standart WinForms önizlemesi DevExpress şartını karşılamaz.
> [Ortam denetimi](docs/WINDOWS_ENVIRONMENT_AUDIT.md) · [Windows test raporu](docs/WINDOWS_MANUAL_TEST_REPORT.md) · [GitHub teslimi](docs/GITHUB_SETUP_AND_SUBMISSION.md).


Nesne Yönelimli Programlama (OOP) dersi dönem projesi. C# / .NET 10 ile yazılmış, katmanlı bir masaüstü
uygulamasıdır. Uygulama bir apartmanın **dairelerini**, **sakinlerini** ve **arıza/bakım taleplerini**
yönetir. Talep açıklaması yazıldığında **yerel bir makine öğrenmesi modeli** (ML.NET) talebin kategorisini
ve önceliğini önerir. Son kararı her zaman kullanıcı verir.

> **Dönem projesi föyü:** 30.12.2026 tarihinde dört sayfalık gerçek PDF incelendi. DevExpress, GitHub,
> yapay zekâ, yazılı rapor ve canlı demo zorunludur. Teslim ölçütleri ve güncel eksikler:
> [docs/FOY_GUNCEL_TESLIM_DENETIMI.md](docs/FOY_GUNCEL_TESLIM_DENETIMI.md).

---

## Özellikler

- **Daireler:** ekle, listele, ara, güncelle, sil, durum değiştir (Boş / Dolu / Bakımda). Aynı daire numarası
  iki kez eklenemez ("a-1" ile "A-1" aynı sayılır).
- **Sakinler:** ekle, listele, Türkçe karakterden bağımsız arama ("sahin" = "Şahin"), güncelle, sil. Telefon
  numarası doğrulanır ve normalize edilir ("+90 555 000 99 99" → "0555 000 99 99").
- **Arıza talepleri:** oluştur, filtrele (kategori / öncelik / durum / metin), güncelle, durum değiştir.
  Geçerli durum geçişleri: Beklemede → İşlemde → Tamamlandı, ayrıca İptal. Kapanmış talep değiştirilemez.
- **Yapay zeka önerisi:** açıklamadan kategori (Asansör, Elektrik, Su Tesisatı, Temizlik, Güvenlik, Diğer) ve
  öncelik (Düşük, Orta, Yüksek) tahmini, güven yüzdesi ve Türkçe açıklama. Düşük güvende uyarı verir.
  Öneri kabul edilebilir veya değiştirilebilir. Önerilen kategori ve güven değeri kaydedilir.
- **Gösterge paneli ve rapor:** kategori / öncelik / durum dağılımı, açık yüksek öncelikli talepler,
  yapay zeka önerisi kabul oranı, CSV dışa aktarma (`;` ayırıcı, UTF-8 BOM, Türkçe Excel uyumlu).
- **İletişim rehberi:** bina yöneticisi ve sakinler tek listede (çok biçimlilik örneği).
- **Linux doğrulama konsolu (DemoConsole):** tüm iş mantığı WinForms olmadan, Linux'ta komut satırından
  çalıştırılabilir.

## Mimari

```mermaid
graph RL
    Application --> Domain
    Infrastructure --> Domain
    AI --> Application
    Desktop[Desktop / WinForms] --> Application
    Desktop --> Infrastructure
    Desktop --> AI
    DemoConsole --> Application
    DemoConsole --> Infrastructure
    DemoConsole --> AI
```

| Proje | Görev |
|---|---|
| `ApartmentManagement.Domain` | Varlıklar, iş kuralları, istisnalar, depo arayüzleri. Hiçbir pakete bağımlı değildir. |
| `ApartmentManagement.Application` | Kullanım senaryoları (servisler), DTO'lar, doğrulayıcılar |
| `ApartmentManagement.Infrastructure` | EF Core + SQLite, depolar, Unit of Work, migration, örnek veri |
| `ApartmentManagement.AI` | ML.NET sınıflandırıcı, eğitim, Türkçe veri seti |
| `ApartmentManagement.Desktop` | WinForms arayüzü (yalnızca Windows'ta çalışır) |
| `ApartmentManagement.DemoConsole` | Linux'ta çalışan komut satırı arayüzü (aynı servisler) |

Ayrıntı: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Teknolojiler

| Teknoloji | Sürüm |
|---|---|
| .NET SDK / hedef çatı | 10.0.405 / `net10.0`, Desktop: `net10.0-windows` |
| C# | `LangVersion latest`, Nullable açık |
| Windows Forms | .NET 10 ile gelen sürüm |
| Entity Framework Core + SQLite | 10.0.16 |
| Microsoft.Extensions.DependencyInjection / Configuration.Json | 10.0.16 |
| ML.NET (`Microsoft.ML`) | 5.0.1 |
| xUnit / Microsoft.NET.Test.Sdk | 2.9.3 / 17.14.1 |
| dotnet-ef (yerel araç) | 10.0.16 |

DevExpress yapılandırması resmi 26.2.3 paketleri ve deneme lisansı ile restore, derleme ve çalışma açısından doğrulandı.

## OOP kavramları (özet)

| Kavram | Örnek | Dosya |
|---|---|---|
| Kapsülleme | `private set`, doğrulayan kurucular, `ChangeStatus` | `src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs` |
| Kalıtım | `BaseEntity` → `Person` → `Resident` / `BuildingManager` | `src/ApartmentManagement.Domain/Entities/` |
| Soyutlama | `abstract Person.GetRoleDescription()`, arayüzler | `src/ApartmentManagement.Domain/Entities/Person.cs` |
| Çok biçimlilik | `override GetRoleDescription()`, `List<Person>` rehberi | `src/ApartmentManagement.Application/Services/ContactDirectoryService.cs` |
| Arayüzler | `IRepository<T>`, `IUnitOfWork`, `IRequestClassificationService` | `src/ApartmentManagement.Domain/Interfaces/` |
| Değer nesnesi | `PhoneNumber` | `src/ApartmentManagement.Domain/ValueObjects/PhoneNumber.cs` |
| İstisna hiyerarşisi | `DomainException` ve alt sınıfları | `src/ApartmentManagement.Domain/Exceptions/` |
| Bağımlılık enjeksiyonu | Kurucu ile enjeksiyon, `AddApplication()` vb. | `src/ApartmentManagement.DemoConsole/CompositionRoot.cs` |

Tam eşleme, kod örnekleri ve sunum soruları: [docs/OOP_CONCEPTS.md](docs/OOP_CONCEPTS.md).

## Veritabanı (özet)

SQLite dosyası, EF Core code-first, tek migration (`20261219173040_InitialCreate`). Tablolar: `Apartments`,
`People` (TPH: `PersonType` = `Resident` / `BuildingManager`), `MaintenanceRequests`. İlişkiler: Daire 1-N
Sakin, Sakin 1-N Talep, Daire 1-N Talep. Silme kısıtlı (`Restrict`). İlk açılışta uydurma Türkçe örnek
veri eklenir (8 daire, 10 sakin, 1 yönetici, 12 talep). Ayrıntı: [docs/DATABASE.md](docs/DATABASE.md).

## Yapay zeka akışı

1. Kullanıcı açıklamayı yazar ("15. katta asansör çalışmıyor ve kapısı açılmıyor.").
2. `MlNetRequestClassificationService` metni normalize eder (Türkçe karakter katlama). Ardından iki ayrı
   ML.NET modeli çalışır: `FeaturizeText` (kelime + karakter n-gram) + `SdcaMaximumEntropy`.
3. Sonuç: **Asansör (%99,9)**, öncelik **Yüksek (%95,1)** ve Türkçe bir açıklama (gerçek çıktı).
4. Kullanıcı kabul eder veya değiştirir. `AiSuggestedCategory`, `AiConfidence` ve `IsAiSuggestionOverridden`
   kaydedilir.

Model ilk kullanımda pakete gömülü veri setinden (292 elle yazılmış örnek) eğitilir ve diske kaydedilir.
Ölçülen değerler (ayrılmış %20 test verisi): kategori doğruluğu %87,8, öncelik doğruluğu %63,3. Anahtar
kelime kuralı yoktur, ücretli API yoktur, internet gerekmez. Ayrıntı ve sınırlamalar:
[docs/AI_CLASSIFICATION.md](docs/AI_CLASSIFICATION.md).

## Kurulum

Komut satırı için **.NET 10 SDK**, teslim edilecek Windows arayüzü için ayrıca uyumlu Visual Studio ve yetkili DevExpress kurulumu gerekir. Ayrıntılı adımlar ve sorun giderme:
[docs/INSTALLATION.md](docs/INSTALLATION.md).

```bash
git clone <depo-adresi> ApartmentManagement
cd ApartmentManagement
dotnet tool restore
dotnet restore
dotnet build
```

- **Linux:** .NET SDK'yı `dotnet-install.sh` ile kullanıcı klasörüne kurabilirsiniz (sudo gerekmez).
  Desktop projesi derlenir ama **çalıştırılamaz**. DemoConsole kullanın.
- **Windows:** Visual Studio 2026 (18.0+) (".NET masaüstü geliştirme" iş yükü).

## Çalıştırma

### DemoConsole (Linux ve Windows)

```bash
dotnet run --project src/ApartmentManagement.DemoConsole -- init        # veritabanı + örnek veri
dotnet run --project src/ApartmentManagement.DemoConsole -- dashboard
dotnet run --project src/ApartmentManagement.DemoConsole -- requests --status Beklemede --priority High
dotnet run --project src/ApartmentManagement.DemoConsole -- classify "Bodrum katta su borusu patladı"
dotnet run --project src/ApartmentManagement.DemoConsole -- report
dotnet run --project src/ApartmentManagement.DemoConsole -- export-csv talepler.csv
dotnet run --project src/ApartmentManagement.DemoConsole -- demo        # uçtan uca senaryo
dotnet run --project src/ApartmentManagement.DemoConsole -- help
```

Gerçek veritabanına dokunmadan denemek için `--db` ve `--models` seçeneklerini kullanın:

```bash
./scripts/run-demo.sh --db ./demo/demo.db --models ./demo/models      # Linux
.\scripts\run-demo.ps1 --db .\demo\demo.db --models .\demo\models     # Windows (DOĞRULANMADI)
```

Çıkış kodları: `0` başarılı, `1` iş kuralı hatası, `2` kullanım hatası, `3` beklenmeyen hata.

### Desktop (yalnızca Windows)

```powershell
dotnet run --project src/ApartmentManagement.Desktop
```

Visual Studio'da `ApartmentManagement.Desktop` projesini başlangıç projesi yapıp F5'e de basabilirsiniz.
**Güncel DevExpress Desktop derlemesi ve seçili etkileşimli GUI senaryoları Windows üzerinde başarılıdır.** Resmi deneme lisansı 30.01.2027 tarihine kadar geçerlidir.

Varsayılan dosya konumları:

| | Windows | Linux |
|---|---|---|
| Veritabanı | `%LOCALAPPDATA%\ApartmentManagement\apartment_management.db` | `~/.local/share/ApartmentManagement/apartment_management.db` |
| ML modelleri | `%LOCALAPPDATA%\ApartmentManagement\MLModels\` | `~/.local/share/ApartmentManagement/MLModels/` |

## Test

```bash
./scripts/build-and-test.sh          # restore + tool restore + build + test (Linux)
dotnet test                           # yalnızca testler
dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~PolymorphismTests"
```

Güncel Windows test sonucu (31.12.2026, .NET SDK 10.0.405, VSTest 18.7.1): **379 test geçti, 0 başarısız, 0 atlanan**. Dağılım: Domain 119, Application 87,
Infrastructure 81, AI 92. Ayrıntı: [docs/TESTING.md](docs/TESTING.md).


### Zorunlu DevExpress yapılandırması (Windows)

DevExpress WinForms deneme/lisans kurulumu ve resmi NuGet kaynağı yapılandırıldıktan sonra, kurulu
tam paket sürümünü kullanın (25.2 veya sonrası .NET 10 desteği; en güncel uyumlu sürümü seçin):

    .\scripts\validate-windows-devexpress.ps1 -DevExpressVersion <kurulu-tam-surum> -LaunchIsolated

Bu betik DevExpress modunu açıkça etkinleştirir, restore/build/test yapar ve isteğe bağlı olarak ayrı
test veritabanıyla uygulamayı açar. DevExpress restore/build/test ve izole GUI açılışı gerçek Windows ortamında doğrulandı.
DevExpress içermeyen yalın dotnet build derlemesi teslim şartını karşılamaz.

## Ekran Görüntüleri

Aşağıdaki ilk yedi gerçek Windows görüntüsü standart WinForms önizlemesidir. Güncel DevExpress deneme sürümüne ait sekiz gerçek ekran görüntüsü [rapor klasöründe](report/screenshots) bulunmaktadır: [Dashboard](report/screenshots/09-devexpress-dashboard.jpg), [AI önerisi](report/screenshots/12-devexpress-ai.jpg), [Raporlar](report/screenshots/13-devexpress-reports.jpg).

| Ekran | Görüntü |
|---|---|
| Gösterge Paneli | [01-dashboard](report/screenshots/01-dashboard.jpg) |
| Daireler | [02-apartments](report/screenshots/02-apartments.jpg) |
| Sakinler | [03-residents](report/screenshots/03-residents.jpg) |
| Arıza Talepleri | [04-maintenance-requests](report/screenshots/04-maintenance-requests.jpg) |
| AI Sınıflandırma | [05-ai-classification](report/screenshots/05-ai-classification.jpg) |
| Raporlar | [06-reports](report/screenshots/06-reports.jpg) |
| Rehber (OOP) | [07-contacts](report/screenshots/07-contacts.jpg) |

## Belgeler

| Belge | İçerik |
|---|---|
| [docs/REQUIREMENTS_COMPLIANCE.md](docs/REQUIREMENTS_COMPLIANCE.md) | Gereksinim uyum tablosu |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Katmanlar, bağımlılık kuralları, mimari kararlar |
| [docs/OOP_CONCEPTS.md](docs/OOP_CONCEPTS.md) | OOP kavramı → sınıf/dosya eşlemesi, sunum soruları |
| [docs/DATABASE.md](docs/DATABASE.md) | Şema, ilişkiler, migration, yedekleme |
| [docs/AI_CLASSIFICATION.md](docs/AI_CLASSIFICATION.md) | Algoritma, veri seti, metrikler, örnek tahminler |
| [docs/TESTING.md](docs/TESTING.md) | Test stratejisi ve çalıştırma |
| [docs/INSTALLATION.md](docs/INSTALLATION.md) | Kurulum ve sorun giderme |
| [docs/DEMO_GUIDE.md](docs/DEMO_GUIDE.md) | 10–15 dakikalık sunum senaryosu |
| [docs/PROJECT_STATUS.md](docs/PROJECT_STATUS.md) | Tamamlanma kontrol listesi, kalan işler |
| [docs/FINAL_HANDOFF.md](docs/FINAL_HANDOFF.md) | **Son devir belgesi: başlangıç noktası** (durum, korunan sözleşmeler, UI görevleri, DevExpress planı, GitHub komutları) |
| [docs/UI_HANDOFF.md](docs/UI_HANDOFF.md) | Arayüz devir belgesi |
| [docs/UI_TASKS.md](docs/UI_TASKS.md) | Arayüz geliştiricisi için görev listesi |
| [docs/QA_REPORT.md](docs/QA_REPORT.md) | Kalite ve güvenlik incelemesi |

## Güncel proje durumu

- 31.12.2026: Windows standart WinForms çözümü 10 projede 0 hata/uyarı ile derlendi; 379/379 test başarılı.
- Gerçek GUI açıldı; daire ekleme, düzenleme, arama, AI önerisi ve rapor ekranı gözlendi. [Manuel test raporu](docs/WINDOWS_MANUAL_TEST_REPORT.md).
- Resmi DevExpress 26.2.3 paketleri restore edildi; gerçek assembly metadata ile 39 kaynakta semantik hata yok. Resmi deneme ile DevExpress derleme ve çalışma testi başarılı; Visual Studio 2026 kurulumu bekliyor.
- Özel GitHub deposu: https://github.com/MoShbly/apartment-management-oop. Öğretim elemanına erişim verilmelidir.

## Üniversite teslim belgeleri

**Muhammed Elşibli — 220541609**  
Fırat Üniversitesi, Teknoloji Fakültesi, Yazılım Mühendisliği Bölümü — Nesne Tabanlı Programlama.

- [Proje raporu (PDF)](report/Proje_Raporu.pdf) ve [düzenlenebilir DOCX](report/Proje_Raporu.docx)
- [Sunum konuşma metni](report/Sunum_Konusma_Metni_TR.md) ve [örnek sorular](report/Hoca_Sorulari_ve_Cevaplari_TR.md)
- [Windows teslim durumu](docs/WINDOWS_DELIVERY_STATUS.md)

## Lisans

[MIT](LICENSE). Telif satırı `Copyright (c) 2026 Apartman Yönetim Sistemi Proje Ekibi` olarak yazıldı.
Öğrenci kendi adını yazmak isterse `LICENSE` dosyasındaki bu satırı değiştirebilir. Dersin lisans konusunda
bir kuralı varsa ona uyulmalıdır.

Örnek verilerdeki tüm kişi adları, telefonlar ve e-postalar **uydurmadır**.
