# Sunum Rehberi (Demo Guide)

**Süre:** 10–15 dakika. **Hedef:** hocaya hem çalışan uygulamayı hem de OOP kavramlarının koddaki yerini göstermek.

> **Dürüstlük notu:** DemoConsole adımları Linux'ta gerçekten çalıştırıldı. Buradaki çıktılar gerçektir.
> Desktop (WinForms) uygulaması **hiç çalıştırılmadı (DOĞRULANMADI)**. Sunumdan önce Windows'ta mutlaka
> deneyin. Desktop çalışmazsa sunumun tamamı DemoConsole ile yapılabilir.

---

## 0. Hazırlık (sunumdan önce, 5 dakika)

```bash
dotnet build                                   # 0 uyarı, 0 hata
rm -rf ./demo                                   # Windows: Remove-Item -Recurse .\demo
dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo/demo.db --models ./demo/models init
dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo/demo.db --models ./demo/models classify "test"
```

- Son komut modeli önceden eğitir. Böylece sunumda ilk tahmin beklemeden gelir.
- Kolaylık için bir kısayol tanımlayın (Linux):
  `alias demo='dotnet run --no-build --project src/ApartmentManagement.DemoConsole -- --db ./demo/demo.db --models ./demo/models'`.
  Aşağıda `demo <komut>` bu anlama gelir. Windows'ta komutun tamamını yazın.
- IDE'de şu dosyaları sekmelerde açık tutun: `Person.cs`, `Resident.cs`, `MaintenanceRequest.cs`, `PhoneNumber.cs`,
  `ContactDirectoryService.cs`, `MaintenanceRequestService.cs`, `CompositionRoot.cs`, `DomainException.cs`.
- Gerçek veritabanınızı kullanmayın. `--db ./demo/demo.db` deneme dosyasıdır.

## 1. Akış (özet)

| # | Dakika | Ne gösterilir | Gösterilen kavram |
|---|---|---|---|
| 1 | 0:00–1:30 | Proje amacı, mimari diyagram | Katmanlı mimari, sorumlulukların ayrılması |
| 2 | 1:30–3:00 | `init`, `dashboard` | Veritabanı, migration, seed, LINQ |
| 3 | 3:00–5:00 | `Person` → `Resident` / `BuildingManager`, `contacts` | Kalıtım, soyutlama, çok biçimlilik |
| 4 | 5:00–7:00 | `MaintenanceRequest`, `PhoneNumber` | Kapsülleme, değer nesnesi |
| 5 | 7:00–10:00 | `classify` + `demo` (AI kabul) + Desktop'ta değiştirme | Arayüz üzerinden bağımlılık, yapay zeka |
| 6 | 10:00–12:00 | `demo` hata adımları | İstisna hiyerarşisi, iş kuralları |
| 7 | 12:00–13:30 | `report`, `export-csv`, testler | LINQ GroupBy, test edilebilirlik |
| 8 | 13:30–15:00 | Sınırlamalar, sorular | Dürüst değerlendirme |

## 2. Adım adım senaryo

### Adım 1 — Giriş ve mimari (1,5 dk)
- "Apartman yöneticisi arıza taleplerini kaydediyor. Yapay zeka kategori ve öncelik **öneriyor**, karar kullanıcıda."
- `docs/ARCHITECTURE.md` içindeki diyagramı gösterin: Domain hiçbir şeye bağlı değil. Desktop ve DemoConsole aynı
  servisleri kullanıyor.
- **Kavram:** katmanlı mimari, bağımlılıkların tersine çevrilmesi (Dependency Inversion).

### Adım 2 — Veritabanı (1,5 dk)
```bash
demo init
demo dashboard
```
Gerçek çıktı: "Kayıt sayıları : 8 daire, 10 sakin, 12 talep". Dashboard: Açık talep 7 (Beklemede 5, İşlemde 2),
açık yüksek öncelikli 4.
- `AppDbContext` ve `Migrations/20261219173040_InitialCreate.cs` dosyalarını kısaca gösterin.
- **Kavram:** EF Core code-first, `DashboardService` içindeki LINQ sorguları.

