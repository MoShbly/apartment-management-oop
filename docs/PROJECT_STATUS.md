# Proje Durumu (Project Status)

**Tarih:** 2026-12-19 · **Dal:** `feat/apartment-management-oop-mvp` · **Uzak depo:** yok (push yapılmadı)

İşaretler: **[x]** = kanıtı var (komut çıktısı, test veya dosya). **[ ]** = yapılmadı. **DOĞRULANMADI** =
yapıldı ama çalıştığı gösterilemedi veya hiç denenmedi.

---

## 1. Tamamlanma kontrol listesi (Definition of Done)

### Mimari
- [x] 6 proje, katman bağımlılıkları kurallara uygun. Kanıt: `.csproj` proje referansları. Infrastructure → yalnızca Domain.
- [x] Döngüsel referans yok, UI'da SQL/iş kuralı yok. Kanıt: `docs/QA_REPORT.md` §6.
- [x] Bağımlılık enjeksiyonu ve iki bileşim kökü (`Desktop/Program.cs`, `DemoConsole/CompositionRoot.cs`). `ValidateOnBuild` açık.
- [x] Çözüm derleniyor. Kanıt: `dotnet build --no-incremental` → 0 Uyarı, 0 Hata (Desktop dahil, Linux'ta).
- [x] Mimari belgesi ve ADR'ler (`docs/ARCHITECTURE.md`).
- [ ] Mermaid diyagramlarının GitHub'da düzgün görüntülenmesi: **DOĞRULANMADI** (depo henüz GitHub'da değil).

### OOP
- [x] Kapsülleme, kalıtım, soyutlama, çok biçimlilik, arayüzler, değer nesnesi, istisna hiyerarşisi, generic depo.
  Kanıt: `docs/OOP_CONCEPTS.md` (kavram → dosya/test eşlemesi). Domain testleri 119/119.
- [x] LINQ (rapor/dashboard `GroupBy`, filtreler) ve istisna yönetimi. Kanıt: `ReportServiceTests`, DemoConsole `demo`.
- [ ] Hocanın istediği OOP kavram listesi: **DOĞRULANMADI** (ödev föyü yok).

### Veritabanı
- [x] SQLite + EF Core 10.0.16, code-first, migration `20261219173040_InitialCreate`.
- [x] İlişkiler ve `Restrict` silme. Kanıt: `MappingTests`, `*RepositoryTests`, `PRAGMA foreign_key_check` boş.
- [x] CRUD (daire, sakin, talep). Kanıt: servis + depo testleri, DemoConsole `demo`.
- [x] Örnek veri ve idempotent seed. Kanıt: `init` → 8 daire / 10 sakin / 12 talep; ikinci `init` → eklenmedi.
- [x] Bütünlük: `PRAGMA integrity_check` = ok, `journal_mode` = wal.

### Yapay zeka
- [x] ML.NET 5.0.1 sınıflandırıcı (kategori + öncelik), çevrimdışı, anahtar kelime kuralı yok.
- [x] Eğitim/başlatma: ilk kullanımda eğitim, diske kayıt, bayat/bozuk modelde yeniden eğitim. Kanıt: `ModelPersistenceTests`.
- [x] Tahmin: DemoConsole `classify` (9 örnek, `docs/AI_CLASSIFICATION.md` §7). AI testleri 92/92.
- [x] Öneri değiştirilebilir (override) ve kaydediliyor. Kanıt: `MaintenanceRequestTests`, rapor kabul oranı %75,0.
- [x] Sınırlamalar belgelendi (`docs/AI_CLASSIFICATION.md` §10).

### Test
- [x] `dotnet restore`, `dotnet tool restore`, `dotnet build` başarılı. Kanıt: `scripts/build-and-test.sh` çıkış kodu 0.
- [x] Birim + entegrasyon testleri: **379/379 geçti** (Domain 119, Application 87, Infrastructure 81, AI 92).
- [x] AI testleri `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` ile de geçiyor (92/92).
- [x] Kritik veya orta düzey açık sorun yok (`docs/QA_REPORT.md`: M1–M3 düzeltildi).
- [ ] Desktop UI testi: **yok**. Windows'ta `dotnet test`: **DOĞRULANMADI**.

### Arayüz
- [x] DemoConsole: tüm komutlar Linux'ta çalıştırıldı (çıkış kodları 0 / 1 / 2 beklendiği gibi).
- [x] Desktop (WinForms) kodu: 6 ekran + 4 form, derleniyor.
- [ ] Desktop'un çalıştırılması: **DOĞRULANMADI** (Windows gerekli).
- [ ] Visual Studio tasarımcısı (Designer): **DOĞRULANMADI**.
- [ ] DevExpress: **yapılmadı** (lisans yok). Zorunlu olup olmadığı **DOĞRULANMADI**.
- [ ] Ekran görüntüleri: **yok**.

### Devir ve teslim
- [x] `README.md`, `LICENSE` (MIT).
- [x] Türkçe belgeler: OOP, mimari, veritabanı, yapay zeka, test, kurulum, sunum, gereksinim uyumu, QA.
- [x] Arayüz devir belgesi (`docs/UI_HANDOFF.md`) ve UI görev listesi (`docs/UI_TASKS.md`).
- [x] Betikler: `scripts/build-and-test.sh`, `run-demo.sh`, `reset-database.sh` çalıştırıldı (çıkış kodu 0).
  `reset-database.sh` yalnızca geçici bir dosyada denendi.
