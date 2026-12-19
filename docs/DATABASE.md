# Veritabanı Belgesi (Database)

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Son güncelleme:** 2026-12-19

Bu belge veritabanının yapısını, ilişkilerini, dosyanın nerede durduğunu, nasıl oluşturulduğunu,
yedeklendiğini ve incelendiğini anlatır. Tüm bilgiler gerçek koddan alınmıştır:

- Migration: `src/ApartmentManagement.Infrastructure/Persistence/Migrations/20261219173040_InitialCreate.cs`
- Eşlemeler: `src/ApartmentManagement.Infrastructure/Persistence/Configurations/*.cs`
- Bağlam: `src/ApartmentManagement.Infrastructure/Persistence/Context/AppDbContext.cs`
- SQL betiği: `scripts/sql/InitialCreate.sql`

---

## 1. Teknoloji

| Konu | Seçim |
|---|---|
| Veritabanı | **SQLite**: sunucu gerektirmez, tek dosya, Windows ve Linux'ta aynı çalışır |
| Erişim | **Entity Framework Core 10** (`Microsoft.EntityFrameworkCore.Sqlite` 10.0.16) |
| Yaklaşım | **Code-first**: tablolar C# sınıflarından ve `IEntityTypeConfiguration<T>` eşlemelerinden üretilir |
| Migration | Tek migration: `InitialCreate` (`20261219173040_InitialCreate`) |
| Araç | Yerel araç `dotnet-ef` 10.0.16 (`dotnet-tools.json`) |

Neden SQLite seçildi: bkz. `docs/ARCHITECTURE.md` → ADR-002.

---

## 2. Tablolar

Üç tablo vardır: `Apartments`, `People`, `MaintenanceRequests`. EF Core ayrıca uygulanmış
migration'ları kaydetmek için `__EFMigrationsHistory` tablosunu oluşturur.

> **Uzunluklar hakkında:** SQLite `TEXT` sütunlarında uzunluk sınırını **zorlamaz**.
> Aşağıdaki "Uzunluk" değerleri EF Core modelinde tanımlıdır (`HasMaxLength`). Asıl kontrolü
> **Domain** katmanı yapar (`src/ApartmentManagement.Domain/Common/Guard.cs`). Örneğin 101
> karakterlik bir başlık veritabanına gelmeden reddedilir.

### 2.1 `Apartments` — Daireler

Varlık: `Apartment` (`src/ApartmentManagement.Domain/Entities/Apartment.cs`) ·
Eşleme: `ApartmentConfiguration.cs`

| Sütun | SQLite türü | Uzunluk | Boş olabilir mi? | Açıklama |
|---|---|---|---|---|
| `Id` | INTEGER | — | Hayır | Birincil anahtar, `AUTOINCREMENT` |
| `ApartmentNumber` | TEXT | 10 | Hayır | Kırpılmış ve büyük harfe çevrilmiş numara (örn. `A-3`). **Tekil (unique)** |
| `Floor` | INTEGER | — | Hayır | Kat (-5 … 200, Domain kontrol eder) |
| `Status` | TEXT | 20 | Hayır | Enum metin olarak: `Vacant`, `Occupied`, `UnderMaintenance` |
| `CreatedAt` | TEXT | — | Hayır | Oluşturulma zamanı (UTC) |

İndeksler:
- `IX_Apartments_ApartmentNumber`: **UNIQUE** (aynı daire numarası iki kez kaydedilemez).

### 2.2 `People` — Kişiler (TPH kalıtımı)

Varlıklar: soyut `Person` ve alt sınıfları `Resident` (sakin), `BuildingManager` (bina yöneticisi) ·
Eşlemeler: `PersonConfiguration.cs`, `ResidentConfiguration.cs`, `BuildingManagerConfiguration.cs`

**TPH (Table-Per-Hierarchy):** Kalıtım hiyerarşisindeki tüm sınıflar **tek tabloda** tutulur.
`PersonType` sütunu (discriminator, ayırt edici) satırın hangi sınıfa ait olduğunu söyler:
`"Resident"` veya `"BuildingManager"`. EF Core okurken bu değere bakar ve doğru C# nesnesini
(`Resident` veya `BuildingManager`) oluşturur.