### Adım 3 — Kalıtım ve çok biçimlilik (2 dk)
- `Person.cs` dosyasını açın: `abstract class Person : BaseEntity` ve `public abstract string GetRoleDescription();`.
- `Resident.cs` / `BuildingManager.cs` dosyalarında `override` uygulamalarını gösterin.
```bash
demo contacts
demo contacts --search sahin
```
Çıktı: "Murat Öztürk — Bina Yöneticisi" ve sakinler "Daire Sakini". Arama "sahin" ile Emine Şahin ve Hüseyin
Şahin'i bulur.
- `ContactDirectoryService.cs` içinde `if (person is Resident)` olmadığını vurgulayın: rol bilgisi override'dan gelir.
- **Kavram:** kalıtım, soyut sınıf, çok biçimlilik, TPH (tek `People` tablosu).

### Adım 4 — Kapsülleme ve değer nesnesi (2 dk)
- `MaintenanceRequest.cs`: `Status { get; private set; }` ve durumun yalnızca `ChangeStatus(...)` ile değişmesi,
  `AllowedTransitions` sözlüğü.
- `PhoneNumber.cs`: değişmez (immutable) değer nesnesi. `Create` doğrular, `FormatForDisplay()` biçimlendirir.
- **Kavram:** kapsülleme, değişmezlik, nesnenin kendi kuralını koruması.

### Adım 5 — Yapay zeka: kabul ve değiştirme (3 dk)
```bash
demo classify "15. katta asansör çalışmıyor ve kapısı açılmıyor."
demo classify "asdkj qwe zxc"
```
Gerçek çıktı: **Asansör (%99,9)**, öncelik **Yüksek (%95,1)**. Anlamsız metin: Diğer (%41,6) ve
"⚠ Güven düşük: öneriyi kontrol edip gerekirse kategoriyi elle seçin."

```bash
demo demo
```
- 4. adımda öneri alınır, 5. adımda **kabul edilerek** talep oluşturulur: "Kategori=Asansör, Öncelik=Yüksek …
  Değiştirildi: Hayır (öneri kabul edildi)".
- **Değiştirme (override)** gösterimi:
  - Desktop'ta (DOĞRULANMADI): Arıza Talepleri → Yeni → açıklama yazın → "AI ile Öner" → kategoriyi elle
    değiştirin → Kaydet. Listede "Değiştirildi: Evet" görünmeli.
  - Desktop yoksa: örnek verideki Id 5 "Giriş kapısı kilitlenmiyor" talebini gösterin. Öneri Diğer (%42),
    seçilen Güvenlik. `demo requests --search kapısı` komutunu kullanın. Ardından `demo report` içindeki
    "kabul oranı %75,0" satırını gösterin.
- `MaintenanceRequestService` yapıcısını gösterin: `IRequestClassificationService` arayüzünü alır. Servis
  ML.NET'i bilmez.
- **Kavram:** arayüz (interface), bağımlılık enjeksiyonu, "yapay zeka öneri verir, karar insanda".

### Adım 6 — Hata yönetimi (2 dk)
`demo demo` çıktısındaki "Reddedildi" satırları (aynı komutun devamı):

| Adım | Gerçek mesaj | İstisna |
|---|---|---|
| Geçersiz telefon "12345" | "Geçerli bir telefon numarası giriniz (örn. 0532 123 45 67)." | `DomainValidationException` |
| Tamamlandı → Beklemede | "Tamamlanan bir talebin durumu değiştirilemez." | `InvalidStatusTransitionException` |
| Kapanmış talebi düzenleme | "Kapanmış (tamamlanan veya iptal edilen) bir talep düzenlenemez." | `BusinessRuleException` |
| Aynı daire numarası | "Daire zaten kayıtlı: DEMO-15." | `DuplicateEntityException` |
| Sakini olan daireyi silme / talebi olan sakini silme / sakini olan daireyi "Boş" yapma | Türkçe iş kuralı mesajları | `BusinessRuleException` |

- `Program.cs` içindeki tek `catch (DomainException ex)` bloğunu gösterin: tüm alt sınıflar tek yerde yakalanır.
  Çıkış kodu 1'dir.
