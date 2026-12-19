# Nesne Yönelimli Programlama (OOP) Kavramları — Kod Haritası

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Son güncelleme:** 2026-12-19

Bu belge, dersin OOP kavramlarının projede **tam olarak hangi sınıfta ve hangi dosyada**
kullanıldığını gösterir. Buradaki kod parçaları gerçek kaynak koddan birebir kopyalanmıştır
(bazı yerlerde `// ...` ile kısaltılmıştır). Her bölümün sonunda sunumda nasıl
gösterebileceğiniz ve kavramı kanıtlayan birim testleri (unit test) vardır.

> **Not (durum, 2026-12-19):** Tüm katmanlar yazıldı. 379 test geçiyor (bkz. `docs/TESTING.md`).
> `ApartmentManagement.DemoConsole` Linux'ta çalıştırılıp doğrulandı. Masaüstü arayüz
> (`ApartmentManagement.Desktop`, WinForms) **yalnızca derlendi, hiç çalıştırılmadı**. Bu yüzden
> Desktop'a dayanan gösterim adımları "(Desktop — DOĞRULANMADI)" diye işaretlidir.
> Aynı davranışı DemoConsole komutlarıyla veya testlerle gösterebilirsiniz.

---

## Özet tablo

| Kavram | Ana sınıf / arayüz | Dosya |
|---|---|---|
| Kapsülleme (Encapsulation) | `Apartment`, `MaintenanceRequest`, `Person` (private/protected set, doğrulayan metotlar) | `src/ApartmentManagement.Domain/Entities/Apartment.cs`, `.../Entities/MaintenanceRequest.cs`, `.../Entities/Person.cs` |
| Kalıtım (Inheritance) | `BaseEntity` → `Person` → `Resident` / `BuildingManager`; `Exception` → `DomainException` → alt sınıflar | `src/ApartmentManagement.Domain/Entities/BaseEntity.cs`, `.../Entities/Person.cs`, `.../Entities/Resident.cs`, `.../Entities/BuildingManager.cs` |
| Çok Biçimlilik (Polymorphism) | `Person.GetRoleDescription()` override'ları, `ContactDirectoryService` içindeki `List<Person>` | `src/ApartmentManagement.Domain/Entities/Person.cs`, `src/ApartmentManagement.Application/Services/ContactDirectoryService.cs` |
| Soyutlama (Abstraction) | `abstract BaseEntity`, `abstract Person`, `abstract DomainException`, `abstract Repository<T>` | `src/ApartmentManagement.Domain/Entities/BaseEntity.cs`, `src/ApartmentManagement.Domain/Exceptions/DomainException.cs`, `src/ApartmentManagement.Infrastructure/Repositories/Repository.cs` |
| Arayüzler (Interfaces) | `IRepository<T>`, `IUnitOfWork`, `IRequestClassificationService`, `I*Service` | `src/ApartmentManagement.Domain/Interfaces/IRepository.cs`, `src/ApartmentManagement.Application/Interfaces/IRequestClassificationService.cs` |
| Koleksiyonlar ve LINQ | `Dictionary<RequestStatus, RequestStatus[]>`, `IReadOnlyCollection<Resident>`, `GroupBy` | `src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs`, `src/ApartmentManagement.Application/Services/ReportService.cs` |
| İstisna Yönetimi (Exception handling) | `DomainException` hiyerarşisi, `UnitOfWork` içinde `DatabaseOperationException`'a çevirme | `src/ApartmentManagement.Domain/Exceptions/*.cs`, `src/ApartmentManagement.Infrastructure/Repositories/UnitOfWork.cs` |
| Değer Nesnesi (Value Object) | `PhoneNumber` | `src/ApartmentManagement.Domain/ValueObjects/PhoneNumber.cs` |
| Bağımlılık Enjeksiyonu (DI) | `AddApplication()`, `AddInfrastructure()`, `AddAiClassification()`, constructor injection | `src/ApartmentManagement.Application/DependencyInjection.cs`, `src/ApartmentManagement.Infrastructure/DependencyInjection.cs`, `src/ApartmentManagement.AI/DependencyInjection.cs` |
| Sorumlulukların Ayrılması (Separation of Concerns) | Domain / Application / Infrastructure / AI / Desktop katmanları | `src/*` (bkz. `docs/ARCHITECTURE.md`) |
| Ek: Generic tipler | `IRepository<T> where T : BaseEntity`, `Repository<T>`, `CountByEnum<TEnum>` | `src/ApartmentManagement.Domain/Interfaces/IRepository.cs`, `src/ApartmentManagement.Application/Services/ReportService.cs` |

### Testleri çalıştırma

Aşağıdaki test komutları depo kökünden çalıştırılır. `--filter "FullyQualifiedName~..."`
ifadesi, adı verilen metni içeren testleri seçer:

```bash
# Tüm testler
dotnet test

# Tek bir test sınıfı
dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~PolymorphismTests"

# Tek bir test metodu
dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~MaintenanceRequestTests.ChangeStatus_FromCompleted_HasTurkishMessage"
```

### Sınıf hiyerarşisi (özet)

```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime CreatedAt
    }
    class Person {
        <<abstract>>
        +string FirstName
        +string LastName
        +PhoneNumber PhoneNumber
        +string? Email
        +string FullName
        +GetRoleDescription()* string
        +Rename(first, last)
        +UpdateContactInfo(phone, email)
    }
    class Resident {
        +int ApartmentId
        +AssignToApartment(id)
        +GetRoleDescription() string
    }
    class BuildingManager {
        +string Title
        +string? CompanyName
        +GetRoleDescription() string
    }
    class Apartment {
        +string ApartmentNumber
        +int Floor
        +ApartmentStatus Status
        +IReadOnlyCollection~Resident~ Residents
    }
    class MaintenanceRequest {
        +RequestStatus Status
        +ChangeStatus(newStatus)
        +bool IsAiSuggestionOverridden
    }
    class PhoneNumber {
        <<value object>>
        +string Value
        +Create(input)$ PhoneNumber
    }
    BaseEntity <|-- Person
    BaseEntity <|-- Apartment
    BaseEntity <|-- MaintenanceRequest
    Person <|-- Resident
    Person <|-- BuildingManager
    Person --> PhoneNumber
    Apartment "1" --> "*" Resident
    MaintenanceRequest --> Resident
    MaintenanceRequest --> Apartment
```

---

## 1. Kapsülleme (Encapsulation)

**Basit tanım:** Bir nesnenin verisini dışarıdan doğrudan değiştirilemez hâle getirip,
değişikliği yalnızca nesnenin kendi metotlarıyla ve kurallara uygun yapmaktır. Böylece
"geçersiz" bir nesne oluşamaz.

**İlgili sınıflar:** `Apartment`, `MaintenanceRequest`, `Person`, `Resident`, `BuildingManager`, `BaseEntity`

**Dosyalar:**
- `src/ApartmentManagement.Domain/Entities/Apartment.cs`
- `src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs`
- `src/ApartmentManagement.Domain/Entities/Person.cs`
- `src/ApartmentManagement.Domain/Common/Guard.cs` (tekrarlanan doğrulamalar, `internal`)

**Açıklama:**
- Tüm özellikler `{ get; private set; }` (veya alt sınıflar için `protected set`). Formdan
  `apartment.Floor = 999` yazılamaz; derleyici izin vermez.
