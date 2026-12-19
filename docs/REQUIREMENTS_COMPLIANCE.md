# Gereksinim Uyumluluk Matrisi (Requirements Compliance)

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
(AI-Assisted Apartment Maintenance and Request Management System)
**Ders:** Nesne Yönelimli Programlama (OOP) — Dönem Projesi
**Son güncelleme:** 2026-12-20 (ikinci denetim)

---

> ## ⚠️ ÖNEMLİ SINIRLAMA: Hocanın proje föyü bulunamadı
>
> Hocanın resmi ödev belgesi **`Donem_Projesi_Foyu.pdf` çalışma alanında bulunamadı.**
> Bu nedenle bu belgedeki **tüm gereksinimler GEÇİCİDİR (provisional)**. Gereksinimler öğrencinin
> verdiği proje tanımından (brief) alınmıştır; **hiçbiri hocanın belgesine göre doğrulanmamıştır.**
>
> "Zorunlu mu?" sütunundaki hiçbir değer hocanın belgesiyle teyit edilmemiştir. Bir satırın
> "Tamamlandı" olması, yalnızca **bizim yorumumuzdaki** gereksinimin karşılandığını gösterir;
> hocanın beklentisini karşıladığı anlamına gelmez.
>
> ### Öğrencinin yapması gerekenler
> 1. `Donem_Projesi_Foyu.pdf` dosyasını depo köküne (`docs/` klasörüne de olabilir) koyun
>    **veya** geliştiriciye doğrudan iletin.
> 2. Bu belgenin yeniden denetlenmesini (re-audit) isteyin: her satır PDF'teki madde ile
>    karşılaştırılacak, "Zorunlu mu?" sütunu PDF'e göre güncellenecek, eksik maddeler eklenecektir.
> 3. Aşağıdaki **"Hocaya sorulacak sorular"** bölümündeki soruları hocaya iletin
>    (özellikle Windows Forms / DevExpress ve raporlama formatı).
> 4. PDF gelene kadar bu belgeye dayanarak "hocanın tüm şartları karşılandı" **denmemelidir**.

---

## Denetim kaydı (Audit log)

### 2026-12-20 — İkinci denetim: PDF hâlâ yok (ENGEL / BLOCKER)

- **Arama:** Çalışma alanı (`/var/home/cybrex/bessamodev`) ve kullanıcı klasörü dosya **adına göre** tekrar tarandı
  (`Donem_Projesi*`, `*dönem*projesi*`, `*proje*föy*` vb.). `Donem_Projesi_Foyu.pdf` **bulunamadı**.
  Kişisel belgeler açılmadı; yalnızca dosya adları karşılaştırıldı.
- **Sonuç:** Hocanın zorunlu gereksinimleri **hâlâ doğrulanamıyor.** Aşağıdaki matristeki "Tamamlandı" değerleri
  yalnızca öğrencinin brief'ine göre geçerlidir.
- **DevExpress zorunlu mu?** → **DOĞRULANAMADI.** PDF olmadan bilinemez. Projede DevExpress yok (lisans + özel NuGet
  beslemesi gerekir). Zorunluysa geçiş planı: `docs/FINAL_HANDOFF.md` §6.
- **Raporlama şartı nedir?** → **DOĞRULANAMADI.** Mevcut: ekranda özet raporlar (`ReportsView`) + CSV dışa aktarma
  (`IReportService.ExportRequestsCsvAsync`, `src/ApartmentManagement.Application/Services/ReportService.cs`).
  PDF/Excel/grafikli rapor veya DevExpress XtraReports isteniyorsa **eksik**tir.
- **Bu denetimde yeniden doğrulananlar (kanıt):** `dotnet build --no-incremental` → 0 uyarı, 0 hata;
  `dotnet test` → 379/379 geçti (Domain 119, Application 87, Infrastructure 81, AI 92);
  `scripts/run-demo.sh --db <geçici> --models <geçici>` → çıkış kodu 0; proje referansları katman kurallarına uygun.

### Eksik veya doğrulanamayan gereksinimler (PDF gelene kadar)

| # | Konu | Durum | Not |
|---|---|---|---|
| 1 | Hocanın föyündeki tüm zorunlu maddeler | **DOĞRULANAMADI** | PDF yok — en yüksek öncelikli engel. |
| 2 | DevExpress kullanımı | **Yapılmadı / zorunluluğu bilinmiyor** | Lisans gerekir; plan `docs/FINAL_HANDOFF.md` §6. |
| 3 | Windows Forms uygulamasının çalıştırılması | **DOĞRULANMADI** | Linux'ta derlendi, hiç çalıştırılmadı. Windows'ta test gerekli. |
| 4 | Rapor formatı (PDF/Excel/grafik) | **DOĞRULANAMADI** | Şu an ekran + CSV. |
| 5 | Sunum (slayt/video) | **Yapılmadı** | Yalnızca `docs/DEMO_GUIDE.md` senaryosu var. |
| 6 | GitHub deposu | **Yapılmadı (bilinçli)** | Onay bekliyor; komutlar `docs/FINAL_HANDOFF.md` §7. |
| 7 | Ekran görüntüleri | **Yapılmadı** | Windows'ta uygulama çalıştırılınca eklenecek. |
| 8 | Giriş/rol sistemi (login) | **Yapılmadı** | Brief'te yok; föyde isteniyorsa eksik. |

