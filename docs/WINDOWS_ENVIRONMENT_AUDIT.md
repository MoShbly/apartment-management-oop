# Windows ortam denetimi

**Tarih:** 30.12.2026
**Denetlenen dal:** `feat/apartment-management-oop-mvp`
**Başlangıç HEAD:** `f0b9e1d` (12 mevcut commit; geçmiş değiştirilmedi).

## Sonuçlar

| Bileşen | Gerçek sonuç | Durum |
|---|---|---|
| PowerShell | Windows PowerShell 5.1.26100.10248 | Var |
| Git | 2.53.0.windows.2 | Var |
| Git Credential Manager | 2.7.3 | Var |
| GitHub CLI | `gh` komutu bulunamadı | Eksik |
| .NET SDK | Yalnız 9.0.101 | **Uyumsuz** |
| Windows Desktop runtime | 6.0.16, 8.0.11, 9.0.0 | .NET 10 eksik |
| Visual Studio | Community 2022, 17.12.3 (17.12.35527.113) | .NET 10 hedefi için uyumsuz |
| .NET masaüstü geliştirme iş yükü | `vswhere -requires Microsoft.VisualStudio.Workload.ManagedDesktop` doğru kurulum yolu döndürdü | Var (2022) |
| DevExpress | Program Files ve yerel NuGet önbelleğinde bulunamadı; DevExpress paket kaynağı listelenmedi | Kurulum/lisans gerekli |
| NuGet kaynakları | nuget.org ve Visual Studio Offline Packages | DevExpress kaynağı yok |
| WinGet | Komut bulunuyor ancak bu çalışma ortamından çalıştırılamıyor: “The file cannot be accessed by the system” | Kullanıcının müdahalesi gerekli |

`dotnet --info` sürümleri gösterdi ancak Windows Service Control Manager sorgusu için erişim reddedildi.
`dotnet restore` ve `dotnet build --no-incremental` çıkış kodu 1 ile sonuçlandı. Çalışma zamanı ve .NET 10 SDK
eksik olduğundan bu sonuçlar uygulama kodunda bir hata olduğunu kanıtlamaz. Önceki Linux ortamında kaydedilmiş
379 test sonucu yalnızca tarihsel bir sonuçtur; bu Windows denetiminde doğrulanmış değildir.

## Denetim komutları

```powershell
$PSVersionTable
dotnet --info
dotnet --list-sdks
git --version
git credential-manager --version
gh --version
git status --short
git branch --show-current
git remote -v
dotnet nuget list source
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -all -products '*' -format json
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -all -products '*' -requires Microsoft.VisualStudio.Workload.ManagedDesktop -property installationPath
winget --version
winget install --id GitHub.cli --exact --source winget --scope user --accept-source-agreements --accept-package-agreements --disable-interactivity
dotnet restore
dotnet build --no-incremental
dotnet test
```

## Tamamlama için gereken kurulum

Kullanıcı 30.12.2026 tarihinde resmi kurulumlara ve DevExpress deneme sürümüne onay verdi. Ancak yönetilen çalışma
ortamından WinGet çalıştırılamadı. Yetki kısıtlaması aşılmadı. Kurulumları kullanıcı Windows oturumunda tamamlamalıdır.

1. Visual Studio 2026 Community (18.0 veya daha yeni): https://visualstudio.microsoft.com/vs/community/
   Kurulumda **.NET desktop development** iş yükünü ve .NET 10 SDK bileşenini seçin.
2. SDK gerekirse ayrıca: https://dotnet.microsoft.com/download/dotnet/10.0
3. GitHub CLI: https://cli.github.com/ — kendi PowerShell oturumunuzda `winget install --id GitHub.cli --exact`.
4. DevExpress resmi deneme: https://www.devexpress.com/products/try — WinForms bileşenleri, .NET 10 destekleyen
   uyumlu sürüm. Lisans ve paket kaynağını resmi talimatlarla yapılandırın. Kimlik bilgilerini depoya yazmayın.
5. Yeni PowerShell açarak `dotnet --list-sdks`, `gh --version`, `dotnet nuget list source` ile tekrar doğrulayın.
6. Daha sonra gerçek DevExpress yapılandırmasıyla restore/build/test ve güvenli, ayrı test veritabanında manuel
   Windows testleri yapılmalıdır.

Kaynaklar:
- https://learn.microsoft.com/dotnet/core/porting/versioning-sdk-msbuild-vs (net10.0 hedefleme Visual Studio 18.0+)
- https://learn.microsoft.com/dotnet/core/install/windows
- https://docs.devexpress.com/WindowsForms/8092/prerequisites

Projenin hedef çatısı sessizce değiştirilmedi. Lisans atlatma veya kullanıcı bilgilerini kaydetme yapılmadı.

### Ek doğrulama

`dotnet test` bu ortamda tamamlanmadı (çıktı vermeden bekledi; sonlandırıldı). Test sayısı ve başarı oranı
yeniden doğrulanamadı. Ayrıca doğrudan Domain projesinin derleme yoklaması
(`dotnet build src/ApartmentManagement.Domain/ApartmentManagement.Domain.csproj --no-restore -v:minimal`)
**NETSDK1045** hatasıyla, 0 uyarı/1 hata ve çıkış kodu 1 ile sonuçlandı. SDK 9.0.101'in .NET 10.0'ı
hedefleyemediği böylece kesin olarak doğrulandı.

### Ek çalıştırma denemesi (30.12.2026)

