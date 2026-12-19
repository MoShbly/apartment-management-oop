# Mimari Belgesi (Architecture)

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Son güncelleme:** 2026-12-19

> Not: Hocanın ödev föyü (`Donem_Projesi_Foyu.pdf`) bulunamadığı için mimari, öğrencinin brief'ine
> göre tasarlanmıştır. Ayrıntı: `docs/REQUIREMENTS_COMPLIANCE.md`.

---

## 1. Amaç

Bu uygulama bir apartmanın **dairelerini**, **sakinlerini** ve **arıza/bakım taleplerini** yönetir.
Talep açıklaması yazıldığında **yapay zeka** (ML.NET) talebin kategorisini (Asansör, Elektrik, Tesisat…)
ve önceliğini önerir; son kararı her zaman kullanıcı verir.

Mimarinin hedefi kurumsal karmaşıklık değil, **OOP kavramlarını net göstermek** ve kodu
sunumda kolay anlatılabilir kılmaktır:

- Her katmanın **tek bir sorumluluğu** vardır.
- İş kuralları **tek bir yerde** (Domain) durur; arayüz sadece gösterir ve kullanıcıdan veri alır.
- Katmanlar birbirine **arayüzler (interface)** üzerinden bağlanır; bu sayede test yazmak ve
  bir parçayı değiştirmek (ör. WinForms → DevExpress, SQLite → SQL Server) kolaydır.

---

## 2. Katmanlara genel bakış

```mermaid
graph RL
    Application[ApartmentManagement.Application] --> Domain[ApartmentManagement.Domain]
    Infrastructure[ApartmentManagement.Infrastructure] --> Domain
    AI[ApartmentManagement.AI] --> Application
    Desktop[ApartmentManagement.Desktop<br/>WinForms] --> Application
    Desktop --> Infrastructure
    Desktop --> AI
    DemoConsole[ApartmentManagement.DemoConsole<br/>Linux doğrulama] --> Application
    DemoConsole --> Infrastructure
    DemoConsole --> AI
```

Ok yönü = "**bağımlıdır / referans verir**" (gerçek `.csproj` proje referansları).
Özet: `Domain ← Application ← AI`, `Domain ← Infrastructure`; `Desktop` ve `DemoConsole` →
`Application`, `Infrastructure`, `AI`. Infrastructure, Application'a **referans vermez**: yalnızca
Domain'deki depo arayüzlerini (`IRepository<T>`, `IUnitOfWork` ...) uygular.

| Katman | Sorumluluk | Neleri İÇERMEZ |
|---|---|---|
| **Domain** | Varlıklar (entities), enum'lar ve Türkçe adları (`EnumDisplayNames`), değer nesnesi (`PhoneNumber`), iş kuralları (ör. talep durum geçişleri), domain istisnaları, depo (repository) ve `IUnitOfWork` arayüzleri, ortak yardımcılar (`Common/Guard.cs`, `Common/TextSearch.cs`). Projenin "kalbi"; hiçbir projeye veya pakete bağımlı değildir. | EF Core, veritabanı, arayüz, `Microsoft.Extensions.*` |
| **Application** | Kullanım senaryoları (servisler): `ApartmentService`, `ResidentService`, `MaintenanceRequestService`, `DashboardService`, `ReportService`, `ContactDirectoryService`. Girdi doğrulama (statik `Validators`), DTO'lar, DTO eşleme (`Mappings`), `IRequestClassificationService` arayüzü. | SQL/EF kodu, WinForms, ML.NET |
| **Infrastructure** | Kalıcılık: `AppDbContext`, entity yapılandırmaları, değer dönüştürücüler, migration, tohum verisi (seed), depo sınıfları, `UnitOfWork`, veritabanı yolu (`DatabasePaths`). Domain'deki arayüzlerin gerçek (SQLite) uygulamaları. | İş kuralları, arayüz |
| **AI** | `MlNetRequestClassificationService` (`IRequestClassificationService` + `IModelTrainingService` uygulaması), model eğitimi/değerlendirmesi (`ModelTrainer`), metin ön işleme, Türkçe veri seti. | Veritabanı, arayüz |
| **Desktop** | WinForms ekranları (`Views/`, `Forms/`) ve `Program.cs` (bileşim kökü / composition root). Sadece servis arayüzlerini çağırır, DTO gösterir. | Veritabanı sorgusu, iş kuralı |
| **DemoConsole** | Linux'ta çalışabilen ikinci bileşim kökü: `init`, `dashboard`, `apartments`, `residents`, `requests`, `contacts`, `classify "<metin>"`, `train`, `report`, `export-csv`, `demo`, `help`. | İş kuralı (Desktop ile aynı servisleri kullanır) |