---

## Durum değerleri (Status legend)

| Durum | Anlamı |
|---|---|
| **Planlandı** | Mimaride yeri belirlendi, kod henüz yazılmadı. |
| **Uygulanıyor** | Kod yazılıyor; derleme/test kanıtı henüz yok. |
| **Kısmen** | Bir bölümü çalışıyor ve kanıtlı; eksik kısım açıkça belirtilmiştir. |
| **Tamamlandı (kanıt: …)** | Uygulandı **ve** kanıtı var (test adı, komut çıktısı, dosya yolu). Kanıtsız "Tamamlandı" yazılmaz. |
| **Yapılmadı** | Bilinçli olarak yapılmadı (ör. DevExpress, GitHub push); nedeni satırda yazılıdır. |
| **DOĞRULANMADI** | Bu ortamda doğrulanamıyor (ör. Linux'ta WinForms çalıştırma) veya hocanın şartı bilinmiyor. |

"Zorunlu mu?" sütunu için kullanılan ifadeler:
- **Doğrulanamadı (PDF yok) — brief'te belirtilmiş**: Öğrencinin brief'i bu maddeyi istiyor; hocanın belgesinde olup olmadığı bilinmiyor.
- **Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor**: Brief bu teknolojinin zorunlu olup olmadığını açıkça sorguluyor.
- **Doğrulanamadı (PDF yok) — mühendislik kararı**: Brief'te zorunlu değil ama kalite için eklendi.

---

## Uyumluluk Matrisi

> Durumlar 2026-12-19 tarihli doğrulamaya göredir: `dotnet build` → 0 uyarı / 0 hata;
> `dotnet test` → 379 test geçti, 0 başarısız (Domain 119, Application 87, Infrastructure 81, AI 92);
> DemoConsole komutları Linux'ta boş bir veritabanı üzerinde çalıştırıldı (çıkış kodu 0).
> Ayrıntılar: `docs/TESTING.md`, `docs/PROJECT_STATUS.md`.
> "Zorunlu mu?" sütunu **hâlâ doğrulanamadı** (PDF yok).

| # | Gereksinim | Zorunlu mu? | Uygulama | Durum |
|---|---|---|---|---|
| 1 | **C#** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (birincil dil) | Tüm katmanlar C# ile; .NET 10 LTS (SDK 10.0.405), `Nullable` ve `ImplicitUsings` açık (`Directory.Build.props`). | Tamamlandı (kanıt: `dotnet build --no-incremental` → 0 uyarı, 0 hata) |
| 2 | **OOP kavramları** (kapsülleme, kalıtım, çok biçimlilik, soyutlama, arayüzler) | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (dersin ana amacı) | Kapsülleme: private setter'lar, doğrulayan kurucular (`Apartment`, `MaintenanceRequest`). Kalıtım: `BaseEntity` → `Person` → `Resident` / `BuildingManager`. Soyutlama: `abstract BaseEntity`, `abstract Person.GetRoleDescription()`. Çok biçimlilik: `GetRoleDescription()` / `ToString()` override, polimorfik `List<Person>` rehberi. Arayüzler: `IRepository<T>`, `IUnitOfWork`, `I*Service`, `IRequestClassificationService`. Değer nesnesi: `PhoneNumber`. Ayrıntılı eşleme: `docs/OOP_CONCEPTS.md`. | Tamamlandı (kanıt: `docs/OOP_CONCEPTS.md`; `PolymorphismTests`, `PhoneNumberTests`, `DomainExceptionTests` geçiyor) |
| 3 | **Windows Forms** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | `src/ApartmentManagement.Desktop` (`net10.0-windows`, `UseWindowsForms`, `EnableWindowsTargeting`). Ekranlar: Gösterge Paneli, Daireler, Sakinler, Arıza Talepleri ("AI ile Öner"), Raporlar, Rehber. Linux'ta **derlenir** ama **çalıştırılamaz**. | Kısmen — kod yazıldı ve derlendi (0 uyarı); **çalıştırma DOĞRULANMADI** (Windows gerekli) |
| 4 | **DevExpress** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | **Kullanılmadı.** Ticari lisans ve özel NuGet beslemesi gerekiyor; bu ortamda mevcut değil. Geçiş notları: `docs/UI_HANDOFF.md` bölüm 12. Bkz. ADR-003. | Yapılmadı — zorunluysa eksik (DOĞRULANMADI) |
| 5 | **Veritabanı** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | SQLite + EF Core 10.0.16 (code-first). Dosya: `apartment_management.db` (`LocalApplicationData/ApartmentManagement/`). Migration: `20261219173040_InitialCreate`. İlişkiler: Daire 1-N Sakin, Sakin 1-N Talep, Daire 1-N Talep (Restrict). Sahte Türkçe tohum verisi. Ayrıntı: `docs/DATABASE.md`. | Tamamlandı (kanıt: `MigrationTests`, `DbSeederTests`, `MappingTests`; DemoConsole `init` → 8 daire, 10 sakin, 12 talep; `PRAGMA integrity_check` = ok, `foreign_key_check` boş) |
| 6 | **CRUD** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | Daire, Sakin ve Arıza Talebi için Ekle / Listele / Güncelle / Sil (+ arama, filtreleme, durum değiştirme) — Application servisleri üzerinden. Silme kuralları: sakini veya talebi olan daire, talebi olan sakin silinemez (`BusinessRuleException`). | Tamamlandı — servis katmanında (kanıt: `ApartmentServiceTests`, `ResidentServiceTests`, `MaintenanceRequestServiceTests`, `*RepositoryTests`, DemoConsole `demo`). Desktop ekranlarından CRUD **DOĞRULANMADI** |
| 7 | **Yapay Zeka** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş ("gerekliyse") | ML.NET 5.0.1 ile **yerel, çevrimdışı** metin sınıflandırma: açıklamadan kategori ve öncelik tahmini (`FeaturizeText` + `SdcaMaximumEntropy`). Türkçe etiketli veri seti (`maintenance_requests_tr.csv`, 292 satır). Kullanıcı öneriyi kabul eder veya değiştirir (override); öneri ve güven değeri kaydedilir. Ücretli API / API anahtarı yok. Ayrıntı: `docs/AI_CLASSIFICATION.md`. | Tamamlandı (kanıt: AI.Tests 92/92; ayrılmış testte kategori MicroAccuracy 0,878, öncelik 0,633; DemoConsole `classify`) — öncelik modeli zayıf, bkz. sınırlamalar |
| 8 | **Raporlama** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | Kategori / öncelik / durum bazında sayılar ve yüzdeler (LINQ `GroupBy`), açık yüksek öncelikli talepler, AI kabul oranı, Gösterge Paneli özeti. Dışa aktarma: CSV (`;` ayırıcı, UTF-8 BOM). **PDF / Excel / grafik yok** (format hocadan teyit edilmeli). | Kısmen (kanıt: `ReportServiceTests`, DemoConsole `report` ve `export-csv`). Desktop `ReportsView` çalıştırılmadı; PDF/Excel/grafik yok |
| 9 | **Katmanlı mimari** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş ("basit katmanlı mimari") | Domain, Application, Infrastructure, AI, Desktop, DemoConsole projeleri; bağımlılık kuralları `docs/ARCHITECTURE.md`'de. UI'da veritabanı sorgusu ve iş kuralı yok. | Tamamlandı (kanıt: `.csproj` proje referansları; `docs/QA_REPORT.md` §6) |
| 10 | **Test** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (otomatik test) | xUnit 2.9.3: `Domain.Tests`, `Application.Tests` (el yazımı sahte nesneler/fakes), `Infrastructure.Tests` (gerçek SQLite in-memory), `AI.Tests`. WinForms arayüz testi yok. Ayrıntı: `docs/TESTING.md`. | Tamamlandı (kanıt: `dotnet test` → 379 geçti, 0 başarısız) — Desktop UI testi yok |
| 11 | **GitHub** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | Yerel git deposu, özellik dalı (`feat/apartment-management-oop-mvp`), açıklayıcı commit'ler, `.gitignore`, `LICENSE` (MIT). **Uzak depo (remote) tanımlı değil; push yapılmadı** — öğrencinin kendi hesabıyla yapması gerekir. | Kısmen — yerel commit'ler var; push **Yapılmadı** |
| 12 | **Dokümantasyon** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | `README.md`, `docs/ARCHITECTURE.md`, `docs/REQUIREMENTS_COMPLIANCE.md` (bu belge), `docs/OOP_CONCEPTS.md`, `docs/DATABASE.md`, `docs/AI_CLASSIFICATION.md`, `docs/TESTING.md`, `docs/INSTALLATION.md`, `docs/DEMO_GUIDE.md`, `docs/PROJECT_STATUS.md`, `docs/UI_HANDOFF.md`, `docs/BASSAM_TASKS.md`, `docs/QA_REPORT.md`. | Tamamlandı (kanıt: dosyalar depoda) — Mermaid diyagramlarının GitHub'da görüntülenmesi DOĞRULANMADI |
| 13 | **Sunum** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | `docs/DEMO_GUIDE.md`: 10–15 dakikalık sunum senaryosu ve olası sorular. Slayt dosyası hazırlanmadı; ekran görüntüleri yok. | Kısmen — senaryo hazır; slayt Yapılmadı; format DOĞRULANMADI |
| 14 | **Linux'ta doğrulama** (DemoConsole) | Doğrulanamadı (PDF yok) — mühendislik kararı | `src/ApartmentManagement.DemoConsole`: `init`, `dashboard`, `apartments`, `residents`, `requests`, `contacts`, `classify`, `train`, `report`, `export-csv`, `demo`. Bkz. ADR-008. | Tamamlandı (kanıt: komutlar Linux'ta çalıştırıldı, çıkış kodu 0; `demo` art arda iki kez başarılı) |
| 15 | **Hata yönetimi** (exception handling) | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (OOP kontrol listesi) | `DomainException` hiyerarşisi; `UnitOfWork` veritabanı hatalarını `DatabaseOperationException`'a çevirir; arayüz Türkçe güvenli mesaj gösterir (`UiErrorHandler`, DemoConsole `Program.cs`), beklenmeyen hatalar genel mesaj + günlük. | Tamamlandı (kanıt: `DomainExceptionTests`, `DuplicateApartmentNumber_ThrowsUniqueConstraintError`, DemoConsole `demo` adımları 3, 7–10). Desktop'taki mesaj kutuları DOĞRULANMADI |

