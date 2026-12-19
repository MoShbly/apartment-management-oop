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
    Infrastructure[ApartmentManagement.Infrastructure] --> Application
    Infrastructure -.-> Domain
    AI[ApartmentManagement.AI] --> Application
    Desktop[ApartmentManagement.Desktop<br/>WinForms] --> Application
    Desktop --> Infrastructure
    Desktop --> AI
    DemoConsole[ApartmentManagement.DemoConsole<br/>Linux doğrulama] --> Application
    DemoConsole --> Infrastructure
    DemoConsole --> AI
```

Ok yönü = "**bağımlıdır / referans verir**". Özet: `Domain ← Application ← Infrastructure`,
`Application ← AI`, `Desktop` ve `DemoConsole` → `Application`, `Infrastructure`, `AI`.

| Katman | Sorumluluk | Neleri İÇERMEZ |
|---|---|---|
| **Domain** | Varlıklar (entities), enum'lar, değer nesneleri (`PhoneNumber`), iş kuralları (ör. talep durum geçişleri), domain istisnaları, depo (repository) ve `IUnitOfWork` arayüzleri. Projenin "kalbi"; hiçbir şeye bağımlı değildir. | EF Core, veritabanı, arayüz, `Microsoft.Extensions.*` |
| **Application** | Kullanım senaryoları (servisler): `ApartmentService`, `ResidentService`, `MaintenanceRequestService`, `DashboardService`, `ReportService`. Girdi doğrulama (Validators), DTO'lar, DTO eşleme (Mappings), `IRequestClassificationService` arayüzü. | SQL/EF kodu, WinForms, ML.NET |
| **Infrastructure** | Kalıcılık: `AppDbContext`, entity yapılandırmaları, migration'lar, tohum verisi (seed), depo sınıfları, `UnitOfWork`. Domain'deki arayüzlerin gerçek (SQLite) uygulamaları. | İş kuralları, arayüz |
| **AI** | `MlNetRequestClassificationService` (`IRequestClassificationService` uygulaması), model eğitimi/değerlendirmesi, Türkçe veri seti. | Veritabanı, arayüz |
| **Desktop** | WinForms ekranları ve `Program.cs` (bileşim kökü / composition root). Sadece servisleri çağırır, sonuçları gösterir. | Veritabanı sorgusu, iş kuralı |
| **DemoConsole** | Linux'ta çalışabilen ikinci bileşim kökü: `init`, `dashboard`, `classify "<metin>"`, `train`, `demo`. | İş kuralı (aynı servisleri kullanır) |

---

## 3. Klasör yapısı

```text
ApartmentManagement/
├── ApartmentManagement.sln
├── Directory.Build.props            # Ortak ayarlar: net10.0, Nullable, ImplicitUsings
├── dotnet-tools.json                # Yerel araç: dotnet-ef 10.0.16
├── .editorconfig / .gitignore
├── src/
│   ├── ApartmentManagement.Domain/
│   │   ├── Entities/                # BaseEntity, Person, Resident, BuildingManager, Apartment, MaintenanceRequest
│   │   ├── Enums/                   # RequestCategory, RequestPriority, RequestStatus, ApartmentStatus
│   │   ├── ValueObjects/            # PhoneNumber
│   │   ├── Exceptions/              # DomainException ve alt sınıfları
│   │   └── Interfaces/              # IRepository<T>, I*Repository, IUnitOfWork
│   ├── ApartmentManagement.Application/
│   │   ├── DTOs/                    # record DTO'lar, ClassificationResult
│   │   ├── Interfaces/              # I*Service, IRequestClassificationService
│   │   ├── Services/                # Kullanım senaryoları
│   │   ├── Validators/              # El yazımı doğrulayıcılar (Türkçe mesaj)
│   │   ├── Mappings/                # ToDto() uzantı metotları
│   │   └── DependencyInjection.cs   # AddApplication()
│   ├── ApartmentManagement.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/             # AppDbContext
│   │   │   ├── Configurations/      # IEntityTypeConfiguration<T>
│   │   │   ├── Migrations/          # InitialCreate
│   │   │   ├── Seed/                # DbSeeder
│   │   │   ├── DatabaseInitializer.cs
│   │   │   └── DesignTimeDbContextFactory.cs
│   │   ├── Repositories/
│   │   ├── UnitOfWork.cs
│   │   └── DependencyInjection.cs   # AddInfrastructure(connectionString)
│   ├── ApartmentManagement.AI/
│   │   ├── Classification/          # MlNetRequestClassificationService
│   │   ├── Models/                  # ML.NET girdi/çıktı şemaları
│   │   ├── Training/                # ModelTrainer
│   │   ├── Datasets/                # maintenance_requests_tr.csv
│   │   └── DependencyInjection.cs   # AddAiClassification()
│   ├── ApartmentManagement.Desktop/      # WinForms (net10.0-windows)
│   └── ApartmentManagement.DemoConsole/  # Linux doğrulama konsolu
├── tests/
│   ├── ApartmentManagement.Domain.Tests/
│   ├── ApartmentManagement.Application.Tests/
│   ├── ApartmentManagement.Infrastructure.Tests/
│   └── ApartmentManagement.AI.Tests/
├── docs/                            # Bu belge ve diğer belgeler
└── scripts/                         # Derleme / test / demo yardımcı betikleri
```

> Dosya adları sözleşmeye (contract) göre verilmiştir; nihai ağaç uygulama bitince
> `README.md`'de doğrulanmalıdır.

---

## 4. Bağımlılık kuralları

1. **Domain hiçbir projeye ve hiçbir framework paketine bağımlı değildir** (EF Core yok, `Microsoft.Extensions` yok).
2. **Application yalnızca Domain'e** bağlıdır (+ sadece `Microsoft.Extensions.DependencyInjection.Abstractions`).
3. **Infrastructure** → Application, Domain, EF Core Sqlite.
4. **AI** → Application (+ Microsoft.ML). Domain enum'larını Application üzerinden dolaylı (transitive) görür.
5. **Desktop / DemoConsole** → Application, Infrastructure, AI. Sadece bu iki proje "her şeyi bilir"; çünkü nesneleri birbirine bağlayan yer onlardır.
6. **Döngüsel referans yoktur.**
7. **Arayüzde veritabanı sorgusu yoktur, iş kuralı yoktur.** Form'lar yalnızca `I*Service` arayüzlerini çağırır.
8. Bir alt katman bir üst katmandaki sınıfı **asla** kullanamaz (ör. Domain, `AppDbContext`'i bilemez).

Bu kurallar **Bağımlılıkların Tersine Çevrilmesi (Dependency Inversion)** ilkesinin uygulamasıdır:
Application "veriyi kaydet" der (`IUnitOfWork`), nasıl kaydedildiğini bilmez; SQLite ayrıntısı
Infrastructure'da kalır.

---

## 5. Örnek akış: Yapay zeka önerisiyle arıza talebi oluşturma

```mermaid
sequenceDiagram
    actor U as Kullanıcı
    participant UI as Desktop (MaintenanceRequestForm)
    participant S as IMaintenanceRequestService
    participant AI as IRequestClassificationService<br/>(MlNetRequestClassificationService)
    participant R as Repositories
    participant UoW as IUnitOfWork
    participant DB as SQLite

    U->>UI: Açıklamayı yazar, "AI ile Öner" tıklar
    UI->>S: SuggestClassificationAsync(açıklama)
    S->>AI: ClassifyAsync(açıklama)
    Note over AI: Model yoksa veri setinden eğitilir (ilk kullanımda)<br/>FeaturizeText + MaximumEntropy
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