- Değişiklik yalnızca anlamlı metotlarla yapılır: `UpdateDetails(...)`, `ChangeStatus(...)`,
  `Rename(...)`, `UpdateContactInfo(...)`.
- Metotlar **önce doğrular, sonra atar**. Hata olursa nesne yarı güncellenmiş kalmaz.
- Sakin listesi `private readonly List<Resident> _residents` alanında tutulur. Dışarıya
  yalnızca salt-okunur `IReadOnlyCollection<Resident>` olarak açılır.
- EF Core için `private` parametresiz yapıcı vardır. Programcı geçersiz boş bir nesne oluşturamaz.

**Kod (`src/ApartmentManagement.Domain/Entities/Apartment.cs`):**

```csharp
    /// <summary>Koleksiyon: sakinler private List içinde tutulur, dışarıya salt-okunur verilir.</summary>
    private readonly List<Resident> _residents = new();
    // ...
    public string ApartmentNumber { get; private set; }

    public int Floor { get; private set; }

    public ApartmentStatus Status { get; private set; }

    /// <summary>Dışarıdan Add/Remove yapılamaz (IReadOnlyCollection).</summary>
    public IReadOnlyCollection<Resident> Residents => _residents.AsReadOnly();
```

```csharp
    public void UpdateDetails(string apartmentNumber, int floor)
    {
        // Önce doğrula, sonra ata: hata olursa nesne yarım güncellenmez.
        var validNumber = NormalizeNumber(apartmentNumber);
        var validFloor = Guard.InRange(floor, MinFloor, MaxFloor, nameof(Floor), "Kat");
        ApartmentNumber = validNumber;
        Floor = validFloor;
    }
```

`MaintenanceRequest` sınıfında da aynı yaklaşım var. `Status` dışarıdan atanamaz; yalnızca
`ChangeStatus(...)` ile, kurallara uygun şekilde değişir (bkz. bölüm 6 ve 7).

**Sunumda nasıl gösterilir:**
1. Kodda `Apartment.Floor` özelliğine gidin ve `private set` olduğunu gösterin. Başka bir sınıfta
   `apartment.Floor = 5;` yazmayı deneyin: derleyici hata verir (CS0272).
2. Desktop'ta (Desktop — DOĞRULANMADI) bir daireyi kat **300** ile kaydetmeyi deneyin.
   "Kat -5 ile 200 arasında olmalıdır." mesajı çıkar ve kayıt değişmez. (Desktop formunda kat
   kutusu zaten -5..200 ile sınırlıdır; aynı kural `CreateAsync_InvalidFloor_DomainValidationBubblesUp`
   testiyle de gösterilir.)
3. Testler:
   - `tests/ApartmentManagement.Domain.Tests/Entities/ApartmentTests.cs` → `UpdateDetails_WithInvalidFloor_ThrowsAndKeepsOldValues`, `Residents_IsReadOnlyCollection`
   - `tests/ApartmentManagement.Domain.Tests/Entities/PersonTests.cs` → `Rename_WithInvalidLastName_DoesNotPartiallyUpdate`, `UpdateContactInfo_WithInvalidEmail_DoesNotChangePhone`
   - `tests/ApartmentManagement.Domain.Tests/Entities/MaintenanceRequestTests.cs` → `UpdateDetails_WithInvalidDescription_DoesNotPartiallyUpdate`

   ```bash
   dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~DoesNotPartiallyUpdate"
   ```

---

## 2. Kalıtım (Inheritance)

**Basit tanım:** Bir sınıfın başka bir sınıfın özelliklerini ve davranışlarını devralmasıdır
("is-a / bir tür ... dır" ilişkisi). `Resident` **bir** `Person`'dır; `Person` **bir** `BaseEntity`'dir.

**İlgili sınıflar:**
- `BaseEntity` (Id, CreatedAt) → `Apartment`, `MaintenanceRequest`, `Person`
- `Person` (ad, soyad, telefon, e-posta) → `Resident`, `BuildingManager`
- `Exception` → `DomainException` → `DomainValidationException`, `InvalidStatusTransitionException`,
  `EntityNotFoundException`, `DuplicateEntityException`, `BusinessRuleException` ve
  Infrastructure katmanındaki `DatabaseOperationException`
- `Repository<T>` → `ApartmentRepository`, `ResidentRepository`, `BuildingManagerRepository`,
  `MaintenanceRequestRepository`

**Dosyalar:**
- `src/ApartmentManagement.Domain/Entities/BaseEntity.cs`
- `src/ApartmentManagement.Domain/Entities/Person.cs`
- `src/ApartmentManagement.Domain/Entities/Resident.cs`
- `src/ApartmentManagement.Domain/Entities/BuildingManager.cs`

**Açıklama:** Ortak alanlar (`Id`, `CreatedAt`, `FirstName`, `PhoneNumber` ...) tek yerde yazılır.
Alt sınıf yalnızca kendine özgü olanı ekler: `Resident` → `ApartmentId`; `BuildingManager` →
`Title`, `CompanyName`. Alt sınıfın yapıcısı `: base(...)` ile üst sınıfın yapıcısını çağırır.
Böylece ad/telefon doğrulaması da miras alınır.

**Kod (`src/ApartmentManagement.Domain/Entities/BaseEntity.cs`):**

```csharp
public abstract class BaseEntity
{
    protected BaseEntity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>Birincil anahtar; veritabanı tarafından üretilir.</summary>
    public int Id { get; protected set; }

    /// <summary>Oluşturulma zamanı (UTC).</summary>
    public DateTime CreatedAt { get; protected set; }
}
```

**Kod (`src/ApartmentManagement.Domain/Entities/Resident.cs`):**

```csharp
public class Resident : Person
{
    // ...
    public Resident(string firstName, string lastName, PhoneNumber phoneNumber, int apartmentId, string? email = null)
        : base(firstName, lastName, phoneNumber, email)
    {
        AssignToApartment(apartmentId);
    }

    public int ApartmentId { get; private set; }
```

**Veritabanında kalıtım:** EF Core bu hiyerarşiyi **TPH (Table-Per-Hierarchy)** ile tek bir
`People` tablosuna yazar. `PersonType` sütunu satırın `Resident` mi `BuildingManager` mı
olduğunu söyler (bkz. `docs/DATABASE.md`,
`src/ApartmentManagement.Infrastructure/Persistence/Configurations/PersonConfiguration.cs`).

**Sunumda nasıl gösterilir:**
1. `Resident.cs` dosyasını açın. Sınıfta `FirstName` tanımı **olmadığı** hâlde
   `resident.FirstName` kullanılabildiğini gösterin; özellik `Person` sınıfından gelir.
2. DB Browser for SQLite ile `People` tablosunu açın. Sakinlerle yöneticinin aynı tabloda
   olduğunu ve `PersonType` sütununu gösterin.
3. Testler:
   - `tests/ApartmentManagement.Domain.Tests/Entities/PolymorphismTests.cs` → `Entities_ShareBaseEntityHierarchy`
   - `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MappingTests.cs` → `Tph_StoresResidentsAndManagersInPeopleTable_WithDiscriminator`

   ```bash
   dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~Entities_ShareBaseEntityHierarchy"
   dotnet test tests/ApartmentManagement.Infrastructure.Tests --filter "FullyQualifiedName~MappingTests.Tph_"
   ```

