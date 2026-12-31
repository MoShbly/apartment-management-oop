# Gereksinim Uyumluluk Raporu — Dönem Projesi Föyüne Göre

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Ders:** Nesne Tabanlı Programlama (2. Sınıf) — Dönem Projesi
**Denetim tarihi:** 2026-12-20 (üçüncü denetim — ilk kez hocanın föyüne göre)
**Denetlenen sürüm:** dal `feat/apartment-management-oop-mvp`, commit `bd50074`

> **Kaynak:** Hocanın föyünün metni (*"Nesne Tabanlı Programlama · Dönem Projesi Föyü"*, 4 sayfa) öğrenci tarafından
> metin olarak iletildi. `Donem_Projesi_Foyu.pdf` dosyası bu denetim sırasında depoda **henüz yoktu**; bu nedenle
> sayfa düzeni ve özellikle **rubrik tablosu** (metin kopyalamada sütunları karışmış) PDF'in kendisiyle
> **yeniden teyit edilmelidir.** Aşağıdaki her madde föy metnindeki ifadeye dayanır.

---

## 1. Kısa sonuç

**Proje, föyün zorunlu şartlarını henüz KARŞILAMIYOR.** İş mantığı, veritabanı, yapay zeka ve OOP tarafı güçlü ve
kanıtlı; ancak dört zorunlu kalem eksik:

1. **DevExpress arayüzü (zorunlu, §2.2)** — projede hiç DevExpress yok. Föy açıkça *"Standart Windows Forms kontrolleri
   tek başına yeterli sayılmaz"* diyor. **En kritik eksik.**
2. **GitHub reposu (zorunlu, §2.4, §6.1)** — repo henüz oluşturulmadı; commit geçmişi tek günde oluştu (bkz. §6).
3. **Yazılı rapor (§6.2)** — föyün istediği formatta rapor yok (belgeler `docs/` altında var ama rapor değil).
4. **Canlı demo (§6.3)** — uygulama Windows'ta hiç çalıştırılmadı; DevExpress olmadan demo föye uymaz.

Ayrıca **§8 (Kurallar ve Akademik Dürüstlük)** ile ilgili önemli noktalar var; bkz. §6.

---

## 2. Madde madde uyumluluk matrisi

Durum değerleri: **✅ Karşılanıyor (kanıtlı)** · **🟡 Kısmen** · **❌ Eksik** · **⚠️ Risk / dikkat** · **❔ Doğrulanmadı**

### §Künye ve §2 — Teknik Gereksinimler