---

## 6. Bağımlılık enjeksiyonu (Dependency Injection) ve bileşim kökü

Nesneler birbirini `new` ile oluşturmaz; ihtiyaç duydukları arayüzleri **kurucu (constructor)
parametresi** olarak alır. Örnek:

```csharp
public MaintenanceRequestService(
    IMaintenanceRequestRepository requests,
    IResidentRepository residents,
    IRequestClassificationService classifier,
    IUnitOfWork unitOfWork) { ... }
```

Bu nesneleri birbirine bağlayan tek yer **bileşim köküdür** (composition root):
`Desktop/Program.cs` ve `DemoConsole/Program.cs`. Her katman kendi kayıtlarını bir uzantı
metoduyla sunar:

```csharp
services
    .AddApplication()                                   // servisler, doğrulayıcılar
    .AddInfrastructure(DatabasePaths.GetDefaultConnectionString()) // DbContext, depolar, UnitOfWork
    .AddAiClassification();                             // ML.NET sınıflandırıcı
```

Avantajları (sunumda anlatılabilir):
- **Test edilebilirlik:** Application testlerinde gerçek veritabanı yerine el yazımı sahte
  (fake) depolar verilir.
- **Değiştirilebilirlik:** Başka bir sınıflandırıcı veya veritabanı, sadece kayıt satırı
  değiştirilerek kullanılabilir; servis kodu değişmez.

---

## 7. Hata yönetimi stratejisi

```text
Exception
└── DomainException (abstract)          — mesajı Türkçe ve kullanıcıya gösterilebilir
    ├── DomainValidationException       — geçersiz alan (ör. "Daire numarası boş olamaz.")
    ├── InvalidStatusTransitionException — ör. Tamamlandı → Beklemede
    ├── EntityNotFoundException         — kayıt bulunamadı
    ├── DuplicateEntityException        — ör. aynı daire numarası
    └── BusinessRuleException           — ör. sakini olan daire silinemez
```

Kurallar:
1. İş kuralı ihlalleri **Domain'de veya Application'da** ilgili `DomainException` alt sınıfı olarak fırlatılır.
2. Arayüz `catch (DomainException ex)` ile yakalar ve **`ex.Message`'ı kullanıcıya gösterir** (Türkçe, güvenli).
3. Diğer tüm istisnalar (veritabanı hatası, dosya hatası, beklenmeyen hata) yakalanır,
   **günlüğe (log) yazılır** ve kullanıcıya **genel bir Türkçe mesaj** gösterilir
   (ör. "Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin."). Teknik ayrıntı (stack trace,
   SQL) kullanıcıya gösterilmez.
4. İstisnalar sessizce yutulmaz (boş `catch` yok).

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
  `FeaturizeText` + `SdcaMaximumEntropy` (veya `LbfgsMaximumEntropy`). Sabit tohumlu (seed) eğitim/test
  ayrımı; MicroAccuracy, MacroAccuracy, LogLoss ve karışıklık matrisi (confusion matrix) raporlanır.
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