| Sütun | SQLite türü | Uzunluk | Boş olabilir mi? | Kime ait? | Açıklama |
|---|---|---|---|---|---|
| `Id` | INTEGER | — | Hayır | Ortak | Birincil anahtar, `AUTOINCREMENT` |
| `FirstName` | TEXT | 50 | Hayır | Ortak | Ad |
| `LastName` | TEXT | 50 | Hayır | Ortak | Soyad |
| `PhoneNumber` | TEXT | 11 | Hayır | Ortak | `PhoneNumber` değer nesnesi, normalleştirilmiş 11 hane (örn. `05550000001`) |
| `Email` | TEXT | 100 | **Evet** | Ortak | İsteğe bağlı e-posta |
| `PersonType` | TEXT | 30 | Hayır | Ortak | Discriminator: `Resident` / `BuildingManager` |
| `Title` | TEXT | 100 | **Evet** (DB'de) | Yalnızca `BuildingManager` | Unvan (örn. "Site Yöneticisi") |
| `CompanyName` | TEXT | 150 | **Evet** | Yalnızca `BuildingManager` | Yönetim şirketi |
| `ApartmentId` | INTEGER | — | **Evet** (DB'de) | Yalnızca `Resident` | Sakinin dairesi → `Apartments.Id` |
| `CreatedAt` | TEXT | — | Hayır | Ortak | Oluşturulma zamanı (UTC) |

> **Neden `Title` ve `ApartmentId` veritabanında boş olabiliyor?** TPH'de bir alt sınıfa özgü
> sütun, diğer alt sınıfın satırlarında boş kalmak zorundadır. Yönetici satırında `ApartmentId`
> yoktur; sakin satırında `Title` yoktur. C# tarafında ise `Resident.ApartmentId` ve
> `BuildingManager.Title` **zorunludur**. Bu kuralı Domain yapıcıları ve EF Core modeli
> (`IsRequired()`) uygular.

`FullName` hesaplanan bir özelliktir ve sütunu **yoktur** (`builder.Ignore(p => p.FullName)`).

İndeksler:
- `IX_People_ApartmentId`: yabancı anahtar indeksi (EF Core otomatik oluşturur).
- `IX_People_LastName_FirstName`: soyad + ada göre sıralama/arama için bileşik indeks.

### 2.3 `MaintenanceRequests` — Arıza / bakım talepleri

Varlık: `MaintenanceRequest` (`src/ApartmentManagement.Domain/Entities/MaintenanceRequest.cs`) ·
Eşleme: `MaintenanceRequestConfiguration.cs`

| Sütun | SQLite türü | Uzunluk | Boş olabilir mi? | Açıklama |
|---|---|---|---|---|
| `Id` | INTEGER | — | Hayır | Birincil anahtar, `AUTOINCREMENT` |
| `Title` | TEXT | 100 | Hayır | Başlık (3–100 karakter, Domain kontrol eder) |
| `Description` | TEXT | 1000 | Hayır | Açıklama (5–1000 karakter) |
| `Category` | TEXT | 20 | Hayır | `Elevator`, `Electrical`, `Plumbing`, `Cleaning`, `Security`, `Other` |
| `Priority` | TEXT | 20 | Hayır | `Low`, `Medium`, `High` |
| `Status` | TEXT | 20 | Hayır | `Pending`, `InProgress`, `Completed`, `Cancelled` |
| `ResidentId` | INTEGER | — | Hayır | Talebi açan sakin → `People.Id` |
| `ApartmentId` | INTEGER | — | Hayır | Talebin dairesi → `Apartments.Id` |
| `UpdatedAt` | TEXT | — | **Evet** | Son değişiklik (UTC); hiç değişmediyse `NULL` |
| `AiSuggestedCategory` | TEXT | 20 | **Evet** | Yapay zekânın önerdiği kategori (öneri alınmadıysa `NULL`) |
| `AiConfidence` | REAL | — | **Evet** | Önerinin güven değeri (0…1) |
| `CreatedAt` | TEXT | — | Hayır | Oluşturulma zamanı (UTC) |

`IsAiSuggestionOverridden` ve `IsOpen` hesaplanan özelliklerdir; sütunları **yoktur**
(`builder.Ignore(...)`). "Kullanıcı AI önerisini değiştirdi mi?" bilgisi `AiSuggestedCategory`
ile `Category` karşılaştırılarak her seferinde hesaplanır.

> **Neden talepte hem `ResidentId` hem `ApartmentId` var?** `ApartmentId`, talep
> **oluşturulduğu andaki** dairenin kaydıdır (anlık görüntü / snapshot). Servis bu değeri formdan
> almaz, sakinin o anki dairesinden türetir (`MaintenanceRequestService.CreateAsync`). Sakin
> sonradan başka daireye taşınırsa eski talepleri eski dairede kalır. Bu bilinçli bir karardır
> (`ResidentService.UpdateAsync` içindeki yorum).

İndeksler:
- `IX_MaintenanceRequests_ResidentId`, `IX_MaintenanceRequests_ApartmentId`: yabancı anahtar indeksleri.
- `IX_MaintenanceRequests_Status`, `IX_MaintenanceRequests_Category`, `IX_MaintenanceRequests_Priority`:
  filtreleme ve rapor sorguları için (`builder.HasIndex(...)`).

---

## 3. Varlık-İlişki Diyagramı (ER)

```mermaid
erDiagram
    Apartments ||--o{ People : "ApartmentId (yalnızca Resident satırları)"
    Apartments ||--o{ MaintenanceRequests : "ApartmentId"
    People ||--o{ MaintenanceRequests : "ResidentId"

    Apartments {
        int Id PK
        string ApartmentNumber UK "max 10"
        int Floor
        string Status "enum metni, max 20"
        datetime CreatedAt "UTC"
    }
    People {
        int Id PK
        string PersonType "Resident | BuildingManager"
        string FirstName "max 50"
        string LastName "max 50"
        string PhoneNumber "11 hane"
        string Email "NULL olabilir"
        string Title "yalnızca BuildingManager"
        string CompanyName "yalnızca BuildingManager"
        int ApartmentId FK "yalnızca Resident"
        datetime CreatedAt "UTC"
    }
    MaintenanceRequests {
        int Id PK
        string Title "max 100"
        string Description "max 1000"
        string Category "enum metni"
        string Priority "enum metni"
        string Status "enum metni"
        int ResidentId FK
        int ApartmentId FK
        datetime UpdatedAt "NULL olabilir"
        string AiSuggestedCategory "NULL olabilir"
        float AiConfidence "NULL olabilir"
        datetime CreatedAt "UTC"
    }
```

---

## 4. İlişkiler ve silme davranışı

| İlişki | Yabancı anahtar | Tür | Silme davranışı | Tanımlandığı yer |
|---|---|---|---|---|
| Daire → Sakinler | `People.ApartmentId` → `Apartments.Id` | 1 – N | **Restrict** | `ResidentConfiguration` (`WithMany(a => a.Residents)`) |
| Sakin → Talepler | `MaintenanceRequests.ResidentId` → `People.Id` | 1 – N | **Restrict** | `MaintenanceRequestConfiguration` |
| Daire → Talepler | `MaintenanceRequests.ApartmentId` → `Apartments.Id` | 1 – N | **Restrict** | `MaintenanceRequestConfiguration` |

**Restrict ne demek?** İlişkili kaydı olan bir satır **silinemez**. Sakini olan daire silinemez.
Talebi olan sakin veya daire silinemez. Veritabanı silmeyi reddeder.

**Neden Cascade (zincirleme silme) değil?**
- Cascade olsaydı bir daireyi silmek, o dairenin **tüm sakinlerini ve tüm talep geçmişini** sessizce
  silerdi. Kullanıcı hatasıyla büyük veri kaybı olurdu.
- Kullanıcıya önce anlaşılır bir mesaj gösterilir. Servisler silmeden önce kontrol eder
  (`ApartmentService.DeleteAsync` → `HasResidentsAsync`/`HasRequestsAsync`,
  `ResidentService.DeleteAsync` → `HasRequestsAsync`) ve Türkçe bir `BusinessRuleException` fırlatır.
- Veritabanındaki `ON DELETE RESTRICT` **son güvencedir**. Kontrol bir şekilde atlansa bile
  `UnitOfWork` SQLite'ın yabancı anahtar hatasını yakalar ve Türkçe bir
  `DatabaseOperationException` mesajına çevirir ("İlişkili kayıtlar bulunduğu için işlem tamamlanamadı …").

**Yabancı anahtar denetimi açık mı?** Evet. `DatabasePaths.BuildConnectionString` bağlantı
cümlesine `ForeignKeys = true` ekler
(`src/ApartmentManagement.Infrastructure/Persistence/DatabasePaths.cs`). Ayrıca `AppDbContext`
yapıcısında `CascadeDeleteTiming = OnSaveChanges` ayarlıdır. İlişki kontrolleri `Remove()` anında
değil `SaveChanges` sırasında yapılır, böylece hatalar tek noktada (`UnitOfWork`) yakalanır.

İlgili testler:
- `tests/ApartmentManagement.Infrastructure.Tests/Repositories/ApartmentRepositoryTests.cs` → `DeletingApartmentWithResidents_IsRestrictedByForeignKey`, `DeletingApartment_WhoseResidentsAreTracked_ThrowsForeignKeyError`, `DuplicateApartmentNumber_ThrowsUniqueConstraintError`
- `tests/ApartmentManagement.Infrastructure.Tests/Repositories/ResidentRepositoryTests.cs` → `ResidentWithRequests_HasRequests_AndCannotBeDeleted`, `AddingResident_ToUnknownApartment_FailsWithForeignKeyError`
- `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MigrationTests.cs` → `ForeignKeys_AreEnabled_WithDefaultConnectionStringBuilder`

---

## 5. Özel dönüşümler

### 5.1 Enum'lar metin olarak saklanır

```csharp
        builder.Property(r => r.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);
```
(`MaintenanceRequestConfiguration.cs`; `Apartment.Status` için de aynısı.)

- **Neden?** DB Browser'da `2` yerine `Completed` görünür. Veri okunabilir ve sunumda anlatılabilir.
- **Dikkat:** Enum **adı** saklandığı için enum üyelerinin adı değiştirilirse eski satırlar
  okunamaz. Bu yüzden enum adları "dondurulmuştur" (testi:
  `tests/ApartmentManagement.Domain.Tests/Enums/EnumTests.cs` → `EnumValues_AreFrozen`).
- Arayüzde Türkçe karşılıklar gösterilir (`ToDisplayName()` → "Tamamlandı"). Veritabanında İngilizce ad durur.

### 5.2 `PhoneNumber` değer nesnesi ↔ metin

`src/ApartmentManagement.Infrastructure/Persistence/Converters/PhoneNumberConverter.cs`:

```csharp
public sealed class PhoneNumberConverter : ValueConverter<PhoneNumber, string>
{
    public PhoneNumberConverter()
        : base(
            phone => phone.Value,
            value => PhoneNumber.Create(value))
    {
    }
}
```

Yazarken normalleştirilmiş 11 hane (`05550000001`) saklanır. Okurken `PhoneNumber.Create` ile
yeniden değer nesnesine çevrilir.

### 5.3 Tarihler her zaman UTC

SQLite'ın tarih türü yoktur. EF Core tarihleri `TEXT` olarak (`yyyy-MM-dd HH:mm:ss.FFFFFFF`
biçiminde) yazar ve `DateTimeKind` bilgisi kaybolur. `AppDbContext.ConfigureConventions`, tüm
`DateTime` ve `DateTime?` özelliklerine `UtcDateTimeConverter` uygular:

```csharp
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
```

- Yazarken: yerel saat UTC'ye çevrilir.
- Okurken: değer `DateTimeKind.Utc` olarak işaretlenir.
- Domain zaten `DateTime.UtcNow` kullanır (`BaseEntity`, `MaintenanceRequest.Touch`).
- Ekranda gösterirken yerel saate çevirmek arayüzün işidir: Desktop'ta `GridStyler`, DemoConsole'da
  `ConsoleOutput.Date` yerel saate çevirir. CSV dışa aktarımı UTC yazar ve sütun başlığında "(UTC)" belirtir
  (`ReportService`). CSV ayırıcısı `;`, dosya UTF-8 BOM'ludur (Türkçe Excel uyumu).

Testler: `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MappingTests.cs` →
`Enums_AreStoredAsReadableStrings`, `PhoneNumber_IsStoredNormalized_AndRoundTripsAsValueObject`,
`MaintenanceRequest_RoundTripsAllFields_WithUtcDates`, `ComputedProperties_HaveNoColumns`.

---

## 6. Veritabanı dosyasının konumu

Konum `DatabasePaths.GetDefaultDatabasePath()` metodunda belirlenir
(`src/ApartmentManagement.Infrastructure/Persistence/DatabasePaths.cs`):
`Environment.SpecialFolder.LocalApplicationData` + `ApartmentManagement/apartment_management.db`.
Klasör yoksa oluşturulur. Geçici (temp) klasör **kullanılmaz**.

| İşletim sistemi | Tam yol |
|---|---|
| **Windows** | `%LOCALAPPDATA%\ApartmentManagement\apartment_management.db` (örn. `C:\Users\<kullanıcı>\AppData\Local\ApartmentManagement\apartment_management.db`) |
| **Linux** | `~/.local/share/ApartmentManagement/apartment_management.db` |

- `LocalApplicationData` boş dönerse (örn. `HOME` tanımsız) uygulamanın kendi klasörü
  (`AppContext.BaseDirectory`) kullanılır.
- Başka bir dosya kullanmak için `AddInfrastructure(connectionString)` metoduna bağlantı cümlesi
  verilebilir. Boş verilirse varsayılan konum kullanılır
  (`src/ApartmentManagement.Infrastructure/DependencyInjection.cs`).
- Aynı klasörde AI model dosyaları da durur: `ApartmentManagement/MLModels/` (bkz. AI belgesi).

Test: `tests/ApartmentManagement.Infrastructure.Tests/DependencyInjectionTests.cs` → `DatabasePaths_DefaultPath_IsInLocalApplicationDataFolder`.

**Windows'ta klasörü açmak:** `Win + R` → `%LOCALAPPDATA%\ApartmentManagement` → Enter.

---

## 7. Başlatma akışı (Migrate + Seed)

`DatabaseInitializer.InitializeAsync` (`src/ApartmentManagement.Infrastructure/Persistence/DatabaseInitializer.cs`):

```csharp
    public async Task<bool> InitializeAsync(bool seedSampleData = true, CancellationToken ct = default)
    {
        await _context.Database.MigrateAsync(ct);

        return seedSampleData && await DbSeeder.SeedAsync(_context, ct);
    }
```

1. **`MigrateAsync`**: dosya yoksa oluşturur, uygulanmamış migration'ları sırayla uygular ve
   `__EFMigrationsHistory` tablosuna yazar. Güncel bir veritabanında hiçbir şey yapmaz.
2. **`DbSeeder.SeedAsync`**: örnek verileri ekler. **Idempotent** (tekrar çalıştırmak güvenli):
   `Apartments`, `People` veya `MaintenanceRequests` tablolarından **herhangi birinde** satır varsa hiçbir
   şey eklemez ve `false` döner (QA bulgusu M1 sonrası; testi:
   `DbSeederTests.SeedAsync_WhenOnlyBuildingManagerRemains_DoesNotReseed`). Ekleme tek
   bir transaction içinde yapılır; yarıda kalırsa veritabanı tutarsız kalmaz.
3. `seedSampleData: false` verilirse yalnızca boş şema oluşturulur.

`DatabaseInitializer` DI'a **Scoped** olarak kaydedilir (`AddInfrastructure`). Çağrıldığı yerler:
- DemoConsole: `init` komutu ve veritabanı kullanan her komuttan önce (`AppCommands.EnsureDatabaseAsync`).
  **Linux'ta doğrulandı:** boş bir dosyada `init` → "8 daire, 10 sakin, 12 talep"; ikinci `init` →
  "Örnek veri: eklenmedi (veritabanında zaten kayıt var)".
- Desktop: `Program.InitializeDatabase` (ana pencere açılmadan önce). Başarısız olursa "Başlatma Hatası"
  kutusu gösterilir. **(Desktop — DOĞRULANMADI: yalnızca derlendi.)**

Testler: `tests/ApartmentManagement.Infrastructure.Tests/Persistence/MigrationTests.cs` →
`Migrate_OnEmptyDatabase_AppliesInitialCreateAndCreatesTables`, `DatabaseInitializer_RunTwice_IsIdempotent`,
`DatabaseInitializer_WithoutSeed_CreatesEmptySchema`, `Model_HasNoChangesMissingFromMigrations`.

---

## 8. Örnek (seed) veriler

Kaynak: `src/ApartmentManagement.Infrastructure/Persistence/Seed/DbSeeder.cs`.

> **Tüm veriler uydurmadır.** İsimler hayalidir. Telefonlar `0555 000 00 xx` biçimindedir.
> E-postalar `example.com` alan adını kullanır. Gerçek kişisel veri yoktur.

| Tablo | Adet | Ayrıntı |
|---|---|---|
| `Apartments` | **8** | `A-1`, `A-2`, `A-3`, `B-1`, `C-15` → Dolu (`Occupied`); `A-4`, `B-2` → Boş (`Vacant`); `B-3` → Bakımda (`UnderMaintenance`). Katlar 1, 2, 3, 4 ve 15 |
| `People` (Resident) | **10** | 5 dolu dairede ikişer sakin (örn. Ahmet ve Ayşe Yılmaz → A-1; Hüseyin ve Emine Şahin → C-15) |
| `People` (BuildingManager) | **1** | Murat Öztürk, "Site Yöneticisi", "Örnek Yönetim Hizmetleri" |
| `MaintenanceRequests` | **12** | Her kategoriden 2'şer talep |

Talep dağılımı (12 talep):

| Durum | Adet | | Öncelik | Adet |
|---|---|---|---|---|
| Beklemede (`Pending`) | 5 | | Yüksek (`High`) | 4 |
| İşlemde (`InProgress`) | 2 | | Orta (`Medium`) | 5 |
| Tamamlandı (`Completed`) | 3 | | Düşük (`Low`) | 3 |
| İptal (`Cancelled`) | 2 | | | |

- 4 talepte AI önerisi kayıtlıdır. Bunlardan 1'inde kullanıcı öneriyi değiştirmiştir
  ("Giriş kapısı kilitlenmiyor": AI `Other` önerdi, kullanıcı `Security` seçti →
  `IsAiSuggestionOverridden = true`).
- "İşlemde/Tamamlandı/İptal" durumlarına yalnızca Domain'in izin verdiği geçişlerle
  (`ChangeStatus`) ulaşılır. Örnek veri de iş kurallarına uyar.
- Talep tarihleri (`CreatedAt`) bugünden 0–30 gün öncesine yayılır. Durumu değişen taleplerin
  `UpdatedAt` değeri, örnek verinin eklendiği andır.

Testler: `tests/ApartmentManagement.Infrastructure.Tests/Persistence/DbSeederTests.cs` →
`Seed_OnEmptyDatabase_AddsExpectedCounts`, `Seed_RunTwice_DoesNotDuplicate`,
`Seed_CoversAllCategoriesPrioritiesAndStatuses`, `Seed_ApartmentStatusIsConsistentWithResidents`,
`Seed_RequestApartmentMatchesResidentApartment_AndUsesFakeContactData`.

---

## 9. Yeni migration ekleme

Modelde (varlık veya `*Configuration.cs`) değişiklik yaptıktan sonra depo kökünde:

```bash
# 1) Yerel aracı geri yükle (ilk seferde bir kez yeterli)
dotnet tool restore

# 2) Migration oluştur (<Ad> yerine anlamlı bir ad yazın, örn. AddApartmentNote)
dotnet tool run dotnet-ef migrations add <Ad> \
    --project src/ApartmentManagement.Infrastructure \
    --output-dir Persistence/Migrations

# 3) Migration listesini kontrol et
dotnet tool run dotnet-ef migrations list --project src/ApartmentManagement.Infrastructure

# Hatalı oluşturulduysa (henüz bir veritabanına uygulanmadıysa) son migration'ı geri al
dotnet tool run dotnet-ef migrations remove --project src/ApartmentManagement.Infrastructure
```

Notlar:
- Ayrı bir başlangıç projesi gerekmez. `DesignTimeDbContextFactory`
  (`src/ApartmentManagement.Infrastructure/Persistence/DesignTimeDbContextFactory.cs`) araca
  `AppDbContext`'in nasıl oluşturulacağını söyler. Bu sınıf varsayılan veritabanı yolunu kullanır.
- Yeni migration'ı uygulamak için ayrıca komut çalıştırmak **gerekmez**. Uygulama açılışta
  `MigrateAsync` ile kendisi uygular. İsterseniz elle:
  `dotnet tool run dotnet-ef database update --project src/ApartmentManagement.Infrastructure`
  (varsayılan konumdaki dosyayı günceller).
- Migration ekledikten sonra `Model_HasNoChangesMissingFromMigrations` testini çalıştırın.
  Model ile migration'ların uyumlu olduğunu doğrular:
  `dotnet test tests/ApartmentManagement.Infrastructure.Tests --filter "FullyQualifiedName~Model_HasNoChangesMissingFromMigrations"`
- SQL betiğini de güncelleyin (bölüm 10).

---

## 10. SQL betiği (`scripts/sql/InitialCreate.sql`)

`scripts/sql/InitialCreate.sql`, `InitialCreate` migration'ının ürettiği SQL'dir: `CREATE TABLE`,
`CREATE INDEX` ve `__EFMigrationsHistory` kaydı. Hocaya veya rapora şemayı SQL olarak göstermek
için kullanılabilir.

Yeniden üretmek için:

```bash
dotnet tool run dotnet-ef migrations script \
    --project src/ApartmentManagement.Infrastructure \
    --output scripts/sql/InitialCreate.sql
```

> **Dikkat: Betik idempotent değildir.** `CREATE TABLE "Apartments"` gibi komutlar
> `IF NOT EXISTS` içermez (yalnızca `__EFMigrationsHistory` içerir). Tablolar zaten varsa
> betik hata verir. EF Core'un SQLite sağlayıcısı idempotent betik (`--idempotent`) üretmeyi
> desteklemez. Betiği yalnızca **boş** bir veritabanında çalıştırın:
> `sqlite3 yeni.db < scripts/sql/InitialCreate.sql`.
> Uygulamanın normal çalışması için betiğe gerek yoktur (bkz. bölüm 7).

Betikte `maxLength` bilgileri görünmez. SQLite `TEXT` sütunlarında uzunluk tutmaz (bkz. bölüm 2'deki not).

---

## 11. Veritabanını sıfırdan oluşturma

1. Uygulamayı (ve DemoConsole'u) kapatın.
2. Veritabanı dosyasını silin. Yanında varsa `-wal` ve `-shm` dosyalarını da silin:
   - Linux:
     ```bash
     rm -f ~/.local/share/ApartmentManagement/apartment_management.db{,-wal,-shm}
     ```
   - Windows (PowerShell):
     ```powershell
     Remove-Item "$env:LOCALAPPDATA\ApartmentManagement\apartment_management.db*"
     ```
3. Uygulamayı yeniden başlatın **veya** DemoConsole ile başlatın:
   ```bash
   dotnet run --project src/ApartmentManagement.DemoConsole -- init
   ```
   (Linux'ta doğrulandı.) `DatabaseInitializer` şemayı migration ile oluşturur ve örnek verileri ekler.
   Kısayol: `./scripts/reset-database.sh` (Linux) veya `.\scripts\reset-database.ps1` (Windows) dosyayı
   onay alarak siler; ardından `init` çalıştırın.
   Deneme için gerçek veritabanına dokunmadan ayrı bir dosya kullanabilirsiniz:
   `dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo/demo.db init`.

---

## 12. Yedekleme ve geri yükleme

**Yöntem 1: Dosya kopyalama (en basit)**
1. Uygulamayı **kapatın** (açıkken kopyalanan dosya eksik olabilir).
2. `apartment_management.db` dosyasını güvenli bir yere kopyalayın. Yanında `-wal` / `-shm`
   dosyaları varsa onları da **birlikte** kopyalayın.

> **`-wal` ve `-shm` nedir?** EF Core yeni SQLite veritabanını **WAL (Write-Ahead Log)** kipinde
> oluşturur (doğrulandı: DemoConsole ile oluşturulan dosyada `PRAGMA journal_mode;` → `wal`). Son değişiklikler önce `apartment_management.db-wal` dosyasına yazılır, sonra ana
> dosyaya aktarılır. `-shm` bunun yardımcı dosyasıdır. Yalnızca `.db` dosyası kopyalanırsa
> son değişiklikler eksik kalabilir. Uygulama düzgün kapandığında bu dosyalar genellikle
> kaybolur veya boşalır.

**Yöntem 2: `sqlite3` ile çevrim içi yedek (uygulama açıkken de güvenli)**

```bash
sqlite3 ~/.local/share/ApartmentManagement/apartment_management.db ".backup 'yedek_2026-12-19.db'"
```

`.backup` komutu WAL içeriğini de dahil ederek tutarlı, tek dosyalık bir kopya üretir.

**Geri yükleme:** Uygulamayı kapatın. Eski `-wal`/`-shm` dosyalarını silin. Yedek dosyayı
`apartment_management.db` adıyla aynı klasöre koyun.

---

## 13. Verileri görüntüleme

### 13.1 DB Browser for SQLite (grafik arayüz, önerilen)

1. <https://sqlitebrowser.org> adresinden indirip kurun (ücretsiz; Windows ve Linux).
2. **Open Database** → bölüm 6'daki dosyayı seçin. Değişiklik yapmayacaksanız **Read Only** açın.
3. **Browse Data** sekmesinde `People` tablosunu seçin. `PersonType` sütununda TPH'yi gösterin.
4. **Execute SQL** sekmesinde aşağıdaki sorguları çalıştırabilirsiniz.

> Uygulama açıkken DB Browser'da **değişiklik yapmayın**. SQLite aynı anda tek yazara izin verir
> (bölüm 14).

### 13.2 `sqlite3` komut satırı

```bash
sqlite3 -header -column ~/.local/share/ApartmentManagement/apartment_management.db
```

```sql
-- Tablolar ve şema
.tables
.schema People

-- Uygulanmış migration'lar
SELECT * FROM "__EFMigrationsHistory";

-- TPH: kişi türlerine göre sayım (seed sonrası: Resident 10, BuildingManager 1)
SELECT PersonType, COUNT(*) AS Adet FROM People GROUP BY PersonType;

-- Durumlara göre talep sayısı (enum'lar metin olarak görünür)
SELECT Status, COUNT(*) AS Adet FROM MaintenanceRequests GROUP BY Status;

-- Talepler, sakin adı ve daire numarasıyla (en yeni üstte)
SELECT r.Id, r.Title, r.Category, r.Priority, r.Status,
       p.FirstName || ' ' || p.LastName AS Sakin, a.ApartmentNumber AS Daire
FROM MaintenanceRequests r
JOIN People p     ON p.Id = r.ResidentId
JOIN Apartments a ON a.Id = r.ApartmentId
ORDER BY r.CreatedAt DESC;

-- AI önerisi değiştirilmiş talepler
SELECT Id, Title, AiSuggestedCategory, Category, AiConfidence
FROM MaintenanceRequests
WHERE AiSuggestedCategory IS NOT NULL AND AiSuggestedCategory <> Category;

-- Her dairedeki sakin sayısı
SELECT a.ApartmentNumber, a.Status, COUNT(p.Id) AS Sakin
FROM Apartments a
LEFT JOIN People p ON p.ApartmentId = a.Id AND p.PersonType = 'Resident'
GROUP BY a.Id ORDER BY a.Floor, a.ApartmentNumber;
```

> **Önemli:** `sqlite3` komut satırında yabancı anahtar denetimi **varsayılan olarak kapalıdır**.
> Elle `DELETE`/`UPDATE` yapacaksanız önce `PRAGMA foreign_keys = ON;` çalıştırın. Uygulama bu
> ayarı bağlantı cümlesinde kendisi açar (bölüm 4).

---

## 14. Bilinen sınırlamalar

1. **Metin araması bellekte yapılır.** SQLite'ın `LIKE`/`lower()` fonksiyonları yalnızca ASCII
   harflerde büyük/küçük harf duyarsızdır ("Ş" ile "ş" eşleşmez). Bu yüzden sakin araması
   (`ResidentRepository.SearchAsync`) ve talep başlık/açıklama araması
   (`MaintenanceRequestRepository.FilterAsync`) kayıtları okuduktan sonra
   `src/ApartmentManagement.Domain/Common/TextSearch.cs` ile bellekte yapılır
   ("sahin" = "Şahin" = "ŞAHİN"). Küçük veri hacminde sorun değildir. Binlerce kayıtta yavaşlar.
   İletişim rehberi araması (`ContactDirectoryService.SearchAsync`) da aynı sınıfı kullanır.
   (Talep filtresinde kategori/öncelik/durum yine SQL `WHERE` ile veritabanında uygulanır.
   Daire numarası araması büyük harfle saklandığı için veritabanında yapılır.)
2. **Veritabanındaki sıralama ikili (binary) karşılaştırmadır.** `ORDER BY LastName` Türkçe
   alfabeye uymaz: "Çelik", "Şahin", "Öztürk" gibi adlar "Z"'den sonra gelir. Bu durum
   depoların varsayılan sıralamasını (`ApplyDefaultOrder`) etkiler. `ResidentService` ve
   `ContactDirectoryService` listeleri bellekte `StringComparer.CurrentCulture` ile yeniden
   sıralar. Ekranda doğru sıra, işletim sisteminin dili Türkçe olduğunda görünür.
3. **SQLite tek yazara izin verir.** Aynı anda yalnızca bir bağlantı yazabilir. Tek kullanıcılı
   masaüstü uygulaması için yeterlidir. Çok kullanıcılı ağ kullanımı için uygun değildir.
   Eşzamanlılık belirteci (concurrency token) olmadığından iki pencereden aynı kayıt
   düzenlenirse son kaydeden kazanır.
4. **Uzunluk sınırlarını SQLite zorlamaz.** Kontrol Domain katmanındadır (bölüm 2). Veritabanına
   uygulama dışından (örn. DB Browser) yazılan veri bu kurallardan geçmez.
5. **TPH nedeniyle alt sınıf sütunları veritabanında boş bırakılabilir** (`People.ApartmentId`,
   `People.Title`). Bütünlüğü Domain ve EF Core sağlar. Veritabanında `CHECK` kısıtı yoktur.
6. **Örnek veri yalnızca üç tablo da tamamen boşsa yeniden eklenir.** Arayüzden bina yöneticisi
   silinemediği için bu pratikte yalnızca veritabanı dosyası silindiğinde veya elle boşaltıldığında olur.
7. **Elle bozulmuş telefon numarası okuma hatası verir.** `PhoneNumberConverter` okurken
   `PhoneNumber.Create` çağırır. Veritabanına uygulama dışından geçersiz bir numara yazılırsa o
   kaydı içeren liste yüklenemez (QA bulgusu L10, bilinçli olarak düzeltilmedi). Çözüm: numarayı
   DB Browser ile geçerli 11 haneli biçime (`05551234567`) düzeltin.
8. **Kalıcı (hard) silme.** Silinen kayıtlar geri alınamaz. "Çöp kutusu" (soft delete) veya
   değişiklik geçmişi (audit log) yoktur. `AUTOINCREMENT` nedeniyle silinen Id'ler yeniden kullanılmaz.
9. **Enum adları değiştirilemez** (bölüm 5.1). Yeniden adlandırma, veri dönüştüren bir migration gerektirir.