| # | Föy maddesi | Zorunlu? | Mevcut uygulama ve kanıt | Durum | Gerekli değişiklik |
|---|---|---|---|---|---|
| 1 | Proje türü: **bireysel** (künye, §1, §8) | Evet | Proje tek depoda; Muhammed Elşibli sunan öğrenci olarak bildirildi, diğer öğrencinin projesi ayrıdır. Kod geliştirmede yapay zekâ araçları kullanıldı | ⚠️ | §6'ya bakın; hocaya danışılmalı ve raporda belirtilmeli |
| 2 | Geliştirme ortamı: **Visual Studio 2026 & C#** (künye, §2.1) | Evet | C# / .NET 10 (`Directory.Build.props`, tüm `*.csproj`). Proje Linux'ta .NET SDK 10.0.405 ile geliştirildi; **Visual Studio 2026'da hiç açılmadı** | 🟡 | Çözümü VS 2026'da açıp derle/çalıştır; belgelerde "VS 2022 17.14+" yerine **VS 2026** yaz |
| 3 | **Masaüstü (Windows Forms)** uygulaması (§2.1) | Evet ("beklenir") | `src/ApartmentManagement.Desktop` — `net10.0-windows`, `UseWindowsForms`; 6 ekran + 4 form; Linux'ta 0 uyarıyla derleniyor | 🟡 | Windows'ta çalıştırılmadı → çalıştırıp test et |
| 4 | **DevExpress bileşenleri** (GridControl, form kontrolleri, rapor araçları); standart WinForms tek başına yeterli değil (§2.2) | **Evet (zorunlu)** | Yok. Arayüz standart `DataGridView`, `Button`, `TextBox`, `ComboBox` kullanıyor | ❌ | DevExpress WinForms ekle (deneme veya lisans): `GridControl`, `XtraForm`, `TextEdit`/`LookUpEdit`, `SimpleButton`, gezinme için `AccordionControl`, rapor için `XtraReport`. Plan: `docs/FINAL_HANDOFF.md` §6. Paketler nuget.org'da mevcut (ör. `DevExpress.Win.Grid` 26.2.3 — 2026-12-20'de doğrulandı) |
| 5 | DevExpress 30 günlük deneme süresi / filigran uyarısı (§2.2) | Planlama | — | ⚠️ | Denemeyi teslime yakın başlat; filigranlı ekran görüntüsü ve dışa aktarım olmaması için takvimi planla |
| 6 | **Veritabanı kullanılmalı, Access hariç** (§2.3) | Evet | SQLite (föyde izinli seçenek 4) — `src/ApartmentManagement.Infrastructure/Persistence/Context/AppDbContext.cs` | ✅ | — |
| 7 | Bağlantı: ADO.NET veya **EF Core (önerilir)** (§2.3) | Evet | EF Core 10.0.16, code-first migration `Persistence/Migrations/20261219173040_InitialCreate.cs`; 81 Infrastructure testi gerçek SQLite üzerinde | ✅ | — |
| 8 | **GitHub hesabı** (§2.4-1) | Evet | Hesap var (`gh auth status`: giriş yapılmış) | ✅ | Repo, projeyi teslim eden öğrencinin hesabında olmalı (§6) |
| 9 | **GitHub reposunda geliştirme**; repo herkese açık veya hocaya erişim verilmiş (§2.4-2) | Evet | Uzak depo yok; hiçbir şey push edilmedi | ❌ | Repo oluştur; özel ise hocayı ortak çalışan (collaborator) olarak ekle |
| 10 | **Düzenli ve anlamlı commit geçmişi; tek seferde yükleme değil, süreç içinde gelişme** (§2.4-3) | Evet | 11 anlamlı commit, ama hepsi **2026-12-19 20:17 – 2026-12-20 00:31** arasında (≈4 saat) | ⚠️ | Kalan iş (DevExpress, rapor, testler) gerçek, düzenli commit'lerle yapılmalı. **Tarihleri geriye almak veya sahte geçmiş üretmek yapılmamalı** (§8 ile çelişir) |
| 11 | **Açıklayıcı README** (tanıtım, çalıştırma adımları, teknolojiler) (§2.4-4, §6.1) | Evet | `README.md`: Özellikler, Mimari, Teknolojiler, Kurulum, Çalıştırma, Test bölümleri var | 🟡 | DevExpress eklendikten sonra Teknolojiler/Kurulum güncellenmeli; ekran görüntüleri eklenmeli |
| 12 | **API anahtarı, bağlantı dizesi, parola repoya yüklenmemeli; .gitignore ile hariç tut** (§2.4, §8) | Evet | Anahtar yok (yerel ML.NET; ücretli API yok). `appsettings.json` içinde bağlantı dizesi **boş**; `.gitignore` `*.db`, `.env`, `appsettings.*.local.json`, model zip'lerini hariç tutuyor; QA taraması (`docs/QA_REPORT.md`) git geçmişinde sır bulmadı | ✅ | DevExpress besleme anahtarı/lisans dosyası eklenirse **asla** commit edilmemeli |
| 13 | **Yapay zeka desteği zorunlu** (§2.5) — ML.NET örnek olarak listelenmiş | **Evet** | ML.NET 5.0.1 yerel sınıflandırma: `src/ApartmentManagement.AI/Classification/MlNetRequestClassificationService.cs`; kategori doğruluğu 0.878, öncelik 0.633 (ayrılmış test kümesi); 92 AI testi | ✅ | İsteğe bağlı: DevExpress AI bileşenleri de değerlendirilebilir (zorunlu değil) |

### §3 — Nesne Tabanlı Programlama Beklentileri

