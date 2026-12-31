# Test Belgesi (Testing)

**Son çalıştırma:** 31.12.2026, Windows, .NET SDK 10.0.405, VSTest 18.7.1; güncel çözüm restore/build ardından. Sonuç: **379 test geçti, 0 başarısız, 0 atlandı.**

---

## 1. Özet

| Test projesi | Test sayısı | Ne test ediliyor | Bağımlılık |
|---|---|---|---|
| `tests/ApartmentManagement.Domain.Tests` | 119 | Varlık kuralları, durum geçişleri, `PhoneNumber`, çok biçimlilik, istisnalar, enum adları | Yok (saf C#) |
| `tests/ApartmentManagement.Application.Tests` | 87 | Servisler (CRUD, iş kuralları, rapor, CSV), doğrulayıcılar, DI kaydı | El yazımı sahte (fake) depolar |
| `tests/ApartmentManagement.Infrastructure.Tests` | 81 | EF Core eşlemesi, migration, seed, depolar, kısıt hataları, DI | Gerçek SQLite (bellek içi) |
| `tests/ApartmentManagement.AI.Tests` | 92 | Veri seti, ön işleme, açıklama, model doğruluğu, kayıt/yükleme, eşzamanlılık | ML.NET (gerçek eğitim, geçici klasör) |
| **Toplam** | **379** | | |

Çerçeve: xUnit 2.9.3, `xunit.runner.visualstudio` 3.1.4, `Microsoft.NET.Test.Sdk` 17.14.1, `coverlet.collector`
6.0.4. Mock kütüphanesi (Moq vb.) **kullanılmadı**: sahte nesneler elle yazıldı, böylece sunumda arayüzlerin
nasıl "taklit edildiği" açıkça görülebilir.

## 2. Katman bazında strateji

### Domain (birim test)
Veritabanı ve framework yoktur, sadece nesneler oluşturulur. Örnekler:

- `Entities/MaintenanceRequestTests.cs` (23): izinli/izinsiz durum geçişleri, Türkçe hata mesajları, kapalı
  talep düzenlenemez, AI önerisi ve `IsAiSuggestionOverridden`.
- `Entities/ApartmentTests.cs` (12): numara normalizasyonu ("a-1" → "A-1"), kat aralığı, durum kuralları.
- `Entities/PersonTests.cs` (13), `Entities/PolymorphismTests.cs` (3): `GetRoleDescription()` override'ı, `List<Person>`.
- `ValueObjects/PhoneNumberTests.cs` (5), `Exceptions/DomainExceptionTests.cs` (5), `Enums/EnumTests.cs` (3).

### Application (birim test, sahte depolarla)
`tests/ApartmentManagement.Application.Tests/Fakes/`: `FakeRepositories.cs`, `FakeDatabase.cs`,
`FakeClassificationService.cs`, `TestEnvironment.cs`. Servisler gerçek kurucularıyla oluşturulur, depolar
bellekteki listelerdir. Örnekler:

- `MaintenanceRequestServiceTests` (22): sakinden daire türetme, AI önerisinin kaydı, durum değiştirme,
  sınıflandırıcıya yönlendirme.
- `ApartmentServiceTests` (19), `ResidentServiceTests` (15): CRUD, yinelenen kayıt, silme kuralları, arama.
- `ReportServiceTests` (10): sayılar ve yüzdeler, açık yüksek öncelikliler, AI kabul oranı, CSV (başlık, tırnak/virgül/
  satır sonu kaçışı, formül enjeksiyonu önlemi, AI sütunları, filtreli dışa aktarma).
- `ContactDirectoryServiceTests` (4), `DashboardServiceTests` (2), `Validators/ValidatorTests` (6),
  `DependencyInjectionTests` (1).

### Infrastructure (entegrasyon testi, gerçek SQLite)
Her test `DataSource=:memory:` bağlantısını açık tutar ve gerçek migration'ı uygular. Yani SQL, kısıtlar ve
dönüştürücüler gerçekten çalışır. Örnekler:

- `Persistence/MigrationTests.cs` (7): boş veritabanına migration, iki kez başlatma, model ile migration'ın
  uyumu (`Model_HasNoChangesMissingFromMigrations`).
- `Persistence/MappingTests.cs` (7): enum'lar metin olarak, telefon normalize, UTC tarih, TPH ayırıcı.
- `Persistence/DbSeederTests.cs` (6): örnek veri sayıları, idempotentlik.
- `Repositories/*RepositoryTests.cs` (38): arama, filtre, sıralama, `UNIQUE`/`FOREIGN KEY` hatalarının
  `DatabaseOperationException`'a çevrilmesi (`DuplicateApartmentNumber_ThrowsUniqueConstraintError`).
- `DependencyInjectionTests.cs` (3).

### AI (entegrasyon testi, gerçek ML.NET)
`TrainedClassifierFixture` (xUnit `IClassFixture`) modeli test sınıfı başına **bir kez** geçici bir klasörde
eğitir. Kullanıcının `MLModels` klasörüne dokunulmaz. Örnekler:

- `Training/DatasetLoaderTests.cs` (10), `Training/TextPreprocessorTests.cs` (4),
  `Classification/ExplanationBuilderTests.cs` (6).
- `Classification/MlNetRequestClassificationServiceTests.cs` (16): kategori doğruluğu ≥ 0,75, öncelik ≥ 0,5,
  brief örneği → Asansör + Yüksek, anlamsız metin → düşük güven, boş/null/noktalama → `DomainValidationException`,
  iptal, paralel çağrılar.
- `Classification/ModelPersistenceTests.cs` (5): diskten yükleme, bayat model (hash/parmak izi), bozuk dosya,
  deterministik yeniden eğitim, dış CSV.
- `DependencyInjectionTests.cs` (3).

## 3. Çalıştırma

Önce PATH'te `dotnet` olmalıdır (Linux'ta kullanıcı kurulumu: `export PATH="$HOME/.dotnet:$PATH"`).