---

## 3. Çok Biçimlilik (Polymorphism)

**Basit tanım:** Aynı metot çağrısının, nesnenin **gerçek türüne** göre farklı davranmasıdır.
Kod `person.GetRoleDescription()` yazar. Nesne `Resident` ise "Daire Sakini", `BuildingManager`
ise "Bina Yöneticisi" döner. Hangi metodun çalışacağına **çalışma anında** (runtime) karar verilir.

**İlgili sınıflar:** `Person` (abstract metot), `Resident`, `BuildingManager` (override),
`ContactDirectoryService` (polimorfik `List<Person>`), `PersonMappings.ToPersonDto`

**Dosyalar:**
- `src/ApartmentManagement.Domain/Entities/Person.cs`
- `src/ApartmentManagement.Domain/Entities/Resident.cs`, `.../BuildingManager.cs`
- `src/ApartmentManagement.Application/Services/ContactDirectoryService.cs`
- `src/ApartmentManagement.Application/Mappings/PersonMappings.cs`

**Kod (`Person.cs`, `Resident.cs`, `BuildingManager.cs`):**

```csharp
    // Person.cs
    public abstract string GetRoleDescription();
    // ...
    public override string ToString() => $"{FullName} ({GetRoleDescription()})";

    // Resident.cs
    public override string GetRoleDescription() => "Daire Sakini";

    // BuildingManager.cs
    public override string GetRoleDescription() => "Bina Yöneticisi";
```

**Kod (`src/ApartmentManagement.Application/Services/ContactDirectoryService.cs`):**

```csharp
        // Yöneticiler önce, sonra sakinler; her grup kendi içinde ada göre sıralı.
        List<Person> people = [];
        people.AddRange(managers.OrderBy(m => m.FullName, StringComparer.CurrentCulture));
        people.AddRange(residents.OrderBy(r => r.FullName, StringComparer.CurrentCulture));

        return people.Select(person => person.ToPersonDto()).ToList();
```

`ToPersonDto()` içinde `person.GetRoleDescription()` çağrılır. Liste iki farklı türü birlikte
tutar ve her biri kendi override'ını çalıştırır.

**Projede başka çok biçimlilik örnekleri:**
- **Override (çalışma anı):** `ToString()` override'ları (`Apartment`, `MaintenanceRequest`,
  `Person`, `PhoneNumber`). `Repository<T>` sınıfındaki `virtual Query()` ve `ApplyDefaultOrder()`
  metotları alt depolarda ezilir. Örneğin `ResidentRepository.Query()` → `Set.Include(r => r.Apartment)`
  (`src/ApartmentManagement.Infrastructure/Repositories/Repository.cs`).
- **Overload (derleme anı):** `EnumDisplayNames.ToDisplayName(...)` metodunun dört farklı enum için
  dört sürümü var (`src/ApartmentManagement.Domain/Enums/EnumDisplayNames.cs`).
  `ApartmentValidator.Validate(CreateApartmentDto)` / `Validate(UpdateApartmentDto)` da overload örneğidir.
- **Operatör aşırı yükleme:** `PhoneNumber` için `==` ve `!=` (bölüm 8).
- **İstisnalarda:** `catch (DomainException ex)` tüm alt türleri yakalar (bölüm 7).