| # | Beklenti | Kanıt (dosya) | Durum |
|---|---|---|---|
| 14 | Sınıflar ve nesneler; anlamlı sınıf tasarımı | `src/ApartmentManagement.Domain/Entities/*` (Apartment, Resident, BuildingManager, MaintenanceRequest) | ✅ |
| 15 | Kapsülleme (property, erişim belirleyici, doğrulama) | private set + doğrulayan yapıcılar/metotlar: `Entities/MaintenanceRequest.cs`, `Entities/Apartment.cs`, `ValueObjects/PhoneNumber.cs`, `Common/Guard.cs` | ✅ |
| 16 | Kalıtım ve/veya çok biçimlilik | `BaseEntity → Person → Resident / BuildingManager`; `GetRoleDescription()` override; `DomainException` hiyerarşisi; Desktop'ta `ViewBase.RefreshDataAsync()` override | ✅ |
| 17 | Arayüzler ve/veya soyut sınıflar | `Domain/Interfaces/*` (IRepository<T>, IUnitOfWork…), `Application/Interfaces/*` (6 servis + IRequestClassificationService); soyut `BaseEntity`, `Person`, `Repository<T>` | ✅ |
| 18 | Koleksiyonlar (List, Dictionary) ve **generic** yapılar | `Dictionary<RequestStatus, RequestStatus[]>` (`MaintenanceRequest.cs`), `IRepository<T>` / `Repository<T>`, LINQ `GroupBy` (`Application/Services/ReportService.cs`) | ✅ |
| 19 | İstisna yönetimi (try/catch) | `DomainException` hiyerarşisi; `Infrastructure/Repositories/UnitOfWork.cs` DbUpdateException çevirisi; Desktop `Common/UiOperation.cs` + `UiErrorHandler.cs`; DemoConsole `Program.cs` | ✅ (UI kısmı Windows'ta test edilmedi) |
| 20 | Katmanlı yapı (arayüz — iş mantığı — veri erişimi) — tavsiye | Domain / Application / Infrastructure / AI / Desktop projeleri; referanslar katman kurallarına uygun (2026-12-20 kontrol) | ✅ |

Ayrıntılı eşleme ve sunum örnekleri: `docs/OOP_CONCEPTS.md`.

### §4 — Konu seçimi

| # | Madde | Durum | Not |
|---|---|---|---|
| 21 | Konu öğrenci tarafından belirlenir; **aynı konu en fazla 3 öğrenci** | ❔ | "Apartman arıza/talep takibi" konusunun sınıf listesine kaydedildiğini ve kotanın dolmadığını öğrenci teyit etmeli |
| 22 | Konu teknik gereksinimleri karşılayacak kadar kapsamlı | ✅ | 3 ilişkili tablo, CRUD, AI, raporlama |

### §5 — Beklenen Asgari Kapsam

| # | Madde | Zorunlu? | Kanıt | Durum | Gerekli değişiklik |
|---|---|---|---|---|---|
| 23 | Veritabanında **CRUD** (ekle/listele/güncelle/sil) | Evet | Servisler: `ApartmentService`, `ResidentService`, `MaintenanceRequestService`; 87 Application + 81 Infrastructure testi; DemoConsole `demo` senaryosu Linux'ta çalıştı | 🟡 | Servis/veri katmanı ✅; **arayüzden CRUD Windows'ta test edilmedi** |
| 24 | **Birden fazla ilişkili tablo**, düşünülmüş tasarım | Evet | `Apartments`, `People` (TPH: Resident/BuildingManager), `MaintenanceRequests`; FK'ler Restrict; benzersiz indeks — `docs/DATABASE.md` | ✅ | — |
| 25 | **DevExpress bileşenleriyle** düzenli ve kullanışlı arayüz | Evet | Arayüz var ama standart WinForms | ❌ | Madde 4 ile aynı |
| 26 | **Girdi doğrulama** ve anlamlı hata/uyarı mesajları | Evet | Domain + `Application/Validators/*`; Türkçe güvenli mesajlar; UI `MessageBox` ile gösteriyor | 🟡 | Alan yanında doğrulama (DevExpress `DXErrorProvider` / `ErrorProvider`) ve Windows'ta test |
| 27 | (Opsiyonel) Raporlama veya dışa aktarma | Hayır | Ekranda özet rapor (`Views/ReportsView`) + CSV (`IReportService.ExportRequestsCsvAsync`) | ✅ | Öneri: DevExpress `XtraReport` ile PDF/Excel (föy "rapor araçları"ndan söz ediyor) |
| 28 | (Opsiyonel — bonus) Yapay zeka özelliği | — | Madde 13 | ✅ | Not: §2.5 ve rubrik AI'yı **zorunlu** sayıyor; §5 "opsiyonel" diyor — zorunlu kabul edin |

### §6 — Teslim Edilecekler

| # | Teslim | Durum | Gerekli değişiklik |
|---|---|---|---|
| 29 | **6.1 GitHub reposu:** çalışan kodun tamamı, anlamlı commit geçmişi, README | ❌ / ⚠️ | Repo oluştur, hocaya erişim ver; commit geçmişi notu (madde 10) |
| 30 | **6.2 Yazılı rapor** — başlıklar: (1) Kapak: ad-soyad, numara, proje adı · (2) Özet ve amaç · (3) Kullanılan teknolojiler (VS, **DevExpress**, veritabanı, AI) · (4) Veritabanı tasarımı / ER şeması · (5) Sınıf yapısı ve mimari (UML, OOP kavramlarının yeri) · (6) **Ekran görüntüleri** · (7) Karşılaşılan zorluklar ve çözümler · (8) Sonuç, GitHub bağlantısı, kaynaklar | ❌ | Rapor yazılmalı (Word/PDF). Hazır içerik kaynakları: (2) `README.md`; (4) `docs/DATABASE.md` (Mermaid ER); (5) `docs/ARCHITECTURE.md`, `docs/OOP_CONCEPTS.md`; (7) `docs/QA_REPORT.md`. **Eksik:** kapak bilgileri (öğrenci yazar), ekran görüntüleri (Windows + DevExpress sonrası), GitHub bağlantısı, kaynakça, **yapay zeka kullanım beyanı** (§8) |
| 31 | **6.3 Sunum / canlı demo:** canlı gösterim, kısa teknik anlatım, AI gösterimi | 🟡 | Senaryo hazır (`docs/DEMO_GUIDE.md`), ama canlı demo için uygulamanın Windows'ta DevExpress arayüzüyle çalışması gerekir |

### §7 — Değerlendirme rubriği (tahmini durum)

Föy metnindeki tablo kopyalamada karışmıştır; puanların toplamı 100 olacak şekilde en olası okuma aşağıdadır.
**PDF ile teyit edilmelidir.**

| Ölçüt | Puan (olası) | Şu anki durum |
|---|---|---|
| İşlevsellik ve tamlık (uygulama çalışıyor, özellikler eksiksiz) | 25 | 🟡 Servisler tam ve test edilmiş; arayüz Windows'ta çalıştırılmadı |
| OOP ilkeleri ve kod kalitesi | 20 | ✅ Güçlü (madde 14–20; 379 test, 0 uyarı) |
| Veritabanı tasarımı ve entegrasyonu | 15 | ✅ Güçlü |
| DevExpress arayüz kalitesi | 10 | ❌ DevExpress yok → bu ölçütten puan alınamaz |
| GitHub kullanımı (commit geçmişi, README) | 10 | ❌ / ⚠️ Repo yok; geçmiş tek gün |
| Yazılı rapor | 10 | ❌ Yok |
| Sunum / canlı demo | 10 | 🟡 Senaryo var, demo yapılamaz durumda |
| Yapay zeka entegrasyonu (zorunlu) | +10 | ✅ ML.NET |

---

## 3. Eksikler ve gerekli değişiklikler (öncelik sırasıyla)

| Öncelik | Eksik | Ne yapılmalı | Etkilenen yer |
|---|---|---|---|
| 1 — Kritik | DevExpress arayüzü | Windows + VS 2026'da DevExpress WinForms (deneme/lisans) kur; Desktop projesine paketleri ekle; ekranları DevExpress kontrolleriyle yeniden kur (GridControl, XtraForm, LookUpEdit, SimpleButton, AccordionControl); isteğe bağlı XtraReport ve ChartControl | **Yalnız** `src/ApartmentManagement.Desktop/` (Domain/Application/Infrastructure/AI değişmez) |
| 2 — Kritik | Windows'ta çalıştırma ve test | Uygulamayı VS 2026'da çalıştır; `docs/UI_TASKS.md` §5 el testi listesi | Desktop |
| 3 — Kritik | GitHub reposu + hoca erişimi | Öğrencinin hesabında repo; hocaya erişim; anlamlı, düzenli commit'lerle devam | Git |
| 4 — Yüksek | Akademik dürüstlük (bireysellik, AI beyanı) | §6'daki konuları hocayla netleştir; raporda AI kullanımını açıkça yaz | Rapor, süreç |
| 5 — Yüksek | Yazılı rapor | Föyün 8 başlığıyla rapor; ER şeması, UML/sınıf açıklamaları, ekran görüntüleri, zorluklar, GitHub linki, kaynaklar | Yeni belge (öğrencinin) |
| 6 — Orta | Alan bazlı doğrulama geri bildirimi | DevExpress `DXErrorProvider` ile alan yanında hata | Desktop |
| 7 — Orta | Belgelerdeki eski ifadeler | "Föy bulunamadı", "DevExpress isteğe bağlı/ertelendi", "VS 2022 17.14+" ifadeleri güncellenmeli | `README.md`, `docs/FINAL_HANDOFF.md`, `docs/PROJECT_STATUS.md`, `docs/ARCHITECTURE.md` (ADR-003), `docs/UI_HANDOFF.md`, `docs/INSTALLATION.md` |
| 8 — Düşük | Konu kotası | Konunun sınıf listesinde kayıtlı olduğunu teyit et | — |

Değiştirilmesi **gerekmeyenler:** veritabanı seçimi (SQLite + EF Core föye uygun), AI yaklaşımı (ML.NET föyde açıkça örnek),
katmanlı mimari ve OOP yapısı. Mevcut iş mantığı yeniden yazılmamalıdır.

---

## 4. DevExpress ile ilgili teknik notlar

- DevExpress WinForms paketleri **nuget.org** üzerinde yayınlanıyor (2026-12-20 kontrolü: `DevExpress.Win.Grid`,
  `DevExpress.Win.Design`, `DevExpress.Win.Reporting` — en yeni kararlı sürüm **26.2.3**). Föy de bu yolu belirtiyor.
- Paketler kurulabilse de **lisans/deneme etkinleştirmesi** (Unified Installer veya lisans anahtarı) gerekir; bu Linux
  ortamında doğrulanmadı. Lisans anahtarı veya kişisel besleme URL'si **repoya eklenmemelidir.**
- DevExpress tasarımcısı ve çalıştırma yalnız **Windows + Visual Studio 2026** üzerinde mümkündür.
- Linux'taki 379 testin etkilenmemesi için DevExpress yalnız Desktop projesine eklenmelidir (test projeleri Desktop'a
  bağımlı değil).

