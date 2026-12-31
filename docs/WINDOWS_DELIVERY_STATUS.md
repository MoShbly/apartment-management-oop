# Windows teslim durumu

**31.12.2026 — standart WinForms sürümü çalışır; zorunlu DevExpress doğrulaması koşullu.**

| Gereksinim | Kanıt |
|---|---|
| .NET 10 Windows | SDK 10.0.405, Windows Desktop Runtime 10.0.16 kurulu. |
| Visual Studio 2026 | Kurulum/doğrulama bekliyor. |
| Standart çözüm | Güncel 10 proje restore/build: 0 hata ve 0 uyarı. |
| Testler | 119 Domain + 87 Application + 81 Infrastructure + 92 AI = 379/379 başarılı; 0 başarısız, 0 atlanan. |
| DemoConsole | İzole SQLite ve model dosyalarıyla 11 adım, gerçek AI tahmini ve 12 kayıt CSV başarılı. |
| DevExpress | Resmi 26.2.3 NuGet restore başarılı; 39 kaynak, 291 referans, 0 semantik hata. Lisanslı build/runtime bekliyor; standart önizleme zorunlu şartı karşılamaz. |
| GUI | İzole standart WinForms uygulaması açıldı. Dashboard, daire ekleme/düzenleme/arama, sakin ve talep listeleme, AI tahmini, rapor ve rehber gözlendi; ayrıntı WINDOWS_MANUAL_TEST_REPORT.md. |
| Ekran görüntüleri | Yedi gerçek JPEG ve rapor Ek A; yalnız standart WinForms. |
| GitHub | [MoShbly/apartment-management-oop](https://github.com/MoShbly/apartment-management-oop) özel geliştirme deposu doğrulandı, ilk 12 commit korundu. Son belge güncellemelerinin push doğrulaması ve öğretim elemanı erişimi ayrıca gereklidir. |
| Rapor | Muhammed Elşibli, 220541609; Türkçe PDF ve DOCX, 18 sayfa. Öğretim elemanı adı öğrenci tarafından doldurulacak. |
| Sunum | Türkçe akademik sunum ve konuşma metni; yalnız doğrulanmış sonuçlar sunulmalı. |

## Açılış

Visual Studio 2026'da ApartmentManagement.sln açılır, ApartmentManagement.Desktop başlangıç projesi seçilir. Zorunlu DevExpress modu için resmi deneme/lisans kurulmalıdır. Resmi paket sürümü 26.2.3; NuGet geri yükleme ve lisanslı doğrulama için scripts/validate-windows-devexpress.ps1 kullanılır. Standart önizleme yalnız geçici geliştirme/demonstrasyon içindir.

## 31.12.2026 — Resmi DevExpress deneme sürümü (güncel)

- DevExpress 26.2.3 resmi deneme kurulumu ve lisans doğrulandı. Arayüzde deneme bitişi 30.01.2027 gösterildi. Lisans dosyası ve DevExpress binary dosyaları depoya eklenmez.
- Güncel çözümün 10 projesi restore/build başarılı: 0 hata, 1 beklenen DX1000 deneme uyarısı (lisans yok hatası DX1001 görülmedi). `System.IO` için üç masaüstü kaynak dosyasında açık using eklendi.
- Dört güncel test projesi: Domain 119, Application 87, Infrastructure 81, AI 92; 379/379 başarılı, 0 başarısız, 0 atlanan.
- İzole SQLite ile gerçek DevExpress ana ekranı, 8 başlangıç dairesi, 10 sakin, 12 talep ve 7 açık talep görüldü. DX-DEMO-01 dairesi eklenerek 9 kayıt doğrulandı. Sakinler (10), talepler (12) ve rehber (10 sakin + 1 yönetici) listelendi.
- Mevcut asansör talebinde AI ile Öner: Asansör %100 ve Yüksek %90 (ekranda yuvarlanmış tahmin güveni). Düzenleme kaydedilmeden kapatıldı. Yeni talep kaydı oluşturma testi tamamlanmadı.
- Rapor ekranı: 12 talep, 4 AI önerisi, 1 değiştirilen öneri, %75 kategori kabulü ve 4 açık/yüksek öncelik. GUI CSV Dışa Aktar başarıyla tamamlandı; dosya UTF-8 BOM, noktalı virgül ayırıcı, 13 sütun ve 12 veri satırı içeriyor. Veritabanında 9 daire ve 12 talep doğrulandı.
- `report/screenshots/08-devexpress-trial.jpg` ile `15-devexpress-contacts.jpg` arasındaki sekiz gerçek DevExpress ekranı, önceki 7 standart WinForms kanıtından ayrıdır. Raporun Ek A bölümünde yer alır.
- Sakin/talep CRUD işlemlerinin bütünü, silme ve durum geçişleri GUI üzerinde ayrıca doğrulanmış değildir. Visual Studio 2026 henüz kurulu değil (Visual Studio 2022 17.12 mevcut); derleme .NET 10 SDK ile tamamlandı. Öğretim elemanına özel GitHub deposu erişimi sağlanmalıdır.