**Sunumda nasıl gösterilir:**
1. `dotnet run --project src/ApartmentManagement.DemoConsole -- contacts` komutunu çalıştırın (Linux'ta doğrulandı). Yönetici ("Bina Yöneticisi")
   ve sakinler ("Daire Sakini") aynı listede görünür. Desktop'ta aynı liste "Rehber" ekranındadır
   (Desktop — DOĞRULANMADI).
   Desktop'ta ikinci bir örnek: `MainForm`, hangi ekran olduğunu bilmeden `ViewBase.RefreshDataAsync()`
   sanal metodunu çağırır; her ekran (`DashboardView` vb.) bu metodu override eder
   (`src/ApartmentManagement.Desktop/Views/ViewBase.cs`).
2. `ContactDirectoryService` içinde `if (person is Resident)` gibi bir tür kontrolü
   **olmadığını** vurgulayın. Rol bilgisi override'dan gelir.
3. Testler:
   - `tests/ApartmentManagement.Domain.Tests/Entities/PolymorphismTests.cs` → `GetRoleDescription_IsResolvedByRuntimeType`, `ToString_UsesOverriddenRoleDescription`
   - `tests/ApartmentManagement.Application.Tests/Services/ContactDirectoryServiceTests.cs` → `GetAllContactsAsync_MixesManagersAndResidents_WithPolymorphicRoles`
   - `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MappingTests.cs` → `Tph_PolymorphicQueryOverPeople_ReturnsConcreteTypes`

   ```bash
   dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~PolymorphismTests"
   ```

---

## 4. Soyutlama (Abstraction)

**Basit tanım:** Gereksiz ayrıntıyı gizleyip yalnızca "ne yapıldığını" göstermektir. C#'ta
`abstract class` (kendisinden nesne oluşturulamayan, ortak temel sınıf) ve `interface`
(yalnızca sözleşme) ile yapılır.

**İlgili sınıflar:**
- `abstract class BaseEntity`: tek başına "varlık" diye bir nesne olmaz. `new BaseEntity()` derlenmez.
- `abstract class Person`: her kişi ya sakin ya yöneticidir. `abstract string GetRoleDescription()`
  gövdesizdir; alt sınıf yazmak **zorundadır**.
- `abstract class DomainException`: tüm iş kuralı hatalarının ortak atası.
- `abstract class Repository<T>`: EF Core ayrıntılarını (DbSet, Include, SaveChanges'in olmaması)
  tek yerde gizler.

**Dosyalar:**
- `src/ApartmentManagement.Domain/Entities/BaseEntity.cs`, `.../Entities/Person.cs`
- `src/ApartmentManagement.Domain/Exceptions/DomainException.cs`
- `src/ApartmentManagement.Infrastructure/Repositories/Repository.cs`

**Kod (`src/ApartmentManagement.Infrastructure/Repositories/Repository.cs`):**

```csharp
public abstract class Repository<T> : IRepository<T>
    where T : BaseEntity
{
    protected Repository(AppDbContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }
    // ...
    /// <summary>Temel sorgu; alt sınıflar navigasyonları eklemek için ezer (Include).</summary>
    protected virtual IQueryable<T> Query() => Set;

    /// <summary>Listelerin her zaman aynı sırada gelmesi için varsayılan sıralama.</summary>
    protected virtual IQueryable<T> ApplyDefaultOrder(IQueryable<T> query) => query.OrderBy(e => e.Id);
}
```

**Servis tarafında soyutlama:** `MaintenanceRequestService`, yapay zekâyı yalnızca
`IRequestClassificationService` arayüzü üzerinden bilir. ML.NET'in adı bile bu katmanda geçmez
(`src/ApartmentManagement.Application/Services/MaintenanceRequestService.cs`):

```csharp
    public async Task<ClassificationResult> SuggestClassificationAsync(
        string description,
        CancellationToken ct = default)
    {
        var text = MaintenanceRequestValidator.ValidateDescriptionForSuggestion(description);
        return await _classifier.ClassifyAsync(text, ct);
    }
```

**Sunumda nasıl gösterilir:**
1. Bir metoda `var p = new Person();` yazın: derleyici "abstract sınıftan örnek oluşturulamaz"
   (CS0144) hatası verir.
2. `Resident` sınıfından `GetRoleDescription()` override'ını geçici olarak silin: derleyici
   "abstract üye uygulanmadı" (CS0534) hatası verir. Sonra geri alın.
3. Testler:
   - `tests/ApartmentManagement.Domain.Tests/Entities/PolymorphismTests.cs` → `Entities_ShareBaseEntityHierarchy` (`Assert.True(typeof(Person).IsAbstract)`)
   - `tests/ApartmentManagement.Domain.Tests/Exceptions/DomainExceptionTests.cs` → `AllDomainExceptions_CanBeCaughtAsDomainException` (`Assert.True(typeof(DomainException).IsAbstract)`)

---

## 5. Arayüzler (Interfaces)

**Basit tanım:** Arayüz bir **sözleşmedir**: "bu metotlar olacak" der ama nasıl yapılacağını
söylemez. Bir sınıf yalnızca **bir** sınıftan kalıtım alabilir ama **birden çok** arayüzü
uygulayabilir.

**İlgili arayüzler ve uygulamaları:**

| Arayüz | Dosya | Gerçek uygulama | Test için sahte (fake) uygulama |
|---|---|---|---|
| `IRepository<T>` | `src/ApartmentManagement.Domain/Interfaces/IRepository.cs` | `Repository<T>` (Infrastructure) | `FakeRepository<T>` (`tests/ApartmentManagement.Application.Tests/Fakes/FakeRepositories.cs`) |
| `IApartmentRepository`, `IResidentRepository`, `IBuildingManagerRepository`, `IMaintenanceRequestRepository` | `src/ApartmentManagement.Domain/Interfaces/` | `src/ApartmentManagement.Infrastructure/Repositories/*Repository.cs` | `Fake*Repository` |
| `IUnitOfWork` | `src/ApartmentManagement.Domain/Interfaces/IUnitOfWork.cs` | `UnitOfWork` (`src/ApartmentManagement.Infrastructure/Repositories/UnitOfWork.cs`) | `FakeUnitOfWork` |
| `IRequestClassificationService` | `src/ApartmentManagement.Application/Interfaces/IRequestClassificationService.cs` | `MlNetRequestClassificationService` (`src/ApartmentManagement.AI/Classification/`) | `FakeClassificationService` (`tests/ApartmentManagement.Application.Tests/Fakes/FakeClassificationService.cs`) |
| `IApartmentService`, `IResidentService`, `IMaintenanceRequestService`, `IDashboardService`, `IReportService`, `IContactDirectoryService` | `src/ApartmentManagement.Application/Interfaces/` | `src/ApartmentManagement.Application/Services/*Service.cs` | — |
| `IEquatable<PhoneNumber>` (.NET) | — | `PhoneNumber` | — |
| `IEntityTypeConfiguration<T>` (EF Core) | — | `src/ApartmentManagement.Infrastructure/Persistence/Configurations/*Configuration.cs` | — |

**Kod (`src/ApartmentManagement.Domain/Interfaces/IRepository.cs`):**

```csharp
public interface IRepository<T>
    where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);

    void Update(T entity);

    void Remove(T entity);

    Task<int> CountAsync(CancellationToken ct = default);
}
```

**Arayüz kalıtımı:** `IApartmentRepository : IRepository<Apartment>` ortak CRUD metotlarını
devralır ve daireye özgü sorguları (`ExistsByNumberAsync`, `HasResidentsAsync` ...) ekler.

**Birden çok arayüz uygulama:** `MlNetRequestClassificationService` aynı anda üç arayüzü
uygular (`src/ApartmentManagement.AI/Classification/MlNetRequestClassificationService.cs`):

```csharp
public sealed class MlNetRequestClassificationService : IRequestClassificationService, IModelTrainingService, IDisposable
```

> AI katmanı başka bir ekip üyesi tarafından hâlâ geliştiriliyor; yukarıdaki satır yazıldığı
> andaki koddan alındı.

**Sunumda nasıl gösterilir:**
1. `FakeClassificationService` ile `MlNetRequestClassificationService` sınıflarını yan yana açın.
   İkisi de `IRequestClassificationService` arayüzünü uygular. `MaintenanceRequestService` hangisiyle
   çalıştığını bilmez. Testlerde sahte olan, uygulamada gerçek olan verilir.
2. Testler (gerçek veritabanı veya ML modeli olmadan servis testi):
   - `tests/ApartmentManagement.Application.Tests/Services/MaintenanceRequestServiceTests.cs` → `SuggestClassificationAsync_DelegatesTrimmedDescriptionToAi`, `SuggestClassificationAsync_TooShort_ThrowsAndDoesNotCallAi`

   ```bash
   dotnet test tests/ApartmentManagement.Application.Tests --filter "FullyQualifiedName~SuggestClassificationAsync"
   ```

---

## 6. Koleksiyonlar ve LINQ

**Basit tanım:** Koleksiyonlar birden çok nesneyi tutan yapılardır: `List<T>` (sıralı liste),
`Dictionary<TKey,TValue>` (anahtar → değer sözlüğü), `IEnumerable<T>` / `IReadOnlyCollection<T>` /
`IReadOnlyList<T>` (salt-okunur görünümler). **LINQ**, koleksiyonlar üzerinde `Where` (filtrele),
`OrderBy` (sırala), `GroupBy` (grupla), `Select` (dönüştür), `Count`, `Any` gibi sorgular yazmayı sağlar.

### 6.1 Dictionary — durum geçiş kuralları

`src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs`:

```csharp
    private static readonly Dictionary<RequestStatus, RequestStatus[]> AllowedTransitions = new()
    {
        [RequestStatus.Pending] = [RequestStatus.InProgress, RequestStatus.Cancelled],
        [RequestStatus.InProgress] = [RequestStatus.Completed, RequestStatus.Cancelled, RequestStatus.Pending],
        [RequestStatus.Completed] = [],
        [RequestStatus.Cancelled] = []
    };
    // ...
    public static IReadOnlyList<RequestStatus> GetAllowedTransitions(RequestStatus from) =>
        AllowedTransitions.TryGetValue(from, out var targets) ? targets : [];
```

Tüm kurallar tek bir tabloda durur. İç içe `if/else` yazılmaz. `GetAllowedTransitions` arayüzde
yalnızca geçerli seçenekleri listelemek için de kullanılır (`MaintenanceRequestDto` içinde).

### 6.2 List + IReadOnlyCollection — `Apartment.Residents`

Bölüm 1'deki `_residents` alanı. İçeride `List<Resident>` olarak tutulur, dışarıya
`IReadOnlyCollection<Resident>` olarak verilir.

### 6.3 LINQ GroupBy → Dictionary — raporlar

`src/ApartmentManagement.Application/Services/ReportService.cs`:

```csharp
    private static Dictionary<TEnum, int> CountByEnum<TEnum>(
        IEnumerable<MaintenanceRequest> requests,
        Func<MaintenanceRequest, TEnum> keySelector)
        where TEnum : struct, Enum
    {
        var counts = requests
            .GroupBy(keySelector)
            .ToDictionary(g => g.Key, g => g.Count());

        return Enum.GetValues<TEnum>().ToDictionary(value => value, value => counts.GetValueOrDefault(value));
    }
```

Aynı metot kategori, öncelik ve durum için çağrılır: `CountByEnum(requests, r => r.Category)`.
Hiç talebi olmayan enum değeri de sözlükte `0` olarak bulunur.

### 6.4 Where + OrderBy + Select — açık, yüksek öncelikli talepler

`ReportService.GetRequestReportAsync`:

```csharp
        var openHighPriority = requests
            .Where(r => r.IsOpen && r.Priority == RequestPriority.High)
            .OrderBy(r => r.CreatedAt)
            .Select(r => r.ToDto())
            .ToList();
```

### 6.5 Diğer örnekler

- `ApartmentService.MapWithResidentCountsAsync` sakinleri `GroupBy(r => r.ApartmentId)` ile
  gruplayıp `Dictionary<int, int>` oluşturur. Her daire için ayrı sorgu atılmaz
  (`src/ApartmentManagement.Application/Services/ApartmentService.cs`).
- `DbSeeder` daireleri `ToDictionary(a => a.ApartmentNumber)` ile numaraya göre bulur
  (`src/ApartmentManagement.Infrastructure/Persistence/Seed/DbSeeder.cs`).
- `ClassificationResult.CategoryScores` → `IReadOnlyDictionary<RequestCategory, float>` (her kategori
  için AI olasılığı, `src/ApartmentManagement.Application/DTOs/ClassificationResult.cs`).
- **`IQueryable` ve `IEnumerable` farkı:** `MaintenanceRequestRepository.FilterAsync` içinde
  kategori/öncelik/durum filtreleri `IQueryable` üzerinde kurulur ve **SQL `WHERE`** olarak
  veritabanında çalışır. Metin araması ise `ToListAsync` sonrasında **bellekte** (`IEnumerable`)
  yapılır, çünkü Türkçe karakter duyarsız olması gerekir
  (`src/ApartmentManagement.Infrastructure/Repositories/MaintenanceRequestRepository.cs`).

**Sunumda nasıl gösterilir:**
1. `dotnet run --project src/ApartmentManagement.DemoConsole -- report` komutuyla (Linux'ta doğrulandı) kategori/öncelik/durum sayılarını gösterin
   ve bu sayıların `CountByEnum` metodundaki tek bir `GroupBy` ile üretildiğini anlatın.
2. Bir talebin durum açılır listesinde yalnızca izin verilen durumların göründüğünü gösterin
   (`AllowedTransitions` sözlüğü).
3. Testler:
   - `tests/ApartmentManagement.Application.Tests/Services/ReportServiceTests.cs` → `GetRequestReportAsync_GroupsByCategoryPriorityAndStatus`, `GetRequestReportAsync_EmptyData_ContainsEveryEnumKeyWithZero`, `GetRequestReportAsync_OpenHighPriority_ExcludesClosedAndOtherPriorities`
   - `tests/ApartmentManagement.Domain.Tests/Entities/MaintenanceRequestTests.cs` → `GetAllowedTransitions_ReturnsRulesForEachStatus`
   - `tests/ApartmentManagement.Application.Tests/Services/ApartmentServiceTests.cs` → `GetAllAsync_ReturnsResidentCountsAndSortsByFloor`

   ```bash
   dotnet test tests/ApartmentManagement.Application.Tests --filter "FullyQualifiedName~ReportServiceTests"
   ```

---

## 7. İstisna Yönetimi (Exception Handling)

**Basit tanım:** Hatalı bir durumda programın çökmesi yerine hatanın **fırlatılması** (`throw`),
uygun yerde **yakalanması** (`try/catch`) ve kullanıcıya anlaşılır bir mesaj gösterilmesidir.

### 7.1 Hiyerarşi

```text
Exception
└── DomainException (abstract)                 src/ApartmentManagement.Domain/Exceptions/DomainException.cs
    ├── DomainValidationException(field, msg)  geçersiz alan        (…/DomainValidationException.cs)
    ├── InvalidStatusTransitionException       yasak durum geçişi   (…/InvalidStatusTransitionException.cs)
    ├── EntityNotFoundException(name, id)      kayıt yok            (…/EntityNotFoundException.cs)
    ├── DuplicateEntityException(name, key)    tekrar eden kayıt    (…/DuplicateEntityException.cs)
    ├── BusinessRuleException(msg)             genel iş kuralı      (…/BusinessRuleException.cs)
    └── DatabaseOperationException(kind, inner) veritabanı kısıtı   src/ApartmentManagement.Infrastructure/Persistence/DatabaseOperationException.cs
```

Tüm mesajlar **Türkçedir** ve kullanıcıya doğrudan gösterilebilir. Teknik ayrıntı (SQL hatası)
yalnızca `InnerException` içinde saklanır.

### 7.2 Nerede fırlatılır?

| Fırlatan | İstisna | Örnek mesaj |
|---|---|---|
| `Guard.RequiredText`, `Guard.InRange` ... (`src/ApartmentManagement.Domain/Common/Guard.cs`) | `DomainValidationException` | "Daire numarası boş olamaz." |
| `PhoneNumber.Create` | `DomainValidationException` | "Geçerli bir telefon numarası giriniz (örn. 0532 123 45 67)." |
| `MaintenanceRequest.ChangeStatus` | `InvalidStatusTransitionException` | "Tamamlanan bir talebin durumu değiştirilemez." |
| `ApartmentService.EnsureNumberIsUniqueAsync` | `DuplicateEntityException` | "Daire zaten kayıtlı: A-1." |
| `*Service.GetExistingAsync` | `EntityNotFoundException` | "Talep bulunamadı (Id: 5)." |
| `ApartmentService.DeleteAsync`, `ResidentService.DeleteAsync`, `MaintenanceRequestService.UpdateAsync` | `BusinessRuleException` | "Bu daireye kayıtlı sakinler olduğu için silinemez. …" |
| `UnitOfWork.SaveChangesAsync` | `DatabaseOperationException` | "Aynı bilgilere sahip bir kayıt zaten mevcut (örn. aynı daire numarası)." |

**Kod (`src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs`):**

```csharp
    public void ChangeStatus(RequestStatus newStatus)
    {
        Guard.DefinedEnum(newStatus, nameof(Status), "talep durumu");

        if (newStatus == Status)
        {
            return;
        }

        if (!CanChangeStatusTo(newStatus))
        {
            throw new InvalidStatusTransitionException(Status, newStatus);
        }
```

### 7.3 Nerede yakalanır ve çevrilir? (`UnitOfWork`)

Veritabanı hatası (`DbUpdateException`) Infrastructure katmanında yakalanır ve bir
`DomainException` türevine **çevrilir**. Böylece arayüz SQL ayrıntısını hiç görmez.
`when` ile yazılan **istisna filtresi** yalnızca belirli `InvalidOperationException`'ları yakalar.

`src/ApartmentManagement.Infrastructure/Repositories/UnitOfWork.cs`:

```csharp
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            DiscardPendingChanges();
            throw new DatabaseOperationException(Classify(ex), ex);
        }
        catch (InvalidOperationException ex) when (IsSeveredRequiredRelationship(ex))
        {
            DiscardPendingChanges();
            throw new DatabaseOperationException(DatabaseErrorKind.ForeignKeyConstraint, ex);
        }
```

`Classify` metodu SQLite hata koduna bakar (2067/1555 = UNIQUE/PRIMARY KEY, 787 = FOREIGN KEY)
ve doğru Türkçe mesajı seçer. `DiscardPendingChanges` başarısız değişiklikleri geri alır.
Böylece bir hata sonraki kayıtları da bozmaz.

### 7.4 Arayüzde yakalama

Arayüz, **tek bir** `DomainException` yakalama noktasıyla tüm iş kuralı hatalarını yakalar ve
`ex.Message`'ı gösterir. Diğer hatalar günlüğe yazılır ve kullanıcıya genel bir Türkçe mesaj gösterilir.

DemoConsole (`src/ApartmentManagement.DemoConsole/Program.cs`, Linux'ta doğrulandı). Hata türüne göre
farklı çıkış kodu döner (1 = iş kuralı, 2 = kullanım hatası, 3 = beklenmeyen hata):

```csharp
catch (DomainException ex)
{
    // İş kuralı hataları: mesaj Türkçedir ve kullanıcıya gösterilmek üzere yazılmıştır.
    ConsoleOutput.Error(ex.Message);
    return 1;
}
catch (Exception ex)
{
    ConsoleOutput.Error("Beklenmeyen bir hata oluştu. Teknik ayrıntılar aşağıdadır.");
    Console.Error.WriteLine(ex);
    return 3;
}
```

Desktop (`src/ApartmentManagement.Desktop/Common/UiErrorHandler.cs`, derlendi; çalıştırma DOĞRULANMADI)
aynı işi **tür desenli `switch`** ile yapar: `case DomainException` → "Uyarı" kutusu;
`case IOException or UnauthorizedAccessException` → "Dosya Hatası"; `default` → günlüğe yaz + genel mesaj.
Beklenmeyen hatalar `%LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log` dosyasına yazılır.

Aynı fikir testte gösterilir
(`tests/ApartmentManagement.Domain.Tests/Exceptions/DomainExceptionTests.cs` → `CatchDomainException_CatchesValidationFromEntity`):

```csharp
        try
        {
            _ = new Apartment("", 1);
        }
        catch (DomainException ex)
        {
            caughtMessage = ex.Message;
        }

        Assert.Equal("Daire numarası boş olamaz.", caughtMessage);
```

### 7.5 İstisnasız alternatif: `TryCreate`

`PhoneNumber.TryCreate(string?, out PhoneNumber?)` hata fırlatmadan `bool` döner. Bu, formda
kullanıcı yazarken anlık doğrulama için uygundur (.NET'teki `int.TryParse` kalıbı).

**Sunumda nasıl gösterilir:**
1. `dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo.db demo` komutunu çalıştırın (Linux'ta doğrulandı). Senaryo talebi önce
   "İşlemde", sonra "Tamamlandı" yapar, ardından "Beklemede" yapmayı dener:
   **"Reddedildi [InvalidStatusTransitionException]: Tamamlanan bir talebin durumu değiştirilemez."**
   Aynı senaryo sakini olan daireyi silmeyi ("Bu daireye kayıtlı sakinler olduğu için silinemez. …")
   ve aynı numaralı ikinci daireyi ("Daire zaten kayıtlı: DEMO-15.") da dener.
2. Desktop'ta aynı denemeler "Uyarı" kutusunda görünür (Desktop — DOĞRULANMADI).
3. Aynı daire numarası küçük harfle ("a-1") girilse bile reddedilir: numara önce büyük harfe çevrilir.
4. Testler:
   - `tests/ApartmentManagement.Domain.Tests/Entities/MaintenanceRequestTests.cs` → `ChangeStatus_FromCompleted_HasTurkishMessage`, `ChangeStatus_PendingToCompleted_HasDescriptiveTurkishMessage`, `ChangeStatus_ForbiddenTransition_ThrowsAndKeepsStatus`
   - `tests/ApartmentManagement.Application.Tests/Services/MaintenanceRequestServiceTests.cs` → `ChangeStatusAsync_FromCompleted_ThrowsInvalidStatusTransition`
   - `tests/ApartmentManagement.Application.Tests/Services/ApartmentServiceTests.cs` → `DeleteAsync_WithResidents_ThrowsBusinessRule`, `CreateAsync_DuplicateNumberDifferentCase_ThrowsDuplicateEntity`
   - `tests/ApartmentManagement.Infrastructure.Tests/Repositories/ApartmentRepositoryTests.cs` → `DuplicateApartmentNumber_ThrowsUniqueConstraintError`, `DeletingApartmentWithResidents_IsRestrictedByForeignKey`, `AfterFailedSave_FailedChangesAreDiscarded_AndNextSaveSucceeds`

   ```bash
   dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~ChangeStatus_FromCompleted"
   dotnet test tests/ApartmentManagement.Infrastructure.Tests --filter "FullyQualifiedName~DuplicateApartmentNumber_ThrowsUniqueConstraintError"
   ```

---

## 8. Değer Nesnesi (Value Object) — `PhoneNumber`

**Basit tanım:** Kimliği (Id) olmayan, **değeriyle** tanımlanan ve oluşturulduktan sonra
**değişmeyen** (immutable) küçük nesnedir. İki telefon numarası aynı rakamlara sahipse eşittir;
hangi `new` ile oluşturuldukları önemli değildir.

**Sınıf:** `PhoneNumber` (`sealed`, `IEquatable<PhoneNumber>`)

**Dosya:** `src/ApartmentManagement.Domain/ValueObjects/PhoneNumber.cs`

**Açıklama:**
- Yapıcı `private`. Nesne yalnızca `PhoneNumber.Create(...)` (geçersizse istisna) veya
  `PhoneNumber.TryCreate(...)` ile oluşturulur. Geçersiz telefon numarası **var olamaz**.
- "0532 123 45 67", "+90 (532) 123-45-67", "5321234567" gibi girdiler tek biçime,
  `"05321234567"` (11 hane) biçimine **normalleştirilir**.
- `Value` yalnızca `get`. Değiştirmek için yeni nesne oluşturulur (`Person.UpdateContactInfo`).
- `Equals`, `GetHashCode`, `==`, `!=` değere göre çalışır.
- Veritabanında `PhoneNumberConverter` ile düz metin (`TEXT`, 11 karakter) olarak saklanır
  (`src/ApartmentManagement.Infrastructure/Persistence/Converters/PhoneNumberConverter.cs`).

**Kod:**

```csharp
public sealed class PhoneNumber : IEquatable<PhoneNumber>
{
    // ...
    private PhoneNumber(string value)
    {
        Value = value;
    }

    /// <summary>Normalleştirilmiş değer: 0 ile başlayan 11 hane, örn. "05321234567".</summary>
    public string Value { get; }
```

```csharp
    public bool Equals(PhoneNumber? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is PhoneNumber other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    public static bool operator ==(PhoneNumber? left, PhoneNumber? right) => Equals(left, right);

    public static bool operator !=(PhoneNumber? left, PhoneNumber? right) => !Equals(left, right);
```

**Sunumda nasıl gösterilir:**
1. `dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo.db demo` (Linux'ta doğrulandı): 2. adımda sakin "+90 555 000 99 99" ile eklenir
   ve "Tel=0555 000 99 99 (telefon normalize edildi)" yazılır. 3. adımda "12345" denenir:
   "Reddedildi [DomainValidationException]: Geçerli bir telefon numarası giriniz (örn. 0532 123 45 67)."
2. Desktop sakin formunda aynı davranış (Desktop — DOĞRULANMADI). Veritabanında telefonlar
   11 hane olarak saklanır; örnek verilerde `05550000001` gibi
   (`sqlite3 ./demo.db "SELECT FirstName, PhoneNumber FROM People LIMIT 3"`). Demo senaryosu kendi
   sakinini sonunda sildiği için onun numarası veritabanında kalmaz.
3. Testler:
   - `tests/ApartmentManagement.Domain.Tests/ValueObjects/PhoneNumberTests.cs` → `Create_WithValidInput_Normalizes`, `Create_WithInvalidInput_ThrowsWithTurkishMessage`, `Equality_IsByValue`, `FormatForDisplay_GroupsDigits`, `TryCreate_ReturnsResultWithoutThrowing`
   - `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MappingTests.cs` → `PhoneNumber_IsStoredNormalized_AndRoundTripsAsValueObject`

   ```bash
   dotnet test tests/ApartmentManagement.Domain.Tests --filter "FullyQualifiedName~PhoneNumberTests"
   ```

---

## 9. Bağımlılık Enjeksiyonu (Dependency Injection, DI)

**Basit tanım:** Bir sınıf ihtiyaç duyduğu nesneleri kendisi `new` ile oluşturmaz. Bunları
**yapıcı (constructor) parametresi** olarak dışarıdan alır. Kimin hangi nesneyi alacağını bir
**DI kapsayıcısı** (`IServiceCollection`) belirler.

**İlgili sınıflar/dosyalar:**
- Constructor injection: tüm servisler, ör. `MaintenanceRequestService`
  (`src/ApartmentManagement.Application/Services/MaintenanceRequestService.cs`)
- Kayıt uzantı metotları:
  - `AddApplication()` → `src/ApartmentManagement.Application/DependencyInjection.cs` (servisler, **Scoped**)
  - `AddInfrastructure(connectionString)` → `src/ApartmentManagement.Infrastructure/DependencyInjection.cs` (DbContext, depolar, UnitOfWork, DatabaseInitializer; **Scoped**)
  - `AddAiClassification(options)` → `src/ApartmentManagement.AI/DependencyInjection.cs` (ML.NET servisi, **Singleton**: model bir kez yüklenir)
- Bileşim kökü (composition root): `src/ApartmentManagement.Desktop/Program.cs` (`BuildServices`) ve
  `src/ApartmentManagement.DemoConsole/CompositionRoot.cs` (`Build`). İkisi de
  `AddApplication()`, `AddInfrastructure(connectionString)`, `AddAiClassification(aiOptions)` çağırır ve
  `ValidateScopes = true` ile sağlayıcı (provider) oluşturur.
- Kapsam başına işlem: `ServiceRunner` (Desktop: `Common/ServiceRunner.cs`, DemoConsole: `ServiceRunner.cs`)
  her kullanıcı işlemi için yeni bir DI kapsamı açar.

**Kod (`MaintenanceRequestService` yapıcısı):**

```csharp
    public MaintenanceRequestService(
        IMaintenanceRequestRepository requests,
        IResidentRepository residents,
        IApartmentRepository apartments,
        IRequestClassificationService classifier,
        IUnitOfWork unitOfWork)
    {
        _requests = requests;
        _residents = residents;
        _apartments = apartments;
        _classifier = classifier;
        _unitOfWork = unitOfWork;
    }
```

**Kod (`src/ApartmentManagement.Application/DependencyInjection.cs`):**

```csharp
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IApartmentService, ApartmentService>();
        services.AddScoped<IResidentService, ResidentService>();
        services.AddScoped<IMaintenanceRequestService, MaintenanceRequestService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IContactDirectoryService, ContactDirectoryService>();
        return services;
    }
```

**Neden önemli?** Testte aynı servise sahte depolar ve sahte AI verilir
(`tests/ApartmentManagement.Application.Tests/DependencyInjectionTests.cs`). Gerçek veritabanı
veya ML modeli gerekmez. Servis kodunda tek satır değişmez.

**Sunumda nasıl gösterilir:**
1. `MaintenanceRequestService` içinde hiç `new ApartmentRepository(...)` veya `new AppDbContext(...)`
   olmadığını gösterin. Her şey yapıcıdan gelir.
2. `DependencyInjectionTests` dosyasında `services.AddApplication()` çağrısından sonra sahte
   depoların kaydedildiğini gösterin.
3. Testler:
   - `tests/ApartmentManagement.Application.Tests/DependencyInjectionTests.cs` → `AddApplication_RegistersAllServicesAsScoped_AndTheyResolve`
   - `tests/ApartmentManagement.Infrastructure.Tests/DependencyInjectionTests.cs` → `AddInfrastructure_RegistersAllServicesAsScoped`, `AddInfrastructure_WithFileDatabase_InitializesAndQueriesEndToEnd`

   ```bash
   dotnet test --filter "FullyQualifiedName~DependencyInjectionTests"
   ```

---

## 10. Sorumlulukların Ayrılması (Separation of Concerns) / Katmanlar

**Basit tanım:** Her parçanın (sınıf, katman) **tek bir işi** olmalıdır. İş kuralı, veritabanı
ve ekran kodu birbirine karışmaz.

| Katman | Proje | Sorumluluk | Kanıt |
|---|---|---|---|
| Domain | `src/ApartmentManagement.Domain` | Varlıklar, iş kuralları, istisnalar, depo arayüzleri | `.csproj` dosyasında **hiç** paket/proje referansı yok: EF Core'u bilmez |
| Application | `src/ApartmentManagement.Application` | Kullanım senaryoları (servisler), DTO'lar, doğrulayıcılar, eşlemeler | Yalnızca Domain'e ve `Microsoft.Extensions.DependencyInjection.Abstractions` paketine referans verir |
| Infrastructure | `src/ApartmentManagement.Infrastructure` | EF Core + SQLite, depolar, UnitOfWork, migration, seed | Yalnızca Domain'e proje referansı verir; Domain arayüzlerini uygular |
| AI | `src/ApartmentManagement.AI` | ML.NET ile kategori/öncelik önerisi | `IRequestClassificationService` arayüzünü uygular |
| Desktop / DemoConsole | `src/ApartmentManagement.Desktop`, `src/ApartmentManagement.DemoConsole` | Ekran / komut satırı, bileşim kökü | Formlarda/komutlarda yalnızca `I*Service` çağrıları var; DemoConsole Linux'ta doğrulandı, Desktop yalnızca derlendi |

**Sınıf düzeyinde ayrım örnekleri:**
- **Kalıcılık bilgisi (persistence ignorance):** Varlıklarda `[Table]`, `[MaxLength]` gibi EF
  öznitelikleri **yoktur**. Tablo eşlemesi ayrı sınıflardadır, ör.
  `src/ApartmentManagement.Infrastructure/Persistence/Configurations/MaintenanceRequestConfiguration.cs`.
- **DTO ve eşleme:** Arayüz varlıkları değil `record` DTO'ları görür (`src/ApartmentManagement.Application/DTOs/`).
  Dönüştürme `Mappings/*Mappings.cs` içindeki `ToDto()` uzantı metotlarıyla yapılır.
- **Doğrulama iki seviyede:** `Validators/*Validator.cs` form girdisini (ör. "sakin seçilmedi")
  kontrol eder. Alan kuralları (uzunluk, kat aralığı) Domain'dedir ve tekrar yazılmaz
  (`ApartmentValidator` içindeki yorum).
- **Kayıt tek noktada:** Depolar `SaveChanges` çağırmaz. Kaydı `IUnitOfWork.SaveChangesAsync` yapar.

**Sunumda nasıl gösterilir:**
1. `src/ApartmentManagement.Domain/ApartmentManagement.Domain.csproj` dosyasını açın. Referans
   olmadığını gösterin. "Domain hiçbir şeye bağlı değil, o yüzden en kolay test edilen katman."
2. Aynı servislerin hem WinForms hem DemoConsole tarafından kullanıldığını anlatın:
   `src/ApartmentManagement.Desktop/Program.cs` ve `src/ApartmentManagement.DemoConsole/CompositionRoot.cs`
   aynı üç kayıt metodunu çağırır.
3. Testler: Domain testleri (`tests/ApartmentManagement.Domain.Tests`) veritabanı olmadan,
   Application testleri sahte depolarla, Infrastructure testleri gerçek bellek içi SQLite ile çalışır.
   Her katman kendi başına test edilebilir.

---

## Ek: Generic (genel) tipler

- `IRepository<T> where T : BaseEntity`: tek arayüz tüm varlık türleri için çalışır. `where`
  kısıtı yalnızca `BaseEntity` türevlerine izin verir (böylece `e.Id` kullanılabilir).
- `Repository<T>` (Infrastructure) ve testteki `FakeRepository<T>` aynı fikri uygular.
- `ReportService.CountByEnum<TEnum>(...) where TEnum : struct, Enum`: tek metot üç farklı enum için
  çalışır (bölüm 6.3).
- `Guard.DefinedEnum<TEnum>` (`src/ApartmentManagement.Domain/Common/Guard.cs`): her enum için
  "tanımlı değer mi?" kontrolü.

---

## Hocanın sorabileceği sorular

**1. Neden `Person` için interface değil de abstract class kullandınız?**
`Person` sınıfının **ortak verisi ve kodu** var: `FirstName`, `LastName`, `PhoneNumber`,
`Rename()`, doğrulama ve `ToString()`. Interface (C#'ta varsayılan metotlar hariç) yalnızca
sözleşme verir, alan/durum tutamaz. Abstract class ise hem ortak kodu paylaştırır hem de
`abstract GetRoleDescription()` ile alt sınıfı zorlar. Depolar ve AI içinse yalnızca sözleşme
gerektiği için interface (`IRepository<T>`, `IRequestClassificationService`) seçildi.

**2. Neden setter'lar `private`? Formdan değer nasıl değişiyor?**
Geçersiz bir nesne oluşmasın diye. Form, `apartment.Floor = 300` yazamaz. Servis
`apartment.UpdateDetails(number, floor)` çağırır; metot önce doğrular, sonra atar. Kural tek
yerdedir ve atlanamaz. (`Apartment.cs`, `UpdateDetails_WithInvalidFloor_ThrowsAndKeepsOldValues` testi.)

**3. EF Core `private set` ve `private` yapıcı ile nasıl çalışıyor?**
EF Core yansıma (reflection) ile `private` parametresiz yapıcıyı ve `private set` özellikleri
kullanabilir. `Residents` koleksiyonu için `_residents` alanı açıkça belirtildi
(`ApartmentConfiguration`: `HasField("_residents")`).

**4. Durum geçişleri için neden `Dictionary` kullandınız, `if/switch` değil?**
Kurallar **veri** olarak tek bir tabloda durur: okunması kolaydır, yeni bir kural tek satırla
eklenir. Aynı tablo arayüzde "izin verilen durumlar" listesini de üretir
(`GetAllowedTransitions`). Kural ile arayüz arasında tutarsızlık oluşmaz.

**5. Depolar için neden interface kullandınız?**
**Test edilebilirlik** ve **gevşek bağlılık** için. Application servisleri yalnızca
`IApartmentRepository` gibi arayüzleri bilir. Testlerde `FakeApartmentRepository` (bellekte
`List<T>`) verilir, veritabanı gerekmez. İleride SQLite yerine SQL Server kullanılırsa servisler
değişmez (Dependency Inversion ilkesi).

**6. Polimorfizmi nerede kullandınız? `is` / `switch` ile tür kontrolü yapsaydınız ne olurdu?**
`ContactDirectoryService` içinde `List<Person>` üzerinde `GetRoleDescription()` çağrılır; her
nesne kendi override'ını çalıştırır. Tür kontrolü yapılsaydı, yeni bir kişi türü (ör.
`Doorman`/Kapıcı) eklendiğinde her `switch` güncellenmek zorunda kalırdı. Polimorfizmle yalnızca
yeni sınıf yazılır (Open/Closed ilkesi).

**7. `PhoneNumber` neden `string` değil de ayrı bir sınıf?**
Telefon numarasının kuralları (biçim, normalleştirme, gösterim) tek yerde toplanır. Bir
`PhoneNumber` nesnesi varsa geçerli olduğu **garantidir**. Değere göre eşitlik sayesinde
"0532…" ile "+90 532…" aynı numara sayılır. Veritabanında yine düz metin saklanır (`PhoneNumberConverter`).

**8. Neden kendi istisna sınıflarınızı yazdınız? Neden `DomainException` abstract?**
Arayüz tek bir `catch (DomainException ex)` ile tüm iş kuralı hatalarını yakalayıp Türkçe
mesajı güvenle gösterebilsin diye. Abstract olması, "genel bir domain hatası" fırlatılmasını
engeller; her hata anlamlı bir alt türdür (`EntityNotFoundException`, `BusinessRuleException` ...).
Veritabanı hataları da `UnitOfWork` içinde `DatabaseOperationException`'a çevrilir. Kullanıcı
SQL mesajı görmez.

**9. Sakini olan daireyi silmeyi iki yerde mi engelliyorsunuz?**
Evet, bilinçli olarak. `ApartmentService.DeleteAsync` önce kontrol eder ve anlaşılır bir
`BusinessRuleException` fırlatır. Veritabanındaki `ON DELETE RESTRICT` yabancı anahtarı ise son
güvencedir: başka bir yoldan silinmeye çalışılsa bile veri bozulmaz
(`DeletingApartmentWithResidents_IsRestrictedByForeignKey` testi).

**10. Dependency Injection olmasaydı ne olurdu?**
Her servis `new AppDbContext(...)`, `new ApartmentRepository(...)` yazmak zorunda kalırdı.
Servis SQLite'a sıkı bağlanır ve test için gerçek veritabanı gerekirdi. DI ile nesneleri tek
yerde (bileşim kökü) bağlarız. Testlerde sahte nesneleri veririz.

**11. Bir sınıf birden çok sınıftan kalıtım alabilir mi?**
C#'ta hayır; sınıf yalnızca **bir** sınıftan türeyebilir. Ancak birden çok arayüzü uygulayabilir.
Örnek: `MlNetRequestClassificationService : IRequestClassificationService, IModelTrainingService, IDisposable`.

**12. `IReadOnlyCollection` döndürmek neden önemli?**
Dışarıdan `apartment.Residents.Add(...)` yazılamaz. Liste nesnenin kontrolünde kalır.
Bu da kapsüllemenin koleksiyonlara uygulanmış hâlidir (`Residents_IsReadOnlyCollection` testi).