---

## 3. Klasör yapısı

Gerçek dosya ağacı (yalnızca önemli dosyalar; `bin/`, `obj/` hariç):

```text
ApartmentManagement/
├── ApartmentManagement.sln
├── Directory.Build.props            # Ortak ayarlar: LangVersion latest, Nullable, ImplicitUsings
├── dotnet-tools.json                # Yerel araç: dotnet-ef 10.0.16
├── .editorconfig / .gitignore / LICENSE / README.md
├── src/
│   ├── ApartmentManagement.Domain/
│   │   ├── Common/                  # Guard (doğrulama yardımcıları), TextSearch (Türkçe duyarsız arama)
│   │   ├── Entities/                # BaseEntity, Person, Resident, BuildingManager, Apartment, MaintenanceRequest
│   │   ├── Enums/                   # RequestCategory, RequestPriority, RequestStatus, ApartmentStatus, EnumDisplayNames
│   │   ├── ValueObjects/            # PhoneNumber
│   │   ├── Exceptions/              # DomainException ve alt sınıfları
│   │   └── Interfaces/              # IRepository<T>, I*Repository, IUnitOfWork
│   ├── ApartmentManagement.Application/
│   │   ├── DTOs/                    # record DTO'lar, ClassificationResult
│   │   ├── Interfaces/              # I*Service, IContactDirectoryService, IRequestClassificationService
│   │   ├── Services/                # Kullanım senaryoları + CsvFormatter (ayırıcı ';')
│   │   ├── Validators/              # Statik, el yazımı doğrulayıcılar (Türkçe mesaj)
│   │   ├── Mappings/                # ToDto() / ToPersonDto() uzantı metotları
│   │   └── DependencyInjection.cs   # AddApplication()
│   ├── ApartmentManagement.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/AppDbContext.cs
│   │   │   ├── Configurations/      # IEntityTypeConfiguration<T> (+ ConfigurationConstants)
│   │   │   ├── Converters/          # PhoneNumberConverter, UtcDateTimeConverter
│   │   │   ├── Migrations/          # 20261219173040_InitialCreate
│   │   │   ├── Seed/DbSeeder.cs
│   │   │   ├── DatabaseInitializer.cs
│   │   │   ├── DatabaseOperationException.cs
│   │   │   ├── DatabasePaths.cs
│   │   │   └── DesignTimeDbContextFactory.cs
│   │   ├── Repositories/            # Repository<T>, *Repository, UnitOfWork
│   │   └── DependencyInjection.cs   # AddInfrastructure(connectionString)
│   ├── ApartmentManagement.AI/
│   │   ├── Classification/          # MlNetRequestClassificationService, ExplanationBuilder
│   │   ├── Models/                  # AiOptions, girdi/çıktı şemaları, ModelMetrics
│   │   ├── Training/                # ModelTrainer, DatasetLoader, TextPreprocessor, IModelTrainingService
│   │   ├── Datasets/                # maintenance_requests_tr.csv (292 satır, DLL'e gömülü)
│   │   └── DependencyInjection.cs   # AddAiClassification(options)
│   ├── ApartmentManagement.Desktop/      # WinForms (net10.0-windows)
│   │   ├── Program.cs               # Bileşim kökü, DB başlatma, genel hata yakalayıcılar
│   │   ├── MainForm.cs              # Sol menü + içerik paneli
│   │   ├── Common/                  # ServiceRunner, UiOperation, UiErrorHandler, AppLog, OptionItem, GridStyler
│   │   ├── Controls/                # StatCard
│   │   ├── Views/                   # ViewBase, Dashboard/Apartments/Residents/MaintenanceRequests/Reports/ContactsView
│   │   ├── Forms/                   # ApartmentEditForm, ResidentEditForm, RequestEditForm, SelectOptionForm
│   │   └── appsettings.json
│   └── ApartmentManagement.DemoConsole/  # Linux doğrulama konsolu (net10.0)
│       ├── Program.cs               # Komut yönlendirme, çıkış kodları, DomainException yakalama
│       ├── CompositionRoot.cs       # DI kayıtları (--db, --models, appsettings.json)
│       ├── Commands/                # AppCommands, DemoScenario
│       ├── ConsoleOptions.cs / ConsoleOutput.cs / EnumInput.cs / HelpText.cs / ServiceRunner.cs
│       └── appsettings.json
├── tests/
│   ├── ApartmentManagement.Domain.Tests/
│   ├── ApartmentManagement.Application.Tests/   # Fakes/ altında el yazımı sahte depolar
│   ├── ApartmentManagement.Infrastructure.Tests/ # Gerçek SQLite (bellek içi)
│   └── ApartmentManagement.AI.Tests/
├── docs/                            # Bu belge ve diğer belgeler
└── scripts/                         # build-and-test, run-demo, reset-database (.sh/.ps1), sql/InitialCreate.sql
```

