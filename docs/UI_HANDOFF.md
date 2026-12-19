# Arayüz (UI) Devir Belgesi — UI Handoff

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Hedef okuyucu:** Arayüzü Windows üzerinde geliştirecek/cilalayacak geliştirici (Bassam)
**Son güncelleme:** 2026-12-19

> Bu belge önce Türkçe yazılmıştır. Kod tanımlayıcıları (sınıf, metot adları) İngilizcedir.

---

## 1. Mevcut durum (dürüst özet)

| Bileşen | Durum | Not |
|---|---|---|
| `src/ApartmentManagement.Desktop` (WinForms, `net10.0-windows`) | **Linux'ta derleniyor, 0 uyarı / 0 hata** (`dotnet build src/ApartmentManagement.Desktop`) | `EnableWindowsTargeting=true` sayesinde Linux'ta derlenir. |
| Desktop uygulamasının **çalıştırılması** | **HİÇ ÇALIŞTIRILMADI / TEST EDİLMEDİ** | WinForms yalnızca Windows'ta çalışır. Ekran görüntüsü, yerleşim, DPI, odak sırası doğrulanmadı. |
| Visual Studio Designer'da açılması | **DOĞRULANMADI** | Her form/ekran `partial class` + `X.Designer.cs` (InitializeComponent) yapısındadır; Designer'ın açabilmesi hedeflenmiştir ama Windows'ta denenmedi. |
| `src/ApartmentManagement.DemoConsole` | **Linux'ta çalıştırıldı ve doğrulandı** | Aynı Application/Infrastructure/AI katmanlarını kullanır. İş mantığı buradan uçtan uca gösterilebilir. |
| DevExpress | **Kullanılmadı** | Lisans/NuGet beslemesi yok. Geçiş notları bölüm 12'de. |

Yani: iş mantığı, veritabanı ve yapay zekâ DemoConsole üzerinden Linux'ta çalışırken görüldü;
WinForms ekranları ise yalnızca **derlendi**. Windows'ta ilk çalıştırmada küçük yerleşim düzeltmeleri gerekebilir.

---

## 2. Gerekli teknolojiler ve Windows'ta çalıştırma

- Windows 10/11 (x64)
- .NET 10 SDK (`dotnet --version` → 10.0.x)
- Visual Studio 2022 **17.14+** veya Visual Studio 2026, ".NET masaüstü geliştirme" iş yükü ile
  (Designer için). Komut satırı yeterliyse yalnızca SDK yeter.

```powershell
git clone <repo-url>
cd ApartmentManagement
dotnet restore
dotnet build src/ApartmentManagement.Desktop
dotnet run --project src/ApartmentManagement.Desktop
```

Visual Studio'da: `ApartmentManagement.sln` aç → `ApartmentManagement.Desktop` projesine sağ tık →
"Set as Startup Project" → F5.

**İlk açılışta ne olur?**
1. `appsettings.json` okunur (boş bağlantı cümlesi → varsayılan konum).
2. Veritabanı yoksa oluşturulur (EF Core migration), boşsa örnek veriler eklenir:
   `%LOCALAPPDATA%\ApartmentManagement\apartment_management.db`
