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
