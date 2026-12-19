# Gereksinim Uyumluluk Matrisi (Requirements Compliance)

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
(AI-Assisted Apartment Maintenance and Request Management System)
**Ders:** Nesne Yönelimli Programlama (OOP) — Dönem Projesi
**Son güncelleme:** 2026-12-19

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

## Durum değerleri (Status legend)

| Durum | Anlamı |
|---|---|
| **Planlandı** | Mimaride yeri belirlendi, kod henüz yazılmadı. |
| **Uygulanıyor** | Kod yazılıyor; derleme/test kanıtı henüz yok. |
| **Kısmen** | Bir bölümü çalışıyor ve kanıtlı; eksik kısım açıkça belirtilmiştir. |
| **Tamamlandı (kanıt: …)** | Uygulandı **ve** kanıtı var (test adı, komut çıktısı, dosya yolu). Kanıtsız "Tamamlandı" yazılmaz. |
| **DOĞRULANMADI** | Bu ortamda doğrulanamıyor (ör. Linux'ta WinForms çalıştırma) veya hocanın şartı bilinmiyor. |

"Zorunlu mu?" sütunu için kullanılan ifadeler:
- **Doğrulanamadı (PDF yok) — brief'te belirtilmiş**: Öğrencinin brief'i bu maddeyi istiyor; hocanın belgesinde olup olmadığı bilinmiyor.
- **Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor**: Brief bu teknolojinin zorunlu olup olmadığını açıkça sorguluyor.
- **Doğrulanamadı (PDF yok) — mühendislik kararı**: Brief'te zorunlu değil ama kalite için eklendi.

---

## Uyumluluk Matrisi

> Proje geliştirme aşamasındadır. Durumlar şu an "Planlandı / Uygulanıyor" şeklindedir;
> orkestratör (orchestrator) sonunda derleme ve test kanıtlarıyla güncelleyecektir.

| # | Gereksinim | Zorunlu mu? | Uygulama | Durum |
|---|---|---|---|---|
| 1 | **C#** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (birincil dil) | Tüm katmanlar C# ile; .NET 10 LTS (SDK 10.0.405), `Nullable` ve `ImplicitUsings` açık (`Directory.Build.props`). | Uygulanıyor |
| 2 | **OOP kavramları** (kapsülleme, kalıtım, çok biçimlilik, soyutlama, arayüzler) | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (dersin ana amacı) | Kapsülleme: private setter'lar, doğrulayan kurucular (`Apartment`, `MaintenanceRequest`). Kalıtım: `BaseEntity` → `Person` → `Resident` / `BuildingManager`. Soyutlama: `abstract BaseEntity`, `abstract Person.GetRoleDescription()`. Çok biçimlilik: `GetRoleDescription()` / `ToString()` override, polimorfik `List<Person>` rehberi. Arayüzler: `IRepository<T>`, `IUnitOfWork`, `I*Service`, `IRequestClassificationService`. Değer nesnesi: `PhoneNumber`. Ayrıntılı eşleme: `docs/OOP_KAVRAMLARI.md` (hazırlanacak). | Uygulanıyor |
| 3 | **Windows Forms** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | `src/ApartmentManagement.Desktop` (`net10.0-windows`, `UseWindowsForms`, `EnableWindowsTargeting`). Ekranlar: Dashboard, Daireler, Sakinler, Arıza Talepleri ("AI ile Öner"), Raporlar, Rehber. Linux'ta **derlenir** (çözüm derlemesi 0 hata) ama **çalıştırılamaz**; çalıştırma Windows'ta yapılmalıdır. | Uygulanıyor — çalıştırma Linux'ta DOĞRULANMADI |
| 4 | **DevExpress** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | **Kullanılmadı.** Ticari lisans ve özel NuGet beslemesi gerekiyor; bu ortamda mevcut değil. Arayüz katmanı iş kuralı içermediği için standart WinForms kontrolleri (`DataGridView` vb.) daha sonra DevExpress kontrolleriyle (`GridControl`/XtraGrid vb.) değiştirilebilir. Bkz. ADR-003. | DOĞRULANMADI — zorunluysa eksik |
| 5 | **Veritabanı** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | SQLite + EF Core 10 (code-first). Dosya: `apartment_management.db` (`LocalApplicationData/ApartmentManagement/`). Migration: `InitialCreate`. İlişkiler: Daire 1-N Sakin, Sakin 1-N Talep, Daire 1-N Talep (Restrict). Tohum verisi (seed): sahte Türkçe veriler. | Uygulanıyor |
| 6 | **CRUD** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | Daire, Sakin ve Arıza Talebi için Ekle / Listele / Güncelle / Sil (+ arama, filtreleme, durum değiştirme) — Application servisleri üzerinden. Silme kuralları: sakini veya talebi olan daire silinemez (`BusinessRuleException`). | Uygulanıyor |
| 7 | **Yapay Zeka** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş ("gerekliyse") | ML.NET ile **yerel, çevrimdışı** metin sınıflandırma: açıklamadan kategori ve öncelik tahmini (`FeaturizeText` + `SdcaMaximumEntropy`/`LbfgsMaximumEntropy`). Türkçe etiketli veri seti (`maintenance_requests_tr.csv`, ≥180 satır). Kullanıcı öneriyi kabul eder veya değiştirir (override); öneri ve güven değeri kaydedilir. Ücretli API / API anahtarı yok. | Uygulanıyor |
| 8 | **Raporlama** | Doğrulanamadı (PDF yok) — brief'te "doğrulanacak" olarak geçiyor | Ekranda rapor: kategori / öncelik / durum bazında sayılar (LINQ `GroupBy`), açık yüksek öncelikli talepler listesi, Dashboard özeti. Dışa aktarma: CSV. **PDF / Excel çıktısı yok** (format hocadan teyit edilmeli). | Planlandı |
| 9 | **Katmanlı mimari** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş ("basit katmanlı mimari") | Domain, Application, Infrastructure, AI, Desktop, DemoConsole projeleri; bağımlılık kuralları `docs/ARCHITECTURE.md`'de. UI'da veritabanı sorgusu ve iş kuralı yok. | Uygulanıyor |
| 10 | **Test** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (otomatik test) | xUnit 2.9.3: `Domain.Tests`, `Application.Tests` (el yazımı sahte nesneler/fakes), `Infrastructure.Tests` (gerçek SQLite in-memory), `AI.Tests`. WinForms arayüz testi yok. | Uygulanıyor |
| 11 | **GitHub** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | Yerel git deposu, özellik dalı (`feat/apartment-management-oop-mvp`), `.gitignore`. **Uzak depoya (remote) gönderim yapılmadı** — öğrencinin kendi hesabıyla yapması gerekir. | Uygulanıyor — push DOĞRULANMADI |
| 12 | **Dokümantasyon** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | `README.md`, `docs/ARCHITECTURE.md`, `docs/REQUIREMENTS_COMPLIANCE.md` (bu belge), Türkçe OOP açıklama belgesi, AI belgesi, UI devir notları. | Uygulanıyor |
| 13 | **Sunum** | Doğrulanamadı (PDF yok) — brief'te belirtilmiş | Sunum dosyası bu kapsamda hazırlanmadı. Kodun sınıf/dosya eşlemesi ve mimari diyagramlar sunum için malzeme olarak kullanılabilir. Süre/format bilinmiyor. | Planlandı — format DOĞRULANMADI |
| 14 | **Linux'ta doğrulama** (DemoConsole) | Doğrulanamadı (PDF yok) — mühendislik kararı | `src/ApartmentManagement.DemoConsole`: `init`, `dashboard`, `classify "<metin>"`, `train`, `demo` komutları; WinForms çalışmayan ortamda iş mantığını, veritabanını ve AI'yi gösterir. Bkz. ADR-008. | Uygulanıyor |
| 15 | **Hata yönetimi** (exception handling) | Doğrulanamadı (PDF yok) — brief'te belirtilmiş (OOP kontrol listesi) | `DomainException` hiyerarşisi; arayüz Türkçe güvenli mesaj gösterir, beklenmeyen hatalar genel mesaj + log. | Uygulanıyor |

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