- [ ] PowerShell betikleri (`scripts/*.ps1`): **DOĞRULANMADI** (bu ortamda `pwsh` yok).
- [ ] GitHub'a push: **yapılmadı** (uzak depo yok; öğrencinin kendi hesabıyla yapması gerekir).
- [ ] Sunum slaytları: **yok** (konuşma senaryosu `docs/DEMO_GUIDE.md`'de).
- [ ] Hocanın gereksinimlerine uyum: **DOĞRULANMADI** (`Donem_Projesi_Foyu.pdf` bulunamadı).

## 2. Bilinen sınırlamalar

1. **Desktop hiç çalıştırılmadı.** Derleme hatası yok, ancak çalışma zamanı, yerleşim, DPI ve tasarımcı denenmedi.
2. **Yapay zeka:** küçük, sentetik veri seti (292 satır). Öncelik doğruluğu ≈ %63. Görülmemiş konularda aşırı
   güven var ("aidat" örneği yanlış ama %60,8 güvenle). Yalnızca Türkçe.
3. Veri seti DLL'e gömülü: CSV'yi değiştirince **yeniden derlemek** gerekir. `AiOptions.DatasetPath`
   `appsettings.json` üzerinden ayarlanamaz.
4. Desktop'ta: rapor ekranındaki CSV dışa aktarma filtreleri yok sayar (servis `RequestFilterDto` destekliyor).
   Talep düzenlenirken alınan AI önerisi saklanmaz (`UpdateMaintenanceRequestDto`'da AI alanı yok). Liste
   yenilenince satır seçimi kaybolur. Günlük dosyaları temizlenmez.
5. Metin araması bellekte yapılıyor, veritabanı sıralaması Türkçe alfabeye uymuyor (`docs/DATABASE.md` §14).
6. SQLite tek yazar, eşzamanlılık belirteci yok. Kalıcı (hard) silme.
7. Kabul edilen küçük QA bulguları (`docs/QA_REPORT.md`):
   - L1: `RetrainAsync` eski modeli serbest bırakmıyor.
   - L8: daire numarası normalizasyonu üç yerde tekrarlanıyor.
   - L10: veritabanına elle yazılmış geçersiz telefon okuma hatası veriyor.
   - L11: bir test boş `~/.local/share/ApartmentManagement` klasörü oluşturuyor.
8. Rapor yalnızca ekran + CSV. PDF, Excel veya grafik yok.

## 3. Kalan işler (önceliğe göre)

| Öncelik | İş | Sorumlu / not |
|---|---|---|
| **P0** | Ödev föyünü (`Donem_Projesi_Foyu.pdf`) bulup `docs/REQUIREMENTS_COMPLIANCE.md` tablosunu doğrulamak (özellikle DevExpress, rapor formatı, sunum biçimi) | Öğrenci |
| **P0** | Desktop'u Windows'ta çalıştırıp smoke testi yapmak (`docs/UI_TASKS.md` §5) | Öğrenci |
| **P1** | DevExpress zorunluysa lisans edinip geçiş yapmak (`docs/UI_HANDOFF.md` §12) | Öğrenci |
| **P1** | GitHub'da depo oluşturup push etmek. Önce commit yazar e-postasını GitHub noreply adresiyle değiştirmeyi düşünün (`docs/QA_REPORT.md`). | Öğrenci |
| **P1** | Ekran görüntülerini almak ve `README.md` içine eklemek | Öğrenci |
| **P2** | Rapor ekranında CSV'yi filtreli dışa aktarmak. Düzenlemede AI önerisini saklamak (DTO değişikliği gerekir). | Öğrenci (+ Application için küçük değişiklik) |
| **P2** | `scripts/*.ps1` betiklerini Windows'ta denemek | Öğrenci |
| **P2** | Sunum slaytları ve sunum provası (`docs/DEMO_GUIDE.md`) | Öğrenci |
| **P3** | Veri setini büyütmek (özellikle Diğer/Güvenlik/Temizlik ve öncelik örnekleri) ve modeli yeniden eğitmek | İsteğe bağlı |
| **P3** | QA L1, L8, L10, L11 bulgularını düzeltmek | İsteğe bağlı |

## 31.12.2026 — Güncel durum (önceki denetimlerin yerine geçer)
- .NET SDK 10.0.405 ve WindowsDesktop Runtime 10.0.16 kurulu; Visual Studio 2022 mevcut, 2026 ve yetkili DevExpress kurulumu bekliyor.
- Standart WinForms yapılandırmasında güncel 10 proje restore/build başarılı, 0 hata ve 0 uyarı.
- Dört güncel test projesi VSTest ile çalıştırıldı: 119 + 87 + 81 + 92 = 379/379 başarılı, 0 başarısız, 0 atlanan.
- Güncel DemoConsole, izole SQLite ve model dosyalarıyla 11 adımlı gösterimi tamamladı; AI tahmini ve 12 kayıtlık CSV dışa aktarma başarılı.
- Lisanslı DevExpress modu ve etkileşimli GUI henüz doğrulanmadı; gerçek ekran görüntüleri bekliyor.
- Özel geliştirme sürümü https://github.com/MoShbly/apartment-management-oop adresine yüklendi. GitHub API üzerinden MoShbly sahipliği ve PRIVATE görünürlük, Git ile uzak ve yerel commit SHA eşitliği doğrulandı. İlk 12 commit korundu; öğretim elemanı erişim daveti bekliyor.