- Senaryo kendi kayıtlarını siler ("1 talep, 1 sakin ve 1 daire (DEMO-15) silindi"). Tekrar çalıştırılabilir.
- **Kavram:** istisna hiyerarşisi (kalıtım), iş kurallarının Domain'de olması.

### Adım 7 — Rapor ve testler (1,5 dk)
```bash
demo report
demo export-csv ./demo/talepler.csv
dotnet test --no-build
```
- Rapor: kategori / öncelik / durum dağılımı, açık yüksek öncelikli talepler (Id 5, 2, 1, 7), AI kabul oranı.
- CSV Excel'de açılır (`;` ayırıcı, UTF-8 BOM, Türkçe karakterler doğru).
- Testler: **379 geçti**. `PolymorphismTests` veya `MaintenanceRequestTests` dosyasından bir test gösterin.
- **Kavram:** LINQ `GroupBy`, test edilebilirlik (sahte depolar, bellek içi SQLite).

### Adım 8 — Kapanış (1,5 dk)
Sınırlamaları siz söyleyin: küçük sentetik veri seti, öncelik modeli ≈ %63, Desktop Linux'ta çalışmıyor,
DevExpress kullanılmadı. Ardından soruları alın.

## 3. Desktop ile sunum (Windows'ta denendiyse)

Aynı sırayla: **Gösterge Paneli** (Adım 2) → **Rehber** (Adım 3) → **Sakinler**: "12345" telefonu deneyin
(Adım 4/6) → **Arıza Talepleri**: "AI ile Öner", "Öneriyi Kabul Et" veya kategoriyi değiştirin (Adım 5) →
durum değiştirme ve kapanmış talebi düzenleme (Adım 6) → **Raporlar**: CSV dışa aktarma (Adım 7). Hatalar
"Uyarı" başlıklı mesaj kutusunda görünmelidir. **(Tümü DOĞRULANMADI.)**

## 4. Yedek plan

| Sorun | Çözüm |
|---|---|
| Desktop açılmıyor | Tamamen DemoConsole ile devam edin (bu rehberin tüm adımları onunla yapılabilir) |
| İlk tahmin yavaş | Hazırlıktaki `classify "test"` adımını unutmayın |
| Veriler karıştı | `rm -rf ./demo` ve `demo init` (10 saniye) |
| `database is locked` | Diğer pencereleri / DB Browser'ı kapatın |

## 5. Hocanın sorabileceği sorular ve önerilen cevaplar

OOP kavramlarıyla ilgili sorular (kalıtım, soyut sınıf/arayüz farkı, kapsülleme, override vb.) ve cevapları
**`docs/OOP_CONCEPTS.md`** sonundaki bölümdedir. Burada mimari, veritabanı, yapay zeka ve test soruları var.

**1. Neden katmanlara ayırdınız, tek projede yapsanız olmaz mıydı?**
Olurdu, ama iş kuralları formlara dağılırdı. Şimdi kural Domain'de bir kez yazılıyor. Hem WinForms hem
DemoConsole aynı servisleri kullanıyor. Bunun kanıtı, aynı iş mantığının Linux'ta konsoldan test edilebilmesi.

**2. Infrastructure neden Application'a değil Domain'e bağlı?**
Depo arayüzleri (`IRepository<T>`, `IUnitOfWork`) Domain'de tanımlı. Infrastructure yalnızca bunları uygular. Domain
"ne lazım" der, Infrastructure "nasıl" yapar (Dependency Inversion, ADR-005).

**3. Repository ve Unit of Work neden var? EF Core zaten bunu yapmıyor mu?**
EF Core'un `DbContext`'i zaten bir Unit of Work. Ama servisler EF Core'u görmesin diye arayüzün arkasına aldık.
Böylece Application testleri veritabanı olmadan, sahte depolarla çalışıyor. Kayıt tek noktadan yapılıyor
(`SaveChangesAsync`).

**4. Neden SQLite? Gerçek bir sistemde yeterli mi?**
Kurulum gerektirmeyen tek dosyalı bir veritabanı. Tek kullanıcılı masaüstü uygulaması için yeterli. Çok kullanıcılı
ağ kullanımı için SQL Server veya PostgreSQL gerekir. EF Core sayesinde bu değişiklik çoğunlukla
`AddInfrastructure` içindeki `UseSqlite` satırıyla sınırlı kalır (yeni migration gerekir).

