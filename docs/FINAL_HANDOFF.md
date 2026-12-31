# Son Devir Belgesi (Final Handoff) — UI Geliştirme Aşaması

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Tarih:** 2026-12-20
**Dal (branch):** `feat/apartment-management-oop-mvp`
**Hedef okuyucu:** Proje sahibi öğrenci

Bu belge bir **başlangıç noktasıdır**; ayrıntılar için şu belgelere bağlantı verir:
[`UI_HANDOFF.md`](UI_HANDOFF.md) (ekran ve alan ayrıntıları), [`UI_TASKS.md`](UI_TASKS.md) (görev ve el testi listesi),
[`REQUIREMENTS_COMPLIANCE.md`](REQUIREMENTS_COMPLIANCE.md) (gereksinim durumu), [`QA_REPORT.md`](QA_REPORT.md) (bilinen bulgular).

---

## 1. Doğrulanmış durum (2026-12-20)

| Konu | Durum | Kanıt |
|---|---|---|
| Derleme | ✅ 0 uyarı, 0 hata | `dotnet build --no-incremental` |
| Testler | ✅ 379/379 geçti | Domain 119 · Application 87 · Infrastructure 81 · AI 92 (`dotnet test`) |
| Linux DemoConsole | ✅ Çalışıyor | `scripts/run-demo.sh --db <geçici> --models <geçici>` → çıkış 0 |
| Windows Forms (Desktop) | ⚠️ **Derleniyor, hiç çalıştırılmadı** | Linux'ta `EnableWindowsTargeting` ile derlendi |
| DevExpress | ❌ Yok | Lisans + özel NuGet beslemesi gerekir |
| Hocanın föyü (`Donem_Projesi_Foyu.pdf`) | ❌ **Bulunamadı — ENGEL** | Zorunlu gereksinimler doğrulanamıyor |
| GitHub | ❌ Uzak depo yok, push yapılmadı | Bilinçli; §7 |

> **Uyarı:** Föy gelmeden "hocanın tüm şartları karşılandı" denmemelidir. DevExpress veya özel bir rapor formatı
> zorunluysa proje bu konularda **eksik**tir.

---

## 2. DOKUNULMAYACAK sözleşmeler (UI geliştirici korumalı)

UI işi **yalnızca `src/ApartmentManagement.Desktop/`** içinde yapılmalıdır. Aşağıdakiler değiştirilmez;
bir değişiklik gerekiyorsa önce ekiple konuşulur ve ilgili katmanın testleri güncellenir.