---

## 4. Bağımlılık kuralları

1. **Domain hiçbir projeye ve hiçbir framework paketine bağımlı değildir** (EF Core yok, `Microsoft.Extensions` yok).
2. **Application yalnızca Domain'e** bağlıdır (+ sadece `Microsoft.Extensions.DependencyInjection.Abstractions`).
3. **Infrastructure → yalnızca Domain** (+ EF Core Sqlite/Design, `Microsoft.Extensions.DependencyInjection.Abstractions`).
   Application'a referans vermez; ihtiyaç duyduğu tüm arayüzler Domain'dedir.
4. **AI → Application** (+ Microsoft.ML 5.0.1). Domain enum'larını Application üzerinden dolaylı (transitive) görür.
5. **Desktop / DemoConsole → Application, Infrastructure, AI.** Sadece bu iki proje "her şeyi bilir"; çünkü nesneleri birbirine bağlayan yer onlardır.
6. **Döngüsel referans yoktur.**
7. **Arayüzde veritabanı sorgusu yoktur, iş kuralı yoktur.** Form'lar ve konsol komutları yalnızca `I*Service` arayüzlerini çağırır.
8. Bir alt katman bir üst katmandaki sınıfı **asla** kullanamaz (ör. Domain, `AppDbContext`'i bilemez).

Bu kurallar **Bağımlılıkların Tersine Çevrilmesi (Dependency Inversion)** ilkesinin uygulamasıdır:
Application "veriyi kaydet" der (`IUnitOfWork`), nasıl kaydedildiğini bilmez; SQLite ayrıntısı
Infrastructure'da kalır.

---

## 5. Örnek akış: Yapay zeka önerisiyle arıza talebi oluşturma

```mermaid
sequenceDiagram
    actor U as Kullanıcı
    participant UI as Desktop (RequestEditForm)
    participant S as IMaintenanceRequestService
    participant AI as IRequestClassificationService<br/>(MlNetRequestClassificationService)
    participant R as Repositories
    participant UoW as IUnitOfWork
    participant DB as SQLite

    U->>UI: Açıklamayı yazar, "AI ile Öner" tıklar
    UI->>S: SuggestClassificationAsync(açıklama)
    S->>AI: ClassifyAsync(açıklama)
    Note over AI: Model yoksa veri setinden eğitilir (ilk kullanımda)<br/>FeaturizeText + SdcaMaximumEntropy
    AI-->>S: ClassificationResult (kategori, öncelik, güven, Türkçe açıklama)
    S-->>UI: ClassificationResult
    UI-->>U: Öneriyi gösterir (düşük güven uyarısı dahil)
    U->>UI: Kabul eder veya kategori/önceliği değiştirir (override), "Kaydet"
    UI->>S: CreateAsync(CreateMaintenanceRequestDto + AiSuggestedCategory, AiConfidence)
    S->>S: Girdi doğrulama (Validators)
    S->>R: Sakin var mı? (IResidentRepository.GetByIdAsync)
    R-->>S: Resident (ApartmentId sakinden türetilir)
    S->>R: IMaintenanceRequestRepository.AddAsync(new MaintenanceRequest(...))
    S->>UoW: SaveChangesAsync()
    UoW->>DB: INSERT INTO MaintenanceRequests
    DB-->>UoW: OK
    S-->>UI: MaintenanceRequestDto (IsAiSuggestionOverridden dahil)
    UI-->>U: "Talep kaydedildi"
```

Önemli noktalar:
- Yapay zeka **sadece önerir**, kaydı kendisi yapmaz. Kullanıcı her zaman değiştirebilir.
- Önerilen kategori ve güven değeri talep ile birlikte saklanır; `IsAiSuggestionOverridden`
  kullanıcının öneriyi değiştirip değiştirmediğini gösterir (rapor ve sunum için faydalı).
- Arayüz, servisin **hangi** sınıflandırıcıyı kullandığını bilmez — sadece arayüzü bilir.
- Aynı akış Linux'ta `DemoConsole demo` komutuyla çalıştırılıp doğrulandı (bkz. `docs/DEMO_GUIDE.md`).

---

## 6. Bağımlılık enjeksiyonu (Dependency Injection) ve bileşim kökü

Nesneler birbirini `new` ile oluşturmaz; ihtiyaç duydukları arayüzleri **kurucu (constructor)
parametresi** olarak alır. Gerçek örnek (`src/ApartmentManagement.Application/Services/MaintenanceRequestService.cs`):

```csharp
public MaintenanceRequestService(
    IMaintenanceRequestRepository requests,
    IResidentRepository residents,
    IApartmentRepository apartments,
    IRequestClassificationService classifier,
    IUnitOfWork unitOfWork) { ... }
```

Bu nesneleri birbirine bağlayan tek yer **bileşim köküdür** (composition root):
`src/ApartmentManagement.Desktop/Program.cs` (`BuildServices`) ve
`src/ApartmentManagement.DemoConsole/CompositionRoot.cs` (`Build`). Her katman kendi kayıtlarını bir
uzantı metoduyla sunar:

```csharp
var services = new ServiceCollection();
services.AddApplication();                     // servisler (Scoped)
services.AddInfrastructure(connectionString);  // DbContext, depolar, UnitOfWork, DatabaseInitializer (Scoped)
services.AddAiClassification(aiOptions);       // ML.NET sınıflandırıcı (Singleton)
return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
```

Doğrulayıcılar (`Validators/*`) **statik** sınıflardır; DI'a kaydedilmez, servisler doğrudan çağırır.

Kapsam (scope) kuralı: Desktop ve DemoConsole'daki `ServiceRunner` her kullanıcı işlemi için **yeni bir
DI kapsamı** açar (yeni `DbContext`). Böylece reddedilen bir işlemin yarım değişiklikleri sonraki işleme taşınmaz.

Avantajları (sunumda anlatılabilir):
- **Test edilebilirlik:** Application testlerinde gerçek veritabanı yerine el yazımı sahte
  (fake) depolar verilir.
- **Değiştirilebilirlik:** Başka bir sınıflandırıcı veya veritabanı, sadece kayıt satırı
  değiştirilerek kullanılabilir; servis kodu değişmez.

---

## 7. Hata yönetimi stratejisi

```text
Exception
└── DomainException (abstract)            — mesajı Türkçe ve kullanıcıya gösterilebilir
    ├── DomainValidationException         — geçersiz alan (ör. "Daire numarası boş olamaz.")
    ├── InvalidStatusTransitionException  — ör. Tamamlandı → Beklemede
    ├── EntityNotFoundException           — kayıt bulunamadı
    ├── DuplicateEntityException          — ör. aynı daire numarası
    ├── BusinessRuleException             — ör. sakini olan daire silinemez
    └── DatabaseOperationException        — (Infrastructure) UNIQUE / FOREIGN KEY ihlali; UnitOfWork, DbUpdateException'ı buna çevirir
```

Kurallar:
1. İş kuralı ihlalleri **Domain'de veya Application'da** ilgili `DomainException` alt sınıfı olarak fırlatılır.
   Veritabanı kısıt hataları `UnitOfWork.SaveChangesAsync` içinde `DatabaseOperationException`'a çevrilir.
2. Arayüz `DomainException`'ı yakalar ve **`ex.Message`'ı kullanıcıya gösterir** (Türkçe, güvenli):
   Desktop'ta `src/ApartmentManagement.Desktop/Common/UiErrorHandler.cs` ("Uyarı" kutusu),
   DemoConsole'da `Program.cs` içindeki `catch (DomainException ex)` (çıkış kodu 1).
3. Diğer tüm istisnalar yakalanır, **günlüğe (log) yazılır** (Desktop: `%LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log`)
   ve kullanıcıya **genel bir Türkçe mesaj** gösterilir. Teknik ayrıntı (stack trace, SQL) kullanıcıya gösterilmez.
   DemoConsole beklenmeyen hatada ayrıntıyı standart hata akışına yazar (çıkış kodu 3).
4. İstisnalar sessizce yutulmaz (boş `catch` yok; tek istisna: günlük dosyası yazılamazsa uygulama çökmesin diye `AppLog`).

---

## 8. Mimari Karar Kayıtları (Architecture Decision Records)

### ADR-001 — .NET 10 LTS
- **Karar:** Hedef çatı `net10.0` (Desktop için `net10.0-windows`), SDK 10.0.405.
- **Gerekçe:** Tarih 2026-12-19; .NET 8 LTS Kasım 2026'da destek dışı kaldı. .NET 11 kısa süreli
  destekli (STS) sürüm olduğu için seçilmedi. .NET 10 uzun süreli destekli (LTS) güncel sürümdür.
- **Sonuç:** Laboratuvar/hoca bilgisayarında .NET 10 SDK gerekir (README'de belirtilecek).

### ADR-002 — SQLite + EF Core (code-first)
- **Karar:** Veritabanı SQLite; erişim EF Core 10 ile, şema C# sınıflarından üretilir (migration `InitialCreate`).
- **Gerekçe:** Sunucu kurulumu gerektirmez, tek dosya, Linux ve Windows'ta aynı çalışır; kurulum kolaylığı.
  Enum'lar okunabilir olsun diye metin olarak saklanır; daire numarasına tekil indeks; ilişkilerde silme `Restrict`.
- **Risk:** Hoca SQL Server/MySQL isterse sağlayıcı (provider) değişir; Domain ve Application etkilenmez.

### ADR-003 — WinForms korundu, DevExpress ertelendi, Avalonia reddedildi
- **Karar:** Masaüstü arayüz standart Windows Forms ile yazılır. DevExpress kullanılmaz. Avalonia kullanılmaz.
- **Gerekçe:** Brief, Windows Forms ve DevExpress'i "doğrulanacak" olarak listeliyor; zorunlu olabilecek
  bir WinForms şartını sessizce başka bir teknolojiyle (Avalonia) değiştirmek riskli. DevExpress ticari
  lisans ve özel NuGet beslemesi gerektiriyor; bu ortamda yok.
- **Sonuç:** Arayüz iş kuralı içermediği için DevExpress kontrolleri (ör. XtraGrid) sonradan sadece
  Desktop projesinde değişiklikle eklenebilir. WinForms Linux'ta derlenir ama çalışmaz → bkz. ADR-008.

### ADR-004 — ML.NET ile yerel, çevrimdışı sınıflandırma
- **Karar:** Kategori ve öncelik için iki ayrı ML.NET çok sınıflı (multiclass) model:
  `FeaturizeText` (kelime 1-gram + karakter 4-gram) + `SdcaMaximumEntropy` (varsayılan; `LbfgsMaximumEntropy`
  `AiOptions.Algorithm` ile seçilebilir). Microsoft.ML **5.0.1**. Sabit tohumlu (42) %80/%20 eğitim/test
  ayrımı; MicroAccuracy, MacroAccuracy, LogLoss ve karışıklık matrisi (confusion matrix) raporlanır.
  Ayrıntı ve ölçülen değerler: `docs/AI_CLASSIFICATION.md`.
- **Gerekçe:** Ücretsiz, internet ve API anahtarı gerektirmez, C# içinde kalır, gerçek bir makine
  öğrenmesi örneğidir. Anahtar kelime eşleştirme "ML" olarak sunulmaz.
- **Sonuç:** Model yoksa ilk kullanımda paketlenmiş veri setinden eğitilir ve
  `LocalApplicationData/ApartmentManagement/MLModels/` altına kaydedilir. Güven < 0,5 ise "düşük güven" uyarısı.
  Küçük ve sentetik veri seti nedeniyle doğruluk sınırlıdır; bu durum belgelenir.

### ADR-005 — Depo (repository) ve Unit of Work arayüzleri Domain'de
- **Karar:** `IRepository<T>`, varlığa özel depo arayüzleri ve `IUnitOfWork` Domain/Interfaces altında.
  Uygulamaları Infrastructure'da.
- **Gerekçe:** Domain "neye ihtiyacım var"ı tanımlar, Infrastructure "nasıl"ı sağlar (Dependency Inversion).
  Servisler EF Core'u görmez; test için sahte depolar kolayca yazılır. `SaveChangesAsync` tek noktadan
  çağrılır, böylece bir işlemdeki tüm değişiklikler birlikte kaydedilir.
- **Not:** Bazı mimarilerde bu arayüzler Application'a konur; iki yaklaşım da geçerlidir, burada
  basitlik için Domain seçildi.

### ADR-006 — Ayrı "UseCases" klasörü yok; servisler kullanım senaryosudur
- **Karar:** Her kullanım senaryosu için ayrı sınıf (Command/Handler, MediatR vb.) yazılmaz;
  `ApartmentService.CreateAsync`, `MaintenanceRequestService.ChangeStatusAsync` gibi servis metotları
  kullanım senaryosudur.
- **Gerekçe:** Üniversite projesi için daha az dosya, daha kolay anlatım; aynı sorumluluk ayrımı korunur.

### ADR-007 — Person / Resident / BuildingManager için TPH kalıtımı
- **Karar:** `abstract Person : BaseEntity`, alt sınıflar `Resident` ve `BuildingManager`. EF Core
  "Table-Per-Hierarchy" ile tek `People` tablosunda, ayırt edici (discriminator) sütun `PersonType`.
- **Gerekçe:** Kalıtım ve çok biçimliliği gerçek bir ihtiyaçla gösterir: rehber ekranında
  `List<Person>` üzerinden her kişinin `GetRoleDescription()` sonucu ("Daire Sakini" / "Bina Yöneticisi")
  gösterilir. TPH, EF Core'un varsayılanıdır ve en basit şemayı üretir.

### ADR-008 — Linux doğrulaması için DemoConsole
- **Karar:** Ayrı bir konsol projesi, Desktop ile **aynı** servisleri ve DI kayıtlarını kullanır.
- **Gerekçe:** Geliştirme ortamı Linux; WinForms burada çalışmaz. Veritabanı, iş kuralları ve yapay
  zekanın uçtan uca çalıştığı DemoConsole ile kanıtlanır. Aynı zamanda katmanlı mimarinin faydasını
  gösterir: aynı iş mantığı iki farklı arayüzle kullanılabilir.

### ADR-009 — Türkçe duyarsız arama bellekte, `TextSearch` Domain'de
- **Karar:** Ad/soyad, e-posta, başlık/açıklama aramaları kayıtlar okunduktan sonra bellekte
  `src/ApartmentManagement.Domain/Common/TextSearch.cs` ile yapılır ("sahin" = "Şahin" = "ŞAHİN").
  Sınıf Domain'dedir; böylece hem Infrastructure depoları (`ResidentRepository`, `MaintenanceRequestRepository`)
  hem Application (`ContactDirectoryService`) aynı kuralı kullanır.
- **Gerekçe:** SQLite `LIKE`/`lower()` yalnızca ASCII harflerde büyük/küçük harf duyarsızdır. Veri hacmi küçük.
- **Sonuç:** Binlerce kayıtta yavaşlar (bkz. `docs/DATABASE.md` → Bilinen sınırlamalar).

### ADR-010 — CSV ayırıcısı noktalı virgül, UTF-8 BOM
- **Karar:** `CsvFormatter` ayırıcı olarak `;` kullanır; dosya UTF-8 BOM ile yazılır (Desktop ve DemoConsole).
- **Gerekçe:** Türkçe bölge ayarlı Excel `;` bekler ve Türkçe karakterleri ancak BOM varsa doğru gösterir.
  Formül enjeksiyonuna karşı `=`, `+`, `-`, `@` ile başlayan alanlar etkisizleştirilir
  (`ExportRequestsCsvAsync_NeutralizesFormulaInjection` testi).

---

## 9. Proje kuralları (Conventions)

| Konu | Kural |
|---|---|
| **İsimlendirme** | Sınıf/metot/özellik `PascalCase`; yerel değişken/parametre `camelCase`; özel alan `_camelCase`; arayüzler `I` önekiyle (`IUnitOfWork`). |
| **Asenkron metotlar** | `Task` döndüren her metot `Async` son ekiyle biter (`CreateAsync`); son parametre `CancellationToken ct = default`. |
| **Dil** | Kod tanımlayıcıları **İngilizce**; kullanıcıya görünen metinler (istisna mesajları, arayüz etiketleri, AI açıklamaları) **Türkçe**. Belgeler önce Türkçe. |
| **Nullable** | `Nullable` tüm projelerde açık (`Directory.Build.props`); null olabilecek değerler `?` ile işaretlenir. |
| **Uyarılar** | Derlemeyi geçirmek için uyarılar bastırılmaz (`#pragma warning disable`, `NoWarn` yok); uyarı düzeltilir. |
| **Kapsülleme** | Varlık özellikleri `private set`/`protected set`; değişiklik yalnızca anlamlı metotlarla (`ChangeStatus`, `UpdateDetails`). EF için özel parametresiz kurucu. |
| **DTO** | DTO'lar `record`; arayüz varlıkları (entity) değil DTO'ları görür. |
| **Yorumlar** | Önemli OOP noktalarında kısa Türkçe XML doc yorumları (öğrenci sunumda anlatabilsin diye). |
| **Testler** | xUnit; sahte nesneler el yazımı (mock kütüphanesi tercih edilmez); Infrastructure testleri gerçek SQLite in-memory. |
| **Gizlilik** | Tohum verisinde gerçek kişisel veri yok (sahte isimler, `0555…` numaralar). API anahtarı yok. |