**5. Sakin ve yönetici neden aynı tabloda?**
EF Core'un Table-Per-Hierarchy (TPH) yöntemi. `People` tablosunda `PersonType` sütunu hangi alt sınıf olduğunu
söyler. En basit şema bu. Dezavantajı: alt sınıfa özel sütunlar (`ApartmentId`, `Title`) boş olabiliyor
(`docs/DATABASE.md`).

**6. Bir daireyi silince sakinleri ne oluyor?**
Silinemiyor. Hem servis "Bu daireye kayıtlı sakinler olduğu için silinemez" diyor, hem veritabanında `Restrict`
yabancı anahtar var. Yani iki katmanlı koruma var. Önce sakinler taşınmalı veya silinmeli.

**7. Yapay zeka gerçekten makine öğrenmesi mi, yoksa if-else mi?**
Gerçek ML: ML.NET ile `FeaturizeText` (kelime ve karakter n-gram) + `SdcaMaximumEntropy` (çok sınıflı lojistik
regresyon). Kodda anahtar kelime kuralı yok. Kanıt: `ModelTrainer.cs` ve veri setini değiştirince sonuçların
değişmesi. Anlamsız metne bile bir olasılık dağılımı veriyor (Diğer %41,6), bir kural bunu yapmazdı.

**8. Modelin doğruluğu ne kadar, nasıl ölçtünüz?**
Veriyi sabit tohumla %80 eğitim / %20 test olarak böldük. Model hiç görmediği 49 örnekte kategoride %87,8,
öncelikte %63,3 doğru. Ardından teslim edilen model tüm veriyle yeniden eğitiliyor. Test kümesi küçük, bu yüzden
sayılar yaklaşık (`docs/AI_CLASSIFICATION.md` bölüm 6).

**9. Öncelik neden bu kadar düşük?**
Öncelik öznel bir etiket. Aynı "asansör arızası" bazen acil, bazen değil. Model kat, saat veya içeride kalan biri
olup olmadığını ancak metinde yazıyorsa görebiliyor. Bu yüzden öncelik sadece öneri. Kullanıcı her zaman
değiştirebiliyor.

**10. Model yanlış tahmin ederse ne olur?**
Kullanıcı kategoriyi değiştirir. Önerilen kategori ve güven yine kaydedilir, `IsAiSuggestionOverridden` = true olur.
Rapordaki kabul oranı modelin pratikte ne kadar işe yaradığını gösterir. Güven %50'nin altındaysa ekranda uyarı
çıkar. Bilinen bir zayıflık: "aidat" örneğinde model %60,8 güvenle yanlış tahmin ediyor ve uyarı vermiyor.

**11. Veri setini nereden buldunuz?**
Proje için elle yazdık: 292 kısa Türkçe cümle, 6 kategoriye dengeli dağılmış. Gerçek kişisel veri yok. Sınırlaması:
tek bir yazım tarzını yansıtıyor, gerçek kullanıcı cümleleriyle doğruluk düşebilir.

**12. Ne test ettiniz, nasıl?**
379 otomatik test. Domain testleri saf C#. Application testleri elle yazılmış sahte depolarla. Infrastructure testleri
gerçek bellek içi SQLite ile (migration dahil). AI testleri gerçek model eğitimiyle (doğruluk alt sınırı, Türkçe
karakter, eşzamanlılık). WinForms arayüzü için otomatik test yok, bunu açıkça belirttik (`docs/TESTING.md`).

**13. Aynı anda iki kişi aynı talebi değiştirirse?**
Eşzamanlılık belirteci (concurrency token) yok, son kaydeden kazanır. SQLite tek yazara izin veriyor. Tek
kullanıcılı masaüstü uygulaması için bilinçli bir sadeleştirme.

**14. Neden DevExpress kullanmadınız?**
Ticari lisans ve özel NuGet beslemesi gerekiyor, ortamımızda yoktu. Arayüz yalnızca servis arayüzlerini çağırdığı
için DevExpress'e geçişte sadece Desktop projesi değişir (`docs/UI_HANDOFF.md` bölüm 12). Zorunluysa bu eksik kabul
edilmeli.