| Korunan | Konum | Neden |
|---|---|---|
| Domain (varlıklar, enum'lar, istisnalar, depo arayüzleri) | `src/ApartmentManagement.Domain/**` | Tüm katmanlar ve 119 test buna dayanır |
| Application arayüzleri ve DTO'lar | `src/ApartmentManagement.Application/Interfaces/*`, `DTOs/*` | UI'nin tek sözleşmesi |
| Infrastructure sözleşmeleri | `AddInfrastructure(...)`, `DatabaseInitializer`, `DatabasePaths`, depolar | Composition root bunları kullanır |
| Veritabanı şeması | `src/ApartmentManagement.Infrastructure/Persistence/Migrations/*` | Şema değişikliği = yeni migration + test |
| AI servis sözleşmesi | `IRequestClassificationService`, `ClassificationResult`, `IModelTrainingService`, `AddAiClassification(...)` | Model ve UI birbirinden bağımsız kalır |

**UI kuralları (mevcut kodda uygulanıyor, korunmalı):**
- Formlarda **veritabanı sorgusu ve iş kuralı yok**; yalnızca Application servisleri çağrılır.
- Her kullanıcı işlemi **ayrı bir DI kapsamında** çalışır: `src/ApartmentManagement.Desktop/Common/ServiceRunner.cs`
  (DbContext bir form boyunca tutulmaz — başarısız bir düzenleme yarım değişmiş varlık bırakmasın diye).
- `DomainException.Message` kullanıcıya gösterilir (Türkçe, güvenli); diğer hatalar genel mesaj + log
  (`Common/UiErrorHandler.cs`, `Common/AppLog.cs`).
- WinForms içinde `Application` adı `ApartmentManagement.Application` ad alanıyla çakışır → `System.Windows.Forms.Application` yazılır.

---

## 3. Windows ortamı kurulumu

| Gereksinim | Sürüm / not |
|---|---|
| İşletim sistemi | Windows 10 22H2+ veya Windows 11 (x64) |
| .NET SDK | **10.0.x** (LTS) — `dotnet --list-sdks` ile kontrol |
| IDE | Visual Studio 2022 **17.14+** veya Visual Studio 2026; iş yükü: **".NET masaüstü geliştirme"** |
| Git | 2.4x+ ; isteğe bağlı GitHub CLI (`gh`) |
| İsteğe bağlı | DB Browser for SQLite (veriyi görmek için) |
| DevExpress (yalnızca zorunluysa) | Geçerli **WinForms** lisansı, kişisel NuGet besleme anahtarı — bkz. §6 |

```powershell
git clone <depo-url> ApartmentManagement
cd ApartmentManagement
git checkout feat/apartment-management-oop-mvp
dotnet tool restore
.\scripts\build-and-test.ps1            # restore + build + test (379 test beklenir)
dotnet run --project src/ApartmentManagement.Desktop
```

- Veritabanı: `%LOCALAPPDATA%\ApartmentManagement\apartment_management.db` (ilk açılışta oluşturulur ve örnek veri eklenir).
- AI modelleri: `%LOCALAPPDATA%\ApartmentManagement\MLModels\` (ilk tahminde ~3 sn eğitim).
- Loglar: `%LOCALAPPDATA%\ApartmentManagement\logs\`.
- Sıfırlama: `.\scripts\reset-database.ps1` (onay sorar).
- Not: `.ps1` betikleri Linux'ta PowerShell olmadığı için **çalıştırılmadı (DOĞRULANMADI)**; ilk iş olarak denenmeli.

---

## 4. UI görevleri

Mevcut durum: 6 ekran (`Views/*`) + 4 diyalog (`Forms/*`) + `MainForm` gezinme menüsü. Hepsi Designer uyumlu
`partial class` + `.Designer.cs`. Meşgul durumu `Common/UiOperation.cs` (ekranı kilitler + bekleme imleci),
hata gösterimi `MessageBox` ile yapılıyor; alan bazlı doğrulama geri bildirimi (ErrorProvider) **yok**.

**Önerilen çalışma sırası:** önce **10 → 8 → 9** (çalıştığını ve sağlam olduğunu kanıtla), sonra **1–7** (görsel iyileştirme).

| # | Görev | İlgili dosyalar | Bugünkü durum | Yapılacak | Kabul ölçütü |
|---|---|---|---|---|---|
| 1 | Gösterge paneli düzeni | `Views/DashboardView*`, `Controls/StatCard*` | 8 kart, "Yenile" butonu, son güncelleme saati | Kartları gruplandır (genel / talep durumu / acil), renk ve ikonlar; isteğe bağlı küçük grafik | Tüm sayılar `IDashboardService.GetSummaryAsync()` ile aynı; "Açık yüksek öncelikli" yalnız açık talepleri sayar |
| 2 | Daire formları | `Views/ApartmentsView*`, `Forms/ApartmentEditForm*` | Liste + arama + Ekle/Düzenle/Sil/Durum | Kat için `NumericUpDown` sınırları (−5..200), durum açıklamaları, çift tıkla düzenle | Yinelenen numara → "Daire zaten kayıtlı" mesajı; sakinli daire silinemez mesajı görünür |
| 3 | Sakin tablosu | `Views/ResidentsView*`, `Forms/ResidentEditForm*` | Liste + arama + daire ComboBox | Sütun genişlikleri, sıralama, telefon maskesi (`0532 123 45 67`), daireye göre filtre | "sahin" araması "Şahin"i bulur; geçersiz telefon anlaşılır mesaj verir |
| 4 | Arıza talebi yönetimi | `Views/MaintenanceRequestsView*`, `Forms/RequestEditForm*` | Filtreler (kategori/öncelik/durum) + arama + durum değiştirme | Öncelik/durum renkleri, filtre temizle butonu, **yenilemede seçili satırı koru** (bilinen eksik) | Durum seçenekleri yalnız `AllowedNextStatuses`; geçersiz geçiş mesajı görünür |
| 5 | AI sınıflandırma sunumu | `Forms/RequestEditForm*` | Kategori, güven %, öncelik, ilk skorlar, açıklama, düşük güven uyarısı, "Öneriyi kabul et" | Skorları çubuk grafikle göster, düşük güveni belirgin yap, "AI önerisi / kullanıcı seçimi" ayrımını görsel olarak göster | Kabul → kombolar dolar; elle değiştirme → "önerinin dışına çıkıldı" görünür; kayıtta `AiSuggestedCategory/AiConfidence` saklanır |
| 6 | Raporlar ekranı | `Views/ReportsView*` | Kategori/öncelik/durum tabloları, AI kabul oranı, CSV | **CSV'yi seçili filtreyle dışa aktar** (servis destekliyor: `ExportRequestsCsvAsync(RequestFilterDto?)`), isteğe bağlı grafik | CSV `;` ayırıcılı, UTF-8 BOM; Türkçe Excel'de sütunlar doğru açılır |
| 7 | Tutarlı gezinme | `MainForm*` | Sol menü + aktif buton rengi, ekran önbelleği | Ortak başlık/araç çubuğu düzeni, klavye kısayolları (Ctrl+1..6), sekme sırası | Her ekranda aynı buton yerleşimi; Tab sırası mantıklı |
| 8 | Yükleme ve hata durumları | `Common/UiOperation.cs`, `Common/UiErrorHandler.cs`, `Views/ViewBase.cs` | Ekran kilitlenir + bekleme imleci; MessageBox | "Yükleniyor..." etiketi/ilerleme çubuğu, boş liste mesajı ("Kayıt bulunamadı"), AI ilk eğitim için belirgin gösterge | Hiçbir işlemde çift tıklama iki kayıt oluşturmaz; ham istisna metni kullanıcıya görünmez |
| 9 | Form doğrulama geri bildirimi | `Forms/*EditForm.cs` | Hatalar kaydette MessageBox ile | `ErrorProvider` ile alan yanında uyarı; `DomainValidationException.FieldName` ile ilgili alanı işaretle | Boş/hatalı alan, kaydetmeden önce alan yanında gösterilir; mesajlar Türkçe |
| 10 | Tüm UI etkileşimlerini test et | Tüm ekranlar | **Hiç çalıştırılmadı** | `UI_TASKS.md` §5 el testi listesini Windows'ta uygula; ekran görüntüsü al (`README.md` "Ekran Görüntüleri") | Liste tamamen geçti; bulunan hatalar not edildi |

**Bilinen UI eksikleri** (ayrıntı: `UI_HANDOFF.md` §13–14): raporda CSV filtreyi yok sayıyor · mevcut talebi düzenlerken
alınan AI önerisi saklanmıyor (servis değişikliği gerekebilir — önce konuşun) · yenilemede seçim kayboluyor · log temizliği yok.

---

## 5. UI ile Application arasındaki sözleşme (özet)

| Ekran | Servis | Başlıca metotlar |
|---|---|---|
| Gösterge Paneli | `IDashboardService` | `GetSummaryAsync` |
| Daireler | `IApartmentService` | `GetAllAsync`, `SearchAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `ChangeStatusAsync` |
| Sakinler | `IResidentService` (+ `IApartmentService` combo için) | `GetAllAsync`, `SearchAsync`, `GetByApartmentAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| Arıza Talepleri | `IMaintenanceRequestService` | `FilterAsync`, `SearchAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `ChangeStatusAsync`, `SuggestClassificationAsync` |
| Raporlar | `IReportService` | `GetRequestReportAsync`, `ExportRequestsCsvAsync` |
| Rehber | `IContactDirectoryService` | `GetAllContactsAsync`, `SearchAsync` |

DTO tanımları: `src/ApartmentManagement.Application/DTOs/` (örnekler `UI_HANDOFF.md` §6).

---

## 6. DevExpress entegrasyon planı (YALNIZCA föyde zorunluysa)

Zorunluluğu **doğrulanamadı**. Zorunluysa, iş mantığına dokunmadan yalnız Desktop projesinde yapılır:

1. **Ön koşul:** geçerli DevExpress WinForms lisansı (öğrenci/akademik lisans hocaya sorulabilir), Windows +
   Visual Studio, DevExpress Unified Installer veya kişisel NuGet besleme URL'si (`https://nuget.devexpress.com/<anahtar>/api/v3/index.json`).
   **Anahtar asla depoya yazılmaz:** kullanıcı düzeyi `%APPDATA%\NuGet\NuGet.Config` veya ortam değişkeni kullanılır.
2. **Paket:** `DevExpress.Win.Design` (veya ihtiyaca göre `DevExpress.Win.Grid`, `DevExpress.Win.Charts`,
   `DevExpress.Win.Reporting`), .NET 10 destekleyen sürüm — yalnız `ApartmentManagement.Desktop.csproj`'a.
3. **Linux uyarısı:** DevExpress eklendikten sonra Linux'ta derleme, besleme erişimi olmadan **çalışmaz**.
   Seçenek: DevExpress'i ayrı bir proje (`ApartmentManagement.Desktop.DevExpress`) olarak eklemek ve standart
   WinForms projesini korumak; böylece Linux CI ve 379 test etkilenmez.
4. **Kontrol eşlemesi:** `DataGridView` → `GridControl`/`GridView` · `Button` → `SimpleButton` · `TextBox` → `TextEdit`
   · `ComboBox` → `LookUpEdit`/`ComboBoxEdit` · `Form` → `XtraForm` · sol menü → `AccordionControl` veya `NavigationPane`
   · `MessageBox` → `XtraMessageBox` · rapor → `XtraReport` (PDF/Excel dışa aktarma) · gösterge → `ChartControl`/`TileControl`.
5. **Sıra:** önce `MainForm` + bir ekran (Daireler) ile kanıt (proof of concept) → onay → diğer ekranlar.
   `ServiceRunner`, `UiOperation`, `UiErrorHandler` aynen kullanılmaya devam eder.
6. **Kabul:** aynı el testi listesi (`UI_TASKS.md` §5) DevExpress sürümünde de geçmeli; `dotnet test` 379/379 kalmalı.

---

## 7. GitHub hazırlığı (henüz YAPILMADI — onay bekliyor)

**Mevcut durum:** uzak depo yok · tek dal `feat/apartment-management-oop-mvp` (10 commit) · çalışma ağacı temiz ·
`.gitignore` veritabanı, model zip, bin/obj ve yerel ayarları dışarıda tutuyor · depoda gizli anahtar yok (QA taraması).

**E-posta konusu:** Mevcut 10 commit'in yazar e-postası **kişisel bir adres**. Depo özel (private) olsa da depoya
erişimi olan herkes bunu görür.

- **Gelecek commit'ler için ayar değiştirmek** (`git config user.email ...`) **geçmişi değiştirmez**; yalnız bundan sonraki
  commit'leri etkiler. Güvenli ve geri alınabilir.
- **Mevcut geçmişi yeniden yazmak** (ör. `git rebase --root --exec "git commit --amend --no-edit --reset-author"`)
  **tüm commit kimliklerini (hash) değiştirir**. Yalnızca **ilk push'tan önce** ve sahibinin onayıyla yapılmalıdır;
  push'tan sonra yapılırsa force-push gerekir. Yapılmadan önce yedek dal alınmalıdır (`git branch backup/before-email-rewrite`).

**Özel depo oluşturma ve push komutları** (depo kökünde; yer tutucuları doldurun):

```bash
# (İsteğe bağlı) gelecek commit'ler için GitHub'ın gizli (noreply) adresi:
git config user.email "<id>+<github-kullanici-adi>@users.noreply.github.com"

# (İsteğe bağlı, yalnız onayla ve ilk push'tan ÖNCE) mevcut geçmişi bu adresle yeniden yaz:
git branch backup/before-email-rewrite
git rebase --root --exec "git commit --amend --no-edit --reset-author"

# (Önerilen) inceleme için 'main' dalını ilk iskelet commit'inden oluştur:
git branch main "$(git rev-list --max-parents=0 HEAD)"

# ÖZEL depo oluştur (push yapmaz) ve uzak depoyu ekle:
gh repo create ApartmentManagement --private --source . --remote origin \
  --description "OOP dönem projesi: Apartman Arıza ve Talep Takip Sistemi (C#, .NET 10)"

# Dalları gönder (force-push YOK):
git push -u origin main
git push -u origin feat/apartment-management-oop-mvp

```

---

## 8. Çözülmemiş teknik konular

| Öncelik | Konu | Kaynak |
|---|---|---|
| Yüksek | Hocanın föyü yok → zorunlu gereksinimler doğrulanamıyor | `REQUIREMENTS_COMPLIANCE.md` |
| Yüksek | Desktop uygulaması hiç çalıştırılmadı (yerleşim, DPI, Designer açılışı, diyaloglar) | §4 görev 10 |
| Orta | Öncelik modeli zayıf (test doğruluğu 0.633); kullanıcı önceliği kontrol etmeli | `AI_CLASSIFICATION.md` |
| Orta | `.ps1` betikleri çalıştırılmadı | §3 |
| Düşük | QA L1 (yeniden eğitimde eski PredictionEngine'ler serbest bırakılmıyor), L8 (daire no normalleştirme 3 yerde), L10 (veritabanına elle yazılmış geçersiz telefon okumada hata verir), L11 (bir test boş gerçek LocalAppData klasörü oluşturur) | `QA_REPORT.md` |
| Düşük | Veri seti DLL'e gömülü; CSV değişince yeniden derleme gerekir | `AI_CLASSIFICATION.md` |

---

## 9. Sıradaki incelenecek belgeler ve dosyalar

1. `docs/REQUIREMENTS_COMPLIANCE.md` — föy gelince ilk güncellenecek belge.
2. `docs/FINAL_HANDOFF.md` (bu belge) ve `docs/UI_TASKS.md` §5 — Windows el testi listesi.
3. `docs/UI_HANDOFF.md` — ekran/alan/servis ayrıntıları.
4. `src/ApartmentManagement.Desktop/Program.cs` — composition root ve başlangıç hata yönetimi.
5. `src/ApartmentManagement.Desktop/Common/ServiceRunner.cs`, `UiOperation.cs`, `UiErrorHandler.cs` — UI altyapısı.
6. `src/ApartmentManagement.Desktop/Forms/RequestEditForm.cs` — AI öneri/kabul/override akışı.
7. `docs/QA_REPORT.md` ve `docs/PROJECT_STATUS.md` — açık bulgular ve tamamlanma listesi.
8. `docs/DEMO_GUIDE.md` — sunum senaryosu (Desktop çalışınca güncellenmeli).

## 31.12.2026 — Güncel durum (önceki denetimlerin yerine geçer)
- .NET SDK 10.0.405 ve WindowsDesktop Runtime 10.0.16 kurulu; Visual Studio 2022 mevcut, 2026 ve yetkili DevExpress kurulumu bekliyor.
- Standart WinForms yapılandırmasında güncel 10 proje restore/build başarılı, 0 hata ve 0 uyarı.
- Dört güncel test projesi VSTest ile çalıştırıldı: 119 + 87 + 81 + 92 = 379/379 başarılı, 0 başarısız, 0 atlanan.
- Güncel DemoConsole, izole SQLite ve model dosyalarıyla 11 adımlı gösterimi tamamladı; AI tahmini ve 12 kayıtlık CSV dışa aktarma başarılı.
- Lisanslı DevExpress modu ve etkileşimli GUI henüz doğrulanmadı; gerçek ekran görüntüleri bekliyor.
- Özel geliştirme sürümü https://github.com/MoShbly/apartment-management-oop adresine yüklendi. GitHub API üzerinden MoShbly sahipliği ve PRIVATE görünürlük, Git ile uzak ve yerel commit SHA eşitliği doğrulandı. İlk 12 commit korundu; öğretim elemanı erişim daveti bekliyor.