Resmi dotnet-install.ps1 dosyası yönetici yetkisi gerektirmeyen yerel SDK kurulumu amacıyla
https://dot.net/v1/dotnet-install.ps1 adresinden istenmiştir. Ağ adı çözümlenemedi; SDK indirilemedi.
Mevcut eski Desktop derleme çıktısı geçici, ayrı klasöre kopyalanıp ayrı SQLite ve model yolları ile
başlatılmaya çalışıldı. .NET host, Microsoft.NETCore.App 10.0.0 (x64) eksik hatası verdi
(çıkış kodu -2147450730). Windows uygulaması başlamadı; gerçek veritabanına dokunulmadı.
Bu deneme güncel DevExpress kaynak kodunun başarıyla derlendiği anlamına gelmez.

### Kurulum sonrası yeniden denetim (30.12.2026)

Kullanıcı .NET SDK 10.0.405 kurdu; Microsoft.NETCore.App, Microsoft.WindowsDesktop.App ve
Microsoft.AspNetCore.App 10.0.16 mevcut. Geçici/yazılabilir DOTNET_CLI_HOME ile tek iş parçacıklı
Domain restore ve build başarıyla tamamlandı (0 uyarı, 0 hata). Çözüm restore, nuget.org erişim hatası
NU1801 ve eksik paket hataları NU1101/NU1102 nedeniyle başarısız oldu. Eski derlenmiş DemoConsole
ayrı SQLite/model klasöründe 11 adımlı senaryoyu tamamladı (çıkış 0).
Önceden derlenen dört test projesi DLL'leri VSTest ile Windows'ta çalıştırıldı: 119 + 87 + 81 + 92 =
379 geçti, 0 başarısız, 0 atlanan. Bu, güncel çözümün tam derleme ve test sonucu değildir.
Eski Windows Forms DLL'i ayrı veritabanıyla çalıştırıldı, bir işlem oluştu ve çıkış 0 gözlendi;
GUI görünümü doğrulanamadı. Güncel DevExpress paketleri/lisansı hâlâ yok.


## Güncel doğrulama ve arayüz tasarımı - 30.12.2026 (son durum)

- .NET SDK 10.0.405, Windows Desktop Runtime 10.0.16 ve GitHub CLI 2.108.0 kurulu.
- Tam güncel çözüm restore işlemi ağ/DNS erişim engeli nedeniyle NU1801/NU1101/NU1102 ile tamamlanmadı. Domain kaynak derlemesi 0 hata, 0 uyarı.
- Önceki derlenmiş test DLL'lerinin Windows çalıştırması: Domain 119, Application 87, Infrastructure 81, AI 92; toplam 379/379. Önceki DemoConsole 11 adımlı uçtan uca akışı tamamlandı; bunlar yeni tam çözüm testi değildir.
- Tasarım: lacivert/turkuaz tema, navigasyon, tipografi, kartlar, tablolar, grafikler ve düzenleme pencereleri güncellendi. Her iki koşulda 37 kaynak dosyası sözdizimi incelemesi 0 hata.
- Standart WinForms önizleme kaynakları önceki backend ve bağımlılık DLL'leriyle bağımsız olarak derlendi (0 hata, 0 uyarı); ayrı SQLite veritabanı ve günlük klasörüyle başlatıldı, 8 daire, 11 kişi, 12 talep ve 1 migration kaydı doğrulandı. Görsel veya etkileşimli GUI testi yapılmadı; DevExpress modu semantik olarak derlenmedi.
- Öğrenci hesabı MoShbly kullanıcı tarafından teyit edildi. GitHub API erişimi doğrulanamadı; kullanıcı nihai doğrulama tamamlanmadan push yapılmamasını istedi. Remote veya push oluşturulmadı.
- 12 slayt Türkçe sunum ve konuşma metni hazırlandı. Sunumdaki arayüz temsili bir şemadır, gerçek ekran görüntüsü değildir.


## 31.12.2026 yeniden ortam kontrolü

- vswhere: Visual Studio Community 2022, 17.12.35527.113; tamamlanmış ve başlatılabilir. Visual Studio 2026 doğrulanmadı.
- .NET SDK 9.0.101 ve 10.0.405 kurulu; WindowsDesktop.App 10.0.16 kurulu.
- Kullanıcının varsayılan NuGet paket klasöründe DevExpress ile başlayan paket dizini yok. Lisanslı sürüm kurulumu gerekir.
- validate-windows-devexpress.ps1 izole log klasörü ve süreç başlangıç denetimiyle güncellendi; PowerShell parser 0 hata. Gerçek lisanslı çalıştırma henüz yapılmadı.

## 31.12.2026 — Güncel durum (önceki denetimlerin yerine geçer)
- .NET SDK 10.0.405 ve WindowsDesktop Runtime 10.0.16 kurulu; Visual Studio 2022 mevcut, 2026 ve yetkili DevExpress kurulumu bekliyor.
- Standart WinForms yapılandırmasında güncel 10 proje restore/build başarılı, 0 hata ve 0 uyarı.
- Dört güncel test projesi VSTest ile çalıştırıldı: 119 + 87 + 81 + 92 = 379/379 başarılı, 0 başarısız, 0 atlanan.
- Güncel DemoConsole, izole SQLite ve model dosyalarıyla 11 adımlı gösterimi tamamladı; AI tahmini ve 12 kayıtlık CSV dışa aktarma başarılı.
- Lisanslı DevExpress modu ve etkileşimli GUI henüz doğrulanmadı; gerçek ekran görüntüleri bekliyor.
- Özel geliştirme sürümü https://github.com/MoShbly/apartment-management-oop adresine yüklendi. GitHub API üzerinden MoShbly sahipliği ve PRIVATE görünürlük, Git ile uzak ve yerel commit SHA eşitliği doğrulandı. İlk 12 commit korundu; öğretim elemanı erişim daveti bekliyor.
