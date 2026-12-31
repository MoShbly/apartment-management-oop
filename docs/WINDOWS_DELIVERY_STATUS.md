# Teslim gereksinimleri — Windows devam çalışması

**Tarih:** 30.12.2026 — **Durum: koşullu; teslim için henüz hazır değil.**

| Gereksinim | Güncel durum / kanıt |
|---|---|
| Mevcut kod ve commit geçmişi korunması | 12 commit, HEAD f0b9e1d, mevcut dal feat/apartment-management-oop-mvp; Domain/Application/Infrastructure/AI ve testlerde değişiklik yapılmadı. |
| Windows ortam denetimi | WINDOWS_ENVIRONMENT_AUDIT.md. |
| Visual Studio ve .NET 10 | Eski VS ve SDK 9 bulundu. NETSDK1045, kurulum bekleniyor. |
| DevExpress | Desktop içinde gerçek kontrol kullanan koşullu kaynak entegrasyonu hazır; resmi paket/deneme lisansı kurulumu ve çalıştırma doğrulaması eksik. Standart fallback teslim şartını karşılamaz. |
| Dashboard | Mevcut gerçek DashboardService ve IReportService çağrıları; ChartControl kategoriler ve durumlar. Runtime testi bekliyor. |
| Daire/sakin/talep CRUD | Mevcut Application sözleşmeleri ve DTO bağlamaları korunmuş; kaynak düzeyinde GridControl/GridView, düzenleme formu ve seçimler güncellendi. Runtime testi bekliyor. |
| AI ve raporlar | Mevcut ML.NET sınıflandırma çağrıları, manuel karar, raporlar, CSV korunmuş; runtime testi bekliyor. XtraReports ve DXErrorProvider eklenmedi. |
| Navigasyon | DevExpress modunda AccordionControl; altı mevcut ekran için view factory yapısı korunuyor. Runtime testi bekliyor. |
| Syntax QA | Bağımsız Roslyn sözdizimi analizi her iki derleme koşulunda 34 Desktop kaynak dosyası, 0 sözdizimi hatası; semantik derleme yerine geçmez. |
| Restore/build/test | Restore ve build başarısız (SDK eksik); dotnet test tamamlanmadı. 379/379 önceki Linux sonucu tarihsel. |
| Manuel Windows testleri | WINDOWS_MANUAL_TEST_REPORT.md: 21 senaryo çalıştırılmadı. |
| GitHub | CLI kurulu değil, remote yok; hesap/öğrenci sahipliği teyit edilmeli. GITHUB_SETUP_AND_SUBMISSION.md. |
| Güvenlik | .gitignore genişletildi; ilk redakte sezgisel taramada güçlü kimlik bilgisi eşleşmesi yok. Son kaynak/rapor taramasında 220 yol (DOCX XML ve 11 PDF sayfasının çözümlenen metni dahil), 0 güçlü kimlik bilgisi eşleşmesi; bu sezgisel denetim kesin garanti değildir. GitHub gönderiminden önce sahiplik teyidi ve yeni değişikliklerin taraması gerekir. |
| Teslim hazırlığı | Rapor, diyagramlar, sunum planı ve soru-cevap taslağı report/ altında; kişisel bilgiler gerçek öğrenci tarafından doldurulmalı. |
| Gerçek ekran görüntüleri | Uygulama çalışmamış olduğundan yok; oluşturulmadı. |

## Sonraki adım

Kurulumları tamamlayın, DevExpress'in tam sürümünü belirleyin ve `scripts/validate-windows-devexpress.ps1`
ile lisanslı modu derleyip test edin. Gerçek Windows uygulamasını geçici test veritabanında doğrulayın,
ekran görüntülerini oluşturup projeye ekleyin. Hesap sahipliği ve katkı bilgileri doğrulandıktan ve
kullanıcı açıkça onay verdikten sonra özel GitHub deposu oluşturulabilir. Son rapor gerçek sonuçlarla güncellenmelidir.

Önceden değişmiş üç .sh dosyasının executable bit durumuna müdahale edilmedi. Commit oluşturulmadı veya değiştirilmedi.


## Güncel doğrulama ve arayüz tasarımı - 30.12.2026 (son durum)

- .NET SDK 10.0.405, Windows Desktop Runtime 10.0.16 ve GitHub CLI 2.108.0 kurulu.
- Tam güncel çözüm restore işlemi ağ/DNS erişim engeli nedeniyle NU1801/NU1101/NU1102 ile tamamlanmadı. Domain kaynak derlemesi 0 hata, 0 uyarı.
- Önceki derlenmiş test DLL'lerinin Windows çalıştırması: Domain 119, Application 87, Infrastructure 81, AI 92; toplam 379/379. Önceki DemoConsole 11 adımlı uçtan uca akışı tamamlandı; bunlar yeni tam çözüm testi değildir.
- Tasarım: lacivert/turkuaz tema, navigasyon, tipografi, kartlar, tablolar, grafikler ve düzenleme pencereleri güncellendi. Her iki koşulda 37 kaynak dosyası sözdizimi incelemesi 0 hata.
- Standart WinForms önizleme kaynakları önceki backend ve bağımlılık DLL'leriyle bağımsız olarak derlendi (0 hata, 0 uyarı); ayrı SQLite veritabanı ve günlük klasörüyle başlatıldı, 8 daire, 11 kişi, 12 talep ve 1 migration kaydı doğrulandı. Görsel veya etkileşimli GUI testi yapılmadı; DevExpress modu semantik olarak derlenmedi.
- Öğrenci hesabı MoShbly kullanıcı tarafından teyit edildi. GitHub API erişimi doğrulanamadı; kullanıcı nihai doğrulama tamamlanmadan push yapılmamasını istedi. Remote veya push oluşturulmadı.
- 12 slayt Türkçe sunum ve konuşma metni hazırlandı. Sunumdaki arayüz temsili bir şemadır, gerçek ekran görüntüsü değildir.

## 31.12.2026 — Güncel durum (önceki denetimlerin yerine geçer)
- .NET SDK 10.0.405 ve WindowsDesktop Runtime 10.0.16 kurulu; Visual Studio 2022 mevcut, 2026 ve yetkili DevExpress kurulumu bekliyor.
- Standart WinForms yapılandırmasında güncel 10 proje restore/build başarılı, 0 hata ve 0 uyarı.
- Dört güncel test projesi VSTest ile çalıştırıldı: 119 + 87 + 81 + 92 = 379/379 başarılı, 0 başarısız, 0 atlanan.
- Güncel DemoConsole, izole SQLite ve model dosyalarıyla 11 adımlı gösterimi tamamladı; AI tahmini ve 12 kayıtlık CSV dışa aktarma başarılı.
- Lisanslı DevExpress modu ve etkileşimli GUI henüz doğrulanmadı; gerçek ekran görüntüleri bekliyor.
- Özel geliştirme sürümü https://github.com/MoShbly/apartment-management-oop adresine yüklendi. GitHub API üzerinden MoShbly sahipliği ve PRIVATE görünürlük, Git ile uzak ve yerel commit SHA eşitliği doğrulandı. İlk 12 commit korundu; öğretim elemanı erişim daveti bekliyor.