---

## 5. Git yazar e-postası

- **Durum:** Mevcut 11 commit'in tamamında yazar e-postası **kişisel bir Gmail adresi** (`git config user.email`).
- **Föy açısından:** Repo herkese açık yapılırsa bu adres herkese görünür; özel repo + hoca erişiminde hoca ve ortak
  çalışanlar görür.
- **Öneri:** Gelecek commit'ler için GitHub'ın gizli (noreply) adresine geçmek. Mevcut geçmişin yeniden yazılması
  yalnız ilk push'tan önce ve onayla yapılmalı; tüm commit kimliklerini değiştirir (ayrıntı: `docs/FINAL_HANDOFF.md` §7).
- **Daha önemli nokta:** Yazar adı/e-postası, projeyi **teslim eden öğrenciyi** doğru yansıtmalıdır (§6). Kimliğin
  başka birine aitmiş gibi gösterilmesi yapılmamalıdır.
- **Bu denetimde hiçbir git ayarı değiştirilmedi.**

---

## 6. Föy §8 (Kurallar ve Akademik Dürüstlük) — dikkat gerektiren konular

Föy şunları söylüyor: proje **bireyseldir**; hazır bir projeyi kendi çalışması gibi teslim etmek kabul edilmez;
commit geçmişi projenin **gerçekten öğrenci tarafından ve süreç içinde** geliştirildiğini yansıtmalıdır; yapay zeka
araçlarından (kod yardımı dahil) yararlanıldıysa **raporda belirtilmelidir**.