```bash
# Hepsi: restore + tool restore + build + test
./scripts/build-and-test.sh                      # Linux (doğrulandı, çıkış kodu 0)
.\scripts\build-and-test.ps1                     # Windows PowerShell (DOĞRULANMADI: bu ortamda pwsh yok)

# Yalnızca testler
dotnet test

# Tek proje
dotnet test tests/ApartmentManagement.Domain.Tests
dotnet test tests/ApartmentManagement.AI.Tests

# Filtre (sınıf, metot veya ad parçası)
dotnet test --filter "FullyQualifiedName~PolymorphismTests"
dotnet test --filter "FullyQualifiedName~MaintenanceRequestServiceTests.ChangeStatusAsync"
dotnet test --filter "DisplayName~BriefExample"

# Betik ile filtre (ek argümanlar dotnet test'e aktarılır)
./scripts/build-and-test.sh --filter "FullyQualifiedName~PolymorphismTests"   # doğrulandı: 3 test geçti

# Ayrıntılı çıktı
dotnet test --logger "console;verbosity=detailed"
```

Beklenen süre: Domain/Application/Infrastructure birkaç saniye, AI ≈ 10 saniye (gerçek model eğitimi).

## 4. Hata düzeltmeleri için regresyon testleri

QA incelemesinde (`docs/QA_REPORT.md`) bulunan hatalar düzeltilirken, hatanın geri gelmesini önleyen testler
eklendi:

| Bulgu | Test |
|---|---|
| M1: Yalnızca yönetici kalınca örnek veri yeniden ekleniyordu | `DbSeederTests.SeedAsync_WhenOnlyBuildingManagerRemains_DoesNotReseed` |
| M2: Türkçe `I/İ` katlaması işletim sistemi diline bağlıydı | `TextPreprocessorTests.Normalize_FoldsTurkishCharactersAndPunctuation` ("İSTANBUL'da su yok!!!", "IĞDIR İLİ") |
| M3: Eğitim ayarları değişince eski model kullanılıyordu | `ModelPersistenceTests.StaleModel_WhenTrainingFingerprintDiffers_IsRetrainedFromDataset` |
| L3: Rehber araması Türkçe karakterlere duyarlıydı | `ContactDirectoryServiceTests.SearchAsync_IsTurkishCharacterInsensitive_LikeResidentSearch` |

## 5. Dil ayarından bağımsızlık (invariant globalization)

Türkçe metin işleme ICU kütüphanesine (işletim sisteminin dil verisi) bağlı olmamalıdır. Kontrol için:

```bash
DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 dotnet test tests/ApartmentManagement.AI.Tests
```

Sonuç (2026-12-19): **92/92 geçti.** Diğer test projeleri bu kipte çalıştırılmadı. Not: sıralama
(`StringComparer.CurrentCulture`) işletim sistemi Türkçe olduğunda Türkçe alfabeye uyar. Bu davranış
kültüre bağlıdır ve bilerek öyle bırakılmıştır (`docs/DATABASE.md` → Bilinen sınırlamalar).

## 6. Elle yapılan doğrulama (DemoConsole)

Otomatik testlere ek olarak DemoConsole komutları boş bir deneme veritabanında çalıştırıldı
(`--db` ve `--models` ile geçici klasör):

| Komut | Sonuç |
|---|---|
| `init` | Çıkış 0. 8 daire, 10 sakin, 12 talep eklendi. İkinci çalıştırmada "eklenmedi". |
| `dashboard`, `report`, `contacts`, `requests --status Beklemede --priority High` | Çıkış 0, beklenen sayılar |
| `contacts --search sahin` | 2 sonuç (Emine Şahin, Hüseyin Şahin) |
| `classify "<metin>"` (9 örnek) | Çıkış 0. Bkz. `docs/AI_CLASSIFICATION.md` bölüm 7. |
| `train` | Çıkış 0, metrikler yazıldı |
| `export-csv <dosya>` | Çıkış 0. UTF-8 BOM ve `;` ayırıcı doğrulandı. |
| `demo` (art arda iki kez + `run-demo.sh` ile) | Çıkış 0, tüm adımlar beklendiği gibi |
| `foo`, argümansız `classify` | Çıkış 2 (kullanım hatası) |
| `sqlite3`: `PRAGMA integrity_check`, `foreign_key_check`, `journal_mode` | `ok`, boş, `wal` |

## 7. Test EDİLMEYENLER

- **Desktop (WinForms) arayüzü:** otomatik UI testi yok ve uygulama **hiç çalıştırılmadı**. Formlar, gezinme,
  mesaj kutuları, DPI ve Visual Studio tasarımcısı **DOĞRULANMADI**. Bkz. `docs/UI_TASKS.md` → "Gerekli testler".
- `Desktop/Program.cs` başlatma akışı ve genel hata yakalayıcılar, `AppLog` günlük dosyası.
- DemoConsole için otomatik test yok (yalnızca bölüm 6'daki elle doğrulama).
- PowerShell betikleri (`scripts/*.ps1`): bu ortamda `pwsh` olmadığı için **çalıştırılmadı**.
- Windows'ta dört güncel test DLL'i VSTest 18.7.1 ile çalıştırıldı, 379/379 geçti; doğrudan `dotnet test` komutu bu oturumda kullanılmadı.
- Kod kapsamı (coverage) ölçülmedi. `coverlet.collector` kurulu:
  `dotnet test --collect:"XPlat Code Coverage"` ile ölçülebilir.
- Performans ve büyük veri (binlerce kayıt) testi yok.

## 8. Bilinen test yan etkisi

`Infrastructure.Tests` içindeki `DatabasePaths_DefaultPath_IsInLocalApplicationDataFolder` testi, varsayılan
klasörü (`~/.local/share/ApartmentManagement/`, Windows'ta `%LOCALAPPDATA%\ApartmentManagement\`) **boş olarak
oluşturur**. Veritabanı dosyası oluşturmaz (QA bulgusu L11, kabul edildi).

## 31.12.2026 — Güncel Windows doğrulaması
.NET SDK 10.0.405, MSBuild restore ve seri build: 10 proje başarılı, 0 hata, 0 uyarı.
VSTest 18.7.1: Domain 119/119, Application 87/87, Infrastructure 81/81, AI 92/92; 379/379 geçti, 0 başarısız, 0 atlanan.
Güncel DemoConsole, ayrı SQLite ve model klasörüyle 11 adımlı senaryoyu tamamladı; asansör örneği kategori %99,9, öncelik %95,1 tahmin güveni üretti. 12 talep CSV'ye aktarıldı.
Bu sonuçlar lisanslı DevExpress derlemesi veya etkileşimli GUI testi değildir.