---

## Hocaya sorulacak sorular (Professor's requirements to confirm)

PDF olmadığı için aşağıdaki sorular **hocaya veya ödev föyüne** sorulmalıdır. Cevaplar bu belgeye işlenmelidir.

1. **Windows Forms zorunlu mu?** Yoksa başka bir masaüstü/web arayüzü (WPF, Avalonia, ASP.NET) kabul ediliyor mu?
2. **DevExpress zorunlu mu, isteğe bağlı mı?** Zorunluysa, üniversite/öğrenci lisansı veya deneme sürümü sağlanıyor mu? (Lisans olmadan projeye eklenemez.)
3. **Hangi veritabanlarına izin veriliyor?** SQLite kabul edilir mi, yoksa SQL Server / MySQL / PostgreSQL mi bekleniyor? ORM (Entity Framework Core) kullanımı serbest mi, yoksa ADO.NET ile ham SQL mi isteniyor?
4. **Yapay zeka kısmı nasıl olmalı?** Makine öğrenmesi modeli (eğitim + tahmin) şart mı, yoksa herhangi bir "akıllı" özellik (kural tabanlı, hazır API) yeterli mi? Harici/ücretli API (ör. OpenAI) kullanımı serbest mi yasak mı?
5. **Raporlama formatı ne olmalı?** Ekranda tablo/grafik yeterli mi, yoksa PDF veya Excel çıktısı mı bekleniyor? Grafik (chart) zorunlu mu?
6. **Sunum:** Süresi ne kadar? Canlı demo gerekli mi? Slayt formatı ve teslim şekli nedir?
7. **Kullanıcı girişi / yetkilendirme** (login, roller) bekleniyor mu? (Şu an kapsam dışı.)
8. **GitHub teslimi:** Depo herkese açık mı olmalı, hocaya erişim mi verilmeli? Commit geçmişi değerlendiriliyor mu?
9. **Hangi OOP kavramları puanlanıyor?** (ör. arayüz, soyut sınıf, kalıtım, çok biçimlilik, generic, LINQ, olaylar/events, hata yönetimi) — Belirli bir liste var mı?
10. **Birim testi** zorunlu mu, ek puan mı?
11. **Grup çalışması:** Ekip üyelerinin katkısının ayrıca belgelenmesi isteniyor mu?
12. **.NET sürümü** konusunda kısıt var mı? (Laboratuvar bilgisayarlarında .NET 10 SDK kurulu mu?)

---

## Yeniden denetim kontrol listesi (PDF geldiğinde)

- [ ] PDF'in tüm sayfaları okundu.
- [ ] Her PDF maddesi bu matriste bir satıra karşılık geliyor (eksik madde eklendi).
- [ ] "Zorunlu mu?" sütunu PDF'e göre güncellendi ("Doğrulanamadı" ifadeleri kaldırıldı).
- [ ] Zorunlu olup eksik kalan maddeler (ör. DevExpress, PDF rapor) öncelikli görev listesine eklendi.
- [ ] "Tamamlandı" satırlarının her biri bir kanıt (test adı, komut çıktısı, dosya yolu) içeriyor.