Bu projenin mevcut durumu:
- Kodun ve belgelerin büyük bölümü **yapay zeka (Claude Code) ajanlarıyla** üretildi. Her commit bunu
  `Co-Authored-By: Claude …` satırıyla açıkça gösteriyor — bu satırlar **silinmemeli**; şeffaflık föyün istediği şeydir.
- Öğrencinin açıklamasına göre proje bireysel olarak sunulacak; başka öğrencinin projesi ayrıdır.
- Commit geçmişi ≈4 saatte oluştu; föy süreç içinde gelişme bekliyor.

**Öneriler (dürüst yol):**
1. Hocaya, kod üretiminde yapay zeka kullanımının ve dış yardımın kabul edilebilir ölçüsünü sorun.
2. Raporda yapay zeka kullanımını açıkça beyan edin (hangi kısımlar, nasıl kullanıldı).
3. Teslim eden öğrenci kodun tamamını anlayıp sunumda açıklayabilmeli (`docs/OOP_CONCEPTS.md`, `docs/DEMO_GUIDE.md` bunun için hazırlandı).
4. Kalan işi (DevExpress arayüzü, rapor) öğrencinin kendisi, gerçek ve düzenli commit'lerle yapmalı.
5. Commit tarihleri geriye alınmamalı, yazar bilgisi başka birine aitmiş gibi değiştirilmemeli, AI satırları silinmemelidir.

---

## 7. Yeniden doğrulama

- PDF dosyası depoya konunca: rubrik tablosu (§7), sayfa sayısı ve madde ifadeleri bu raporla karşılaştırılmalı.
- Bu denetimde kod değiştirilmedi. Son doğrulanmış durum: `dotnet build --no-incremental` 0 uyarı/0 hata;
  `dotnet test` 379/379 (2026-12-20).


## 30.12.2026 Güncellemesi

Gerçek dört sayfalık PDF incelendi. Güncel durum ve rubrik için [FOY_GUNCEL_TESLIM_DENETIMI.md](FOY_GUNCEL_TESLIM_DENETIMI.md) belgesine bakınız. Yukarıdaki denetim tarihsel kayıttır.