3. Ana pencere açılır, Gösterge Paneli yüklenir.
4. İlk "AI ile Öner" tıklamasında ML.NET modeli eğitilir (≈3 saniye, Linux'ta ölçüldü) ve
   `%LOCALAPPDATA%\ApartmentManagement\MLModels\` altına kaydedilir. Sonraki açılışlarda dosyadan yüklenir.
5. Beklenmeyen hatalar `%LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log` dosyasına yazılır.

**Ayarlar** (`src/ApartmentManagement.Desktop/appsettings.json`, çıktı klasörüne kopyalanır; gizli bilgi yok):

```json
{
  "ConnectionStrings": { "Default": "" },
  "Ai": { "ModelDirectory": "", "LowConfidenceThreshold": 0.5 }
}
```

`Default` örn. `"Data Source=C:\\temp\\deneme.db;Foreign Keys=True"` yapılırsa farklı bir veritabanı kullanılır.

**Linux'ta aynı mantığı görmek için** (sunum yedeği):

```bash
dotnet run --project src/ApartmentManagement.DemoConsole -- help
dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo.db demo
```

---

## 3. Klasör yapısı (Desktop)

```
src/ApartmentManagement.Desktop/
├── Program.cs                  Composition root: DI kayıtları, DB başlatma, genel hata yakalayıcılar
├── MainForm.cs / .Designer.cs  Ana pencere: sol menü + içerik paneli + durum çubuğu
├── appsettings.json
├── Common/
│   ├── ServiceRunner.cs        Her işlem için yeni DI kapsamı (scope) — bkz. bölüm 9
│   ├── UiOperation.cs          Async işlem: meşgulken devre dışı bırak + hata göster
│   ├── UiErrorHandler.cs       Tek tip hata mesajı (DomainException → uyarı, diğer → genel mesaj + log)
│   ├── AppLog.cs               Dosya günlüğü (LocalAppData/ApartmentManagement/logs)
│   ├── OptionItem.cs           ComboBox öğesi (değer + Türkçe metin), EnumOptions, ComboBox yardımcıları
│   └── GridStyler.cs           DataGridView ortak ayarları, UTC→yerel saat biçimi, seçili DTO okuma
├── Controls/
│   └── StatCard.cs / .Designer.cs   Gösterge paneli sayı kartı (yeniden kullanılabilir UserControl)
├── Views/                      Ana pencerede gösterilen ekranlar (UserControl)
│   ├── ViewBase.cs             Ortak temel sınıf: virtual RefreshDataAsync(), RunSafeAsync(), Confirm()
│   ├── DashboardView           ├── ApartmentsView      ├── ResidentsView
│   ├── MaintenanceRequestsView ├── ReportsView         └── ContactsView
└── Forms/                      Modal pencereler (dialog)
    ├── ApartmentEditForm       ├── ResidentEditForm
    ├── RequestEditForm         └── SelectOptionForm (durum seçimi)
```

Her ekran/form: `X.cs` (mantık) + `X.Designer.cs` (kontroller, `InitializeComponent()`).
Designer dosyaları Visual Studio'nun ürettiği biçimdedir; Designer'da değişiklik yapılabilir.
Her form/ekranın Designer için **parametresiz** bir yapıcısı, uygulama için de `ServiceRunner` alan bir yapıcısı vardır.

---

## 4. Ekran envanteri ve gezinme

```mermaid
graph LR
    Main[MainForm] --> D[Gösterge Paneli<br/>DashboardView]
    Main --> A[Daireler<br/>ApartmentsView]
    Main --> R[Sakinler<br/>ResidentsView]
    Main --> M[Arıza Talepleri<br/>MaintenanceRequestsView]
    Main --> Rep[Raporlar<br/>ReportsView]
    Main --> C[Rehber<br/>ContactsView]
    A -->|Ekle / Düzenle| AE[ApartmentEditForm]
    A -->|Durum Değiştir| SO1[SelectOptionForm]
    R -->|Ekle / Düzenle| RE[ResidentEditForm]
    M -->|Yeni Talep / Düzenle| QE[RequestEditForm<br/>AI ile Öner]
    M -->|Durum Değiştir| SO2[SelectOptionForm]
    Rep -->|CSV Dışa Aktar| SFD[SaveFileDialog]
```

- Sol menü butonları: **Gösterge Paneli, Daireler, Sakinler, Arıza Talepleri, Raporlar, Rehber**.
- Ekran ilk tıklamada oluşturulur, önbellekte tutulur; her gösterimde `RefreshDataAsync()` ile yenilenir
  (polimorfizm: MainForm hangi ekran olduğunu bilmeden aynı sanal metodu çağırır).
- Aktif menü butonu mavi renkle vurgulanır. Durum çubuğu veritabanı dosya yolunu gösterir.
- Listelerde çift tıklama = Düzenle; arama kutusunda Enter = Ara.

---

## 5. Ekran ayrıntıları: alanlar, butonlar, servisler

### 5.1 Gösterge Paneli — `DashboardView`
- **Servis:** `IDashboardService.GetSummaryAsync()` → `DashboardSummaryDto`
- **Kartlar (8):** Toplam Daire, Toplam Sakin, Toplam Talep, Açık Talep (`OpenRequests` = Beklemede+İşlemde),
  Beklemede, İşlemde, Tamamlandı, Açık Yüksek Öncelikli (`HighPriorityRequests` yalnızca açık talepleri sayar).
- **Butonlar:** Yenile. "Son güncelleme" saati gösterilir.

### 5.2 Daireler — `ApartmentsView` + `ApartmentEditForm`
- **Liste sütunları:** Daire No, Kat, Durum (`StatusDisplay`), Sakin Sayısı, Kayıt Tarihi.
- **Butonlar:** Ara, Ekle, Düzenle, Sil (onay sorar), Durum Değiştir, Yenile.
- **Servis metotları:** `IApartmentService.SearchAsync(term)`, `CreateAsync(CreateApartmentDto)`,
  `UpdateAsync(id, UpdateApartmentDto)`, `DeleteAsync(id)`, `ChangeStatusAsync(id, ApartmentStatus)`.
- **Form alanları:** Daire No (TextBox, `MaxLength = Apartment.MaxNumberLength` = 10), Kat (NumericUpDown,
  sınırlar `Apartment.MinFloor..MaxFloor` = -5..200, Domain sabitlerinden okunur), Durum (Boş/Dolu/Bakımda).
- **Doğrulama davranışı (serviste/Domain'de):** boş numara, uzunluk, kat aralığı, aynı numara
  (`DuplicateEntityException`: "Daire zaten kayıtlı: A-1."), sakini olan daireyi "Boş" yapma,
  sakini olmayan daireyi "Dolu" yapma (`BusinessRuleException`). Numara büyük harfe çevrilir ("a-5" → "A-5").
  Hata olursa pencere **açık kalır**, uyarı gösterilir; kullanıcı düzeltip tekrar "Kaydet"e basar.
- **Silme kuralı:** sakini veya talebi olan daire silinemez (Türkçe uyarı).

### 5.3 Sakinler — `ResidentsView` + `ResidentEditForm`
- **Liste sütunları:** Ad Soyad, Telefon (okunur biçim "0555 000 00 01"), E-posta, Daire, Kayıt Tarihi.
- **Butonlar:** Ara (ad, soyad, telefon, e-posta), Ekle, Düzenle, Sil, Yenile.
- **Servis metotları:** `IResidentService.SearchAsync(term)`, `CreateAsync(CreateResidentDto)`,
  `UpdateAsync(id, UpdateResidentDto)`, `DeleteAsync(id)`; daire listesi için `IApartmentService.GetAllAsync()`.
- **Form alanları:** Ad, Soyad (2–50 karakter), Telefon ("0532 123 45 67", "+90 532…", "5321234567" kabul edilir,
  11 haneye normalize edilir), E-posta (isteğe bağlı, biçim kontrolü), Daire (ComboBox: "A-1 (Kat 1, Dolu)").
- **Davranış:** Daire değiştirilirse sakin taşınır; dairelerin Boş/Dolu durumu serviste otomatik güncellenir.
  Talebi olan sakin silinemez. Hiç daire yoksa Kaydet devre dışı kalır ve bilgi verilir.

### 5.4 Arıza Talepleri — `MaintenanceRequestsView` + `RequestEditForm`
- **Filtreler:** Kategori, Öncelik, Durum (her biri başta "Tümü"), Ara (başlık/açıklama), Filtrele, Temizle.
- **Liste sütunları:** No, Başlık, Kategori, Öncelik, Durum, Sakin, Daire, AI Önerisi, AI Güveni (%),
  Öneri Değişti (onay kutusu = `IsAiSuggestionOverridden`), Oluşturma. Altta seçili talebin açıklaması.
- **Butonlar:** Yeni Talep, Düzenle, Sil, Durum Değiştir, Yenile; "Toplam: n" etiketi.
- **Servis metotları:** `IMaintenanceRequestService.FilterAsync(RequestFilterDto)`, `CreateAsync`, `UpdateAsync`,
  `DeleteAsync`, `ChangeStatusAsync(id, RequestStatus)`, `SuggestClassificationAsync(text)`;
  sakin listesi için `IResidentService.GetAllAsync()`.
- **Durum değiştirme:** Seçenekler arayüzde hesaplanmaz, `MaintenanceRequestDto.AllowedNextStatuses`
  (Domain kuralı) kullanılır: Beklemede → İşlemde/İptal; İşlemde → Tamamlandı/İptal/Beklemede;
  Tamamlandı ve İptal kapalıdır (liste boşsa bilgi mesajı gösterilir).
- **RequestEditForm alanları:** Sakin (yalnızca yeni talepte seçilir; daire sakinden türetilir),
  Başlık (3–100), Açıklama (5–1000, çok satırlı), Kategori, Öncelik.
- **"AI ile Öner" akışı:**
  1. Başlık + açıklama birlikte `SuggestClassificationAsync`'e gönderilir (en az 5 karakter; aksi halde Türkçe uyarı).
  2. Beklerken form devre dışı kalır, "Model hazırlanıyor, lütfen bekleyin..." yazar (ilk tahminde ≈3 sn).
  3. Gösterilenler: tahmin edilen kategori, güven yüzdesi, önerilen öncelik (+ güveni), en yüksek 3 skor,
     Türkçe açıklama; güven < %50 ise kırmızı **düşük güven uyarısı**.
  4. **Öneriyi Kabul Et** → Kategori ve Öncelik kutuları doldurulur. Kullanıcı kutuları elle de değiştirebilir
     (override); altta "öneri kabul edildi / elle değiştirildi" bilgisi görünür.
  5. Kaydet (yeni talep): `AiSuggestedCategory` ve `AiConfidence` **her zaman** (öneri alındıysa) gönderilir;
     böylece rapordaki "öneri değiştirilen" sayısı doğru hesaplanır.
  6. Düzenlemede AI önerisi yalnızca yardımcıdır; `UpdateMaintenanceRequestDto` AI alanı taşımaz,
     kayıtlı öneri değişmez. Kapanmış talep düzenlenemez (`BusinessRuleException`).

### 5.5 Raporlar — `ReportsView`
- **Servis:** `IReportService.GetRequestReportAsync()` → `RequestReportDto`; `ExportRequestsCsvAsync()` → CSV metni.
- **İçerik:** Kategoriye/Önceliğe/Duruma göre tablolar (Grup, Adet, Yüzde), özet satırı
  (toplam talep, AI önerisi alınan, öneri değiştirilen, AI öneri kabul oranı), açık + yüksek öncelikli talepler tablosu.
- **CSV Dışa Aktar:** `SaveFileDialog` → dosya **UTF-8 BOM** ile yazılır (Excel'de Türkçe karakterler doğru görünür).
  Ayraç **noktalı virgül (;)** (Türkçe Excel). Dosya yazma hatası "Dosya Hatası" mesajıyla gösterilir.

### 5.6 Rehber — `ContactsView`
- **Servis:** `IContactDirectoryService.SearchAsync(term)` → `PersonDto` listesi.
- **Sütunlar:** Ad Soyad, Rol, Telefon, E-posta, Daire. **Rol** sütunu polimorfik `Person.GetRoleDescription()`
  sonucudur: `Resident` → "Daire Sakini", `BuildingManager` → "Bina Yöneticisi". Salt okunurdur.

---

## 6. Örnek DTO'lar (gerçek tanımlar, `src/ApartmentManagement.Application/DTOs`)

```csharp
public sealed record ApartmentDto(int Id, string ApartmentNumber, int Floor, ApartmentStatus Status,
    string StatusDisplay, int ResidentCount, DateTime CreatedAt);
public sealed record CreateApartmentDto(string ApartmentNumber, int Floor, ApartmentStatus Status = ApartmentStatus.Vacant);
public sealed record UpdateApartmentDto(string ApartmentNumber, int Floor, ApartmentStatus Status);

public sealed record ResidentDto(int Id, string FirstName, string LastName, string FullName, string PhoneNumber,
    string? Email, int ApartmentId, string ApartmentNumber, DateTime CreatedAt);
public sealed record CreateResidentDto(string FirstName, string LastName, string PhoneNumber, string? Email, int ApartmentId);
public sealed record UpdateResidentDto(string FirstName, string LastName, string PhoneNumber, string? Email, int ApartmentId);

public sealed record MaintenanceRequestDto(int Id, string Title, string Description,
    RequestCategory Category, string CategoryDisplay, RequestPriority Priority, string PriorityDisplay,
    RequestStatus Status, string StatusDisplay, int ResidentId, string ResidentFullName,
    int ApartmentId, string ApartmentNumber, RequestCategory? AiSuggestedCategory, string? AiSuggestedCategoryDisplay,
    float? AiConfidence, bool IsAiSuggestionOverridden, bool IsOpen,
    IReadOnlyList<RequestStatus> AllowedNextStatuses, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateMaintenanceRequestDto(string Title, string Description, RequestCategory Category,
    RequestPriority Priority, int ResidentId, RequestCategory? AiSuggestedCategory = null, float? AiConfidence = null);
public sealed record UpdateMaintenanceRequestDto(string Title, string Description, RequestCategory Category, RequestPriority Priority);
public sealed record RequestFilterDto(RequestCategory? Category = null, RequestPriority? Priority = null,
    RequestStatus? Status = null, string? SearchText = null);

public sealed record ClassificationResult(RequestCategory PredictedCategory, float CategoryConfidence,
    RequestPriority SuggestedPriority, float PriorityConfidence, string Explanation,
    IReadOnlyDictionary<RequestCategory, float> CategoryScores, bool IsLowConfidence);

public sealed record DashboardSummaryDto(int TotalApartments, int TotalResidents, int TotalRequests,
    int PendingRequests, int InProgressRequests, int CompletedRequests, int HighPriorityRequests)
{ public int OpenRequests => PendingRequests + InProgressRequests; }

public sealed record ReportRowDto(string Label, int Count, double Percentage);   // Percentage: 0..100
public sealed record RequestReportDto(int TotalRequests,
    IReadOnlyDictionary<RequestCategory, int> ByCategory, IReadOnlyDictionary<RequestPriority, int> ByPriority,
    IReadOnlyDictionary<RequestStatus, int> ByStatus, IReadOnlyList<ReportRowDto> CategoryRows,
    IReadOnlyList<ReportRowDto> PriorityRows, IReadOnlyList<ReportRowDto> StatusRows,
    IReadOnlyList<MaintenanceRequestDto> OpenHighPriority, int AiSuggestedCount, int AiOverriddenCount,
    double? AiAcceptanceRate, DateTime GeneratedAt);   // AiAcceptanceRate: 0..1

public sealed record PersonDto(int Id, string FullName, string Role, string Phone, string? Email, string? ApartmentNumber);
```

Tarihler UTC'dir; `GridStyler` tablolarda yerel saate çevirip `dd.MM.yyyy HH:mm` gösterir.
Enum'ların Türkçe karşılıkları DTO'daki `…Display` alanlarında veya Domain'deki `ToDisplayName()` uzantısındadır
(Asansör, Elektrik, Su Tesisatı, Temizlik, Güvenlik, Diğer / Düşük, Orta, Yüksek / Beklemede, İşlemde, Tamamlandı,
İptal Edildi / Boş, Dolu, Bakımda).

---

## 7. Örnek veriler (seed — tamamı uydurmadır)

DemoConsole ile boş veritabanında ölçülen değerler (`init` + `dashboard`):
8 daire, 10 sakin (+1 bina yöneticisi), 12 talep; Beklemede 5, İşlemde 2, Tamamlandı 3, İptal 2,
açık yüksek öncelikli 4; AI önerisi alınan 4, değiştirilen 1 → kabul oranı %75.

| Daire | Kat | Durum | Sakinler |
|---|---|---|---|
| A-1 | 1 | Dolu | Ahmet Yılmaz, Ayşe Yılmaz |
| A-2 | 1 | Dolu | Mehmet Kaya, Fatma Kaya |
| A-3 | 2 | Dolu | Ali Demir, Zeynep Demir |
| A-4 | 2 | Boş | – |
| B-1 | 3 | Dolu | Mustafa Çelik, Elif Çelik |
| B-2 | 3 | Boş | – |
| B-3 | 4 | Bakımda | – |
| C-15 | 15 | Dolu | Hüseyin Şahin, Emine Şahin |

Bina yöneticisi: Murat Öztürk (Site Yöneticisi). Telefonlar `0555 000 00 xx`, e-postalar `@example.com`.
Örnek talep: "Asansör çalışmıyor — 15. katta asansör çalışmıyor ve kapısı açılmıyor." (Asansör, Yüksek, Beklemede, AI %92).

---

## 8. Veri akışı (UI → Application → Domain/Infrastructure/AI)

```mermaid
sequenceDiagram
    actor U as Kullanıcı
    participant F as RequestEditForm (UI)
    participant SR as ServiceRunner
    participant S as IMaintenanceRequestService
    participant AI as IRequestClassificationService (ML.NET)
    participant D as Domain (MaintenanceRequest)
    participant DB as Repository + UnitOfWork (EF Core/SQLite)

    U->>F: Açıklama yazar, "AI ile Öner"
    F->>SR: RunAsync<IMaintenanceRequestService, ClassificationResult>
    SR->>S: (yeni scope) SuggestClassificationAsync(text)
    S->>AI: ClassifyAsync(text)
    AI-->>F: ClassificationResult (kategori, güven, öncelik, açıklama)
    U->>F: Öneriyi kabul eder veya kategoriyi değiştirir, "Kaydet"
    F->>SR: RunAsync(s => s.CreateAsync(CreateMaintenanceRequestDto))
    SR->>S: (yeni scope) CreateAsync
    S->>D: new MaintenanceRequest(...) — kurallar burada
    S->>DB: AddAsync + SaveChangesAsync
    DB-->>F: MaintenanceRequestDto
    Note over F: Hata → DomainException mesajı (Türkçe) uyarı olarak gösterilir, form açık kalır
```

```mermaid
graph TD
    UI[Desktop / DemoConsole] -->|yalnızca arayüzler + DTO| APP[Application servisleri]
    APP --> DOM[Domain varlıkları ve kurallar]
    APP -->|IRequestClassificationService| AIL[AI: ML.NET]
    INF[Infrastructure: EF Core + SQLite] -->|depo arayüzlerini uygular| DOM
    UI -. Program.cs composition root .-> INF
    UI -. Program.cs composition root .-> AIL
```

**Kurallar:** Formlarda veritabanı sorgusu yoktur, iş kuralı yoktur. Formlar yalnızca Application servis
arayüzlerini çağırır ve DTO gösterir. Infrastructure/AI yalnızca `Program.cs` içinde (DI kaydı) görünür.

---

## 9. Kapsam (scope) kuralı — ÖNEMLİ

Servisler, depolar ve `DbContext` **Scoped** kayıtlıdır. Bu yüzden:

- Her kullanıcı işlemi (bir buton tıklaması) için `ServiceRunner` **yeni bir scope** açar, servisi çözer,
  işi yapar ve scope'u kapatır:
  ```csharp
  var list = await Runner.RunAsync<IApartmentService, IReadOnlyList<ApartmentDto>>(s => s.SearchAsync(term));
  await Runner.RunAsync<IApartmentService>(s => s.DeleteAsync(id));
  ```
- **Asla** bir formun ömrü boyunca bir servis/DbContext tutmayın. Neden: reddedilen bir kayıt (örn. aynı daire
  numarası) DbContext'te yarım değişmiş bir nesne bırakır; aynı DbContext ile yapılan sonraki kayıt bu nesneyi de
  kaydetmeye çalışır.
- `ValidateScopes = true` açıktır: Scoped bir servis yanlışlıkla kök kapsamdan istenirse uygulama hemen hata verir.
- AI servisi (`MlNetRequestClassificationService`) Singleton'dır (model bir kez yüklenir); scope'tan çözmek sorun değildir.

---

## 10. Hata yönetimi deseni

```csharp
private async void btnDelete_Click(object? sender, EventArgs e)
{
    if (SelectedApartment is not { } apartment) { ShowSelectionHint("daire"); return; }
    if (!Confirm($"'{apartment.ApartmentNumber}' numaralı daire silinsin mi?")) return;

    var deleted = await RunSafeAsync("Daire silinemedi", () =>
        Runner.RunAsync<IApartmentService>(s => s.DeleteAsync(apartment.Id)));
    if (deleted) await RefreshDataAsync();
}
```

- `RunSafeAsync` / `UiOperation.RunAsync`: işlem sürerken ekran/form **devre dışı** + bekleme imleci
  (çift tıklama ve AI'nın ilk eğitim gecikmesi için), sonra tekrar etkin.
- `UiErrorHandler.Show`:
  - `DomainException` (ve alt türleri: `DomainValidationException`, `DuplicateEntityException`,
    `BusinessRuleException`, `InvalidStatusTransitionException`, `EntityNotFoundException`,
    Infrastructure'daki `DatabaseOperationException`) → mesaj Türkçedir, **"Uyarı"** kutusunda aynen gösterilir.
  - `IOException` / `UnauthorizedAccessException` → "Dosya Hatası" + günlüğe yazılır.
  - Diğer her şey → genel Türkçe mesaj + günlük dosyasının yolu; teknik ayrıntı yalnızca günlükte.
- Genel yakalayıcılar (`Program.cs`): `Application.ThreadException`, `AppDomain.UnhandledException`,
  `TaskScheduler.UnobservedTaskException`.
- Veritabanı başlatılamazsa kullanıcı dostu "Başlatma Hatası" kutusu gösterilir ve uygulama kapanır.

> Dikkat: `ApartmentManagement.Desktop` ad alanında `Application` kelimesi `ApartmentManagement.Application`
> katmanını gösterir. WinForms sınıfı için `System.Windows.Forms.Application` yazın.

---

## 11. Tasarım önerileri (Bassam için)

- Ekranlar sade WinForms kontrolleriyle, `Dock` ve `FlowLayoutPanel` kullanılarak kuruldu; diyaloglar sabit
  boyutlu ve mutlak konumludur. Windows'ta ilk iş: her ekranı açıp hizalama/taşma kontrolü (özellikle %125/%150 DPI).
- Renk paleti: menü `#252F3F`, aktif menü `#3465A4`, içerik arka planı `#F0F3F7`, kart vurguları
  SteelBlue / DarkOrange / RoyalBlue / SeaGreen / Firebrick. Tek bir `Theme` sınıfında toplanabilir.
- Öncelik/durum hücrelerini renklendirme (Yüksek = kırmızı, Tamamlandı = yeşil): `CellFormatting` ile, yalnızca DTO alanına bakarak.
- Alan doğrulama hatalarını `ErrorProvider` ile ilgili kutunun yanında gösterme
  (`DomainValidationException.FieldName` benzeri alan adı Domain'de mevcut — bkz. `DomainValidationException`).
- Liste yenilendiğinde seçili satırı koruma (Id ile yeniden seçme).
- Gösterge paneline grafik (kategori dağılımı) ve AI eğitim metrikleri eklenebilir.
- Klavye kısayolları (Ctrl+N Yeni, Delete Sil, F5 Yenile) ve TabIndex sırasının kontrolü.

---

## 12. DevExpress'e geçiş notları (lisans varsa)

DevExpress **kullanılmadı** (lisans/NuGet beslemesi yok). Mimari, geçişin yalnızca Desktop projesini
etkileyeceği şekilde kuruldu; Domain/Application/Infrastructure/AI **değişmez**.

| Şu an (WinForms) | DevExpress karşılığı | Not |
|---|---|---|
| `DataGridView` + `DataPropertyName` sütunları | `GridControl` + `GridView` (`FieldName`) | `grid.DataSource = list` aynı kalır. Seçili DTO: `gridView.GetFocusedRow() as ApartmentDto`. `GridStyler` → `GridView.OptionsBehavior.Editable = false` vb. |
| `Button` | `SimpleButton` | `Click` olayları aynı. |
| `ComboBox` + `OptionItem<T>` | `LookUpEdit` veya `ComboBoxEdit` | `OptionItem` listesi `Properties.DataSource` olarak verilebilir (`ValueMember="Value"`, `DisplayMember="Text"`). |
| `TextBox` / `NumericUpDown` | `TextEdit` / `SpinEdit` | |
| `MessageBox` | `XtraMessageBox` | Yalnızca `UiErrorHandler` ve `ViewBase` içinde değişir. |
| `Form` / `UserControl` | `XtraForm` / `XtraUserControl` | `ViewBase : XtraUserControl` yapılır. |
| Sol menü butonları | `AccordionControl` veya `NavBarControl` | `MainForm` içindeki `_viewFactories` sözlüğü korunabilir. |
| `StatCard` | `TileControl` veya `LabelControl` | |

Adımlar: DevExpress NuGet beslemesini ekle → Desktop projesine `DevExpress.Win.Design` paketini ekle →
Designer'da kontrolleri değiştir → `GridStyler`/`UiErrorHandler` yardımcılarını uyarla → derle.
Servis çağrıları (`Runner.RunAsync(...)`) ve DTO'lar aynen kalır.

---

## 13. Bekleyen arayüz işleri

1. **Windows'ta ilk çalıştırma ve duman testi** (her ekran, her buton; özellikle AI ile Öner, CSV, durum değiştirme).
2. Visual Studio Designer'da her `.Designer.cs` dosyasının açıldığını doğrulama.
3. DPI/ölçek ve yerleşim düzeltmeleri; uzun Türkçe metinlerin taşması.
4. Ekran görüntülerini README/sunum için alma.
5. `ErrorProvider` ile alan bazlı hata gösterimi (isteğe bağlı).
6. Sakinler ekranına daireye göre filtre (servis hazır: `IResidentService.GetByApartmentAsync`).
7. Talep listesinde öncelik/durum renklendirme; seçimi koruma.
8. (İsteğe bağlı) AI eğitim metriklerini gösteren bir "Model Bilgisi" penceresi
   (`IModelTrainingService.GetLastTrainingReportAsync` — AI projesinde, DemoConsole `train` komutu kullanıyor).
9. (İsteğe bağlı) DevExpress geçişi.

---

## 14. Bilinen sınırlamalar

- Desktop uygulaması **hiç çalıştırılmadı**; yalnızca Linux'ta derlendi (0 uyarı). Çalışma zamanı davranışı
  (yerleşim, odak, Designer uyumu) Windows'ta doğrulanmalıdır.
- Tek kullanıcılı yerel SQLite; eşzamanlı çoklu kullanıcı düşünülmedi.
- Kimlik doğrulama/yetkilendirme yok (ödev kapsamı dışında).
- AI önerisi küçük, sentetik bir Türkçe veri setiyle eğitilir; öncelik modeli kategori modelinden belirgin şekilde
  daha zayıftır (DemoConsole `train`: kategori MicroAccuracy ≈ %88, öncelik ≈ %63). Bu yüzden öneri her zaman
  değiştirilebilir ve düşük güvende uyarı gösterilir.
- Düzenleme ekranında yeni AI önerisi kayda yazılmaz (yalnızca yeni talepte kaydedilir).
- CSV dışa aktarma Raporlar ekranında tüm talepleri yazar (filtreli dışa aktarma servis tarafında destekleniyor,
  arayüze henüz bağlanmadı; DemoConsole `export-csv` filtreleri destekler).
- Günlük dosyaları otomatik temizlenmez.
