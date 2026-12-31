# Kurulum Belgesi (Installation)

**Son güncelleme:** 2026-12-19

Linux adımları bu tarihte doğrulandı (Fedora tabanlı sistem, .NET SDK 10.0.405, kullanıcı kurulumu).
Windows adımları 30.12.2026 tarihinde denetlendi fakat çalışma doğrulanamadı: .NET 10 SDK ve DevExpress kurulumu eksik. Adımlar Microsoft'un standart kurulum
yöntemine göre yazıldı.

---

## 1. Gereksinimler

| | Linux | Windows |
|---|---|---|
| .NET SDK | **10.0** (doğrulanan: 10.0.405) | **10.0** |
| IDE (isteğe bağlı) | VS Code + C# Dev Kit veya JetBrains Rider | **Visual Studio 2026 (18.0+)**, ".NET masaüstü geliştirme" iş yükü |
| Git | Evet | Evet |
| `sqlite3` (isteğe bağlı) | Veritabanını incelemek için | [DB Browser for SQLite](https://sqlitebrowser.org/) önerilir |
| Desktop çalıştırma | **Mümkün değil** (WinForms yalnızca Windows'ta çalışır) | Evet |

DemoConsole ve eski WinForms modu DevExpress gerektirmez; üniversite teslimi için gerçek DevExpress modu zorunludur. Ücretli AI API anahtarı gerekmez. NuGet paketlerinin ilk indirilmesi
için bir kez internet gerekir.

## 2. .NET 10 SDK kurulumu

### Linux (sudo gerekmeden, kullanıcı klasörüne)

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 10.0            # ~/.dotnet altına kurar
export PATH="$HOME/.dotnet:$PATH"             # kalıcı olması için ~/.bashrc dosyasına ekleyin
export DOTNET_CLI_TELEMETRY_OPTOUT=1          # isteğe bağlı: telemetriyi kapatır
dotnet --version                              # 10.0.x görünmeli
```

Dağıtımın paket yöneticisiyle de kurabilirsiniz (örn. `sudo dnf install dotnet-sdk-10.0`). Paket adı
dağıtıma göre değişebilir.

### Windows

- Visual Studio 2026 (18.0+) kurulumunda **".NET masaüstü geliştirme"**
  iş yükünü seçin. .NET 10 SDK bununla gelir.
- Yalnızca komut satırı için: <https://dotnet.microsoft.com/download/dotnet/10.0> adresinden SDK'yı kurun veya
  `winget install Microsoft.DotNet.SDK.10` komutunu çalıştırın.
- Kontrol: `dotnet --version`.

## 3. Projeyi indirme ve derleme

```bash
git clone <depo-adresi> ApartmentManagement
cd ApartmentManagement

dotnet tool restore      # yerel araç: dotnet-ef 10.0.16 (dotnet-tools.json)
dotnet restore
dotnet build             # beklenen: 0 Uyarı, 0 Hata
dotnet test              # beklenen: 379 test geçti
```

Ya da hepsi tek komutla:

```bash
./scripts/build-and-test.sh          # Linux (doğrulandı)
.\scripts\build-and-test.ps1         # Windows PowerShell (DOĞRULANMADI)
```

> Windows'ta betikler çalışmazsa önce şunu çalıştırın:
> `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`.

Desktop projesi (`net10.0-windows`) `EnableWindowsTargeting` sayesinde Linux'ta da **derlenir**. Bu yüzden
`dotnet build` çözümün tamamını Linux'ta hatasız derler.

## 4. İlk çalıştırma

### DemoConsole (Linux ve Windows)

```bash
dotnet run --project src/ApartmentManagement.DemoConsole -- init
```

Beklenen çıktı (boş bir veritabanında):

```text
Örnek veri         : eklendi (veritabanı boştu)
Kayıt sayıları     : 8 daire, 10 sakin, 12 talep
✔ Veritabanı kullanıma hazır.
```

Ardından: `dashboard`, `requests`, `classify "<metin>"`, `report`, `demo`, `help`. Hepsini sırayla
çalıştırmak için:

```bash
./scripts/run-demo.sh                                   # varsayılan veritabanı
./scripts/run-demo.sh --db ./demo/demo.db --models ./demo/models   # ayrı bir deneme klasörü (önerilir)
```

İlk `classify` veya `demo` çağrısında yapay zeka modeli eğitilir (birkaç saniye) ve kaydedilir.

### Desktop (yalnızca Windows, DOĞRULANMADI)

```powershell
dotnet run --project src/ApartmentManagement.Desktop
```

Veya Visual Studio'da `ApartmentManagement.sln` dosyasını açın, `ApartmentManagement.Desktop` projesine sağ
tıklayıp **"Başlangıç Projesi Olarak Ayarla"** seçin ve **F5**'e basın. Uygulama açılışta veritabanını oluşturur
ve örnek verileri ekler (`Program.InitializeDatabase`).

## 5. Ayarlar

`src/ApartmentManagement.DemoConsole/appsettings.json` ve `src/ApartmentManagement.Desktop/appsettings.json`
aynı anahtarları kullanır:

```json
{
  "ConnectionStrings": { "Default": "" },
  "Ai": { "ModelDirectory": "", "LowConfidenceThreshold": 0.5 }
}
```

- Boş bırakılan değerler için varsayılan konumlar kullanılır (bölüm 6).
- DemoConsole'da komut satırı ayarları geçersiz kılar: `--db <dosya>` ve `--models <klasör>`. Öncelik sırası:
  **komut satırı > appsettings.json > varsayılan**. Bu seçenekler komuttan önce veya sonra yazılabilir.
- Yukarıdaki içerik iki dosyanın depodaki gerçek hâlidir. Örneğin veritabanını başka bir yere almak için:
  `"Default": "Data Source=D:\\Yedek\\apartman.db;Foreign Keys=True"`. Bu değer olduğu gibi kullanılır,
  bu yüzden `Foreign Keys=True` kısmını yazmayı unutmayın.

## 6. Dosya konumları

| Dosya | Windows | Linux |
|---|---|---|
| Veritabanı | `%LOCALAPPDATA%\ApartmentManagement\apartment_management.db` | `~/.local/share/ApartmentManagement/apartment_management.db` (`$XDG_DATA_HOME` tanımlıysa onun altında) |
| ML modelleri | `%LOCALAPPDATA%\ApartmentManagement\MLModels\` | `~/.local/share/ApartmentManagement/MLModels/` |
| Desktop günlükleri | `%LOCALAPPDATA%\ApartmentManagement\logs\desktop-yyyyMMdd.log` | — |

Konum `Environment.SpecialFolder.LocalApplicationData` ile bulunur
(`src/ApartmentManagement.Infrastructure/Persistence/DatabasePaths.cs`). Veritabanının yanında geçici `-wal`
ve `-shm` dosyaları görülebilir (WAL kipi). Bunlar normaldir. Uygulama kapanınca genellikle kaybolur.

## 7. Yedekleme ve sıfırlama

**Yedek** (uygulama kapalıyken dosyayı kopyalamak yeterlidir):

```bash
cp ~/.local/share/ApartmentManagement/apartment_management.db ~/yedek-$(date +%F).db       # Linux
sqlite3 ~/.local/share/ApartmentManagement/apartment_management.db ".backup 'yedek.db'"   # uygulama açıkken bile güvenli
```

```powershell
Copy-Item "$env:LOCALAPPDATA\ApartmentManagement\apartment_management.db" "$HOME\Desktop\yedek.db"   # Windows
```

**Sıfırlama** (tüm kayıtları siler; bir sonraki açılışta örnek veriler yeniden eklenir):

```bash
./scripts/reset-database.sh                 # onay sorar (e/H); --yes ile sormadan siler
./scripts/reset-database.sh ./demo/demo.db  # belirli bir dosya
```

```powershell
.\scripts\reset-database.ps1                # Windows (DOĞRULANMADI); -Yes ile sormadan
.\scripts\reset-database.ps1 -DatabasePath .\demo\demo.db
```

Betik `.db`, `.db-wal` ve `.db-shm` dosyalarını siler. **ML modellerine dokunmaz.** Modeli sıfırlamak için
`MLModels` klasörünü elle silin. Ayrıntı: `docs/DATABASE.md`.

## 8. Sorun giderme

| Belirti | Neden | Çözüm |
|---|---|---|
| Linux'ta `dotnet run --project src/ApartmentManagement.Desktop` hata veriyor veya hiçbir şey açılmıyor | WinForms yalnızca Windows'ta çalışır. Linux'ta proje **derlenir ama çalışmaz**. | DemoConsole kullanın. Desktop'u Windows'ta (veya Windows sanal makinesinde) çalıştırın. |
| `dotnet: command not found` | SDK PATH'te değil | `export PATH="$HOME/.dotnet:$PATH"` satırını `~/.bashrc` dosyasına ekleyin |
| `Couldn't find a valid ICU package installed on the system` | Linux'ta `libicu` paketi eksik | Paketi kurun (örn. `sudo dnf install libicu` / `sudo apt install libicu-dev`). Ya da geçici olarak `export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`. Bu kipte Türkçe sıralama farklı olabilir. Yapay zeka testleri bu kipte de geçer. |
| `SQLite Error 5: 'database is locked'` | Veritabanı başka bir program tarafından açık (Desktop, DemoConsole veya DB Browser'da yazılmamış değişiklik) | Diğer programları kapatın veya DB Browser'da "Write Changes" / "Close Database" yapın. Gerekirse `-wal`/`-shm` dosyaları kalmışsa uygulamayı yeniden açın. |
| `reset-database` "dosya kullanımda" hatası veriyor (Windows) | Uygulama açık | Uygulamayı kapatıp tekrar deneyin |
| `ProjectReference ... net10.0` / SDK sürüm hatası | Eski .NET SDK (8 veya 9) | .NET 10 SDK kurun. `dotnet --list-sdks` ile kontrol edin. |
| `dotnet ef` bulunamadı | Yerel araç geri yüklenmedi | `dotnet tool restore` |
| Bir listeyi açınca "Geçerli bir telefon numarası giriniz" hatası | Veritabanına elle geçersiz telefon yazılmış (QA L10) | DB Browser ile numarayı 11 haneli biçime (`05551234567`) düzeltin |
| Yapay zeka önerisi ilk seferde gecikiyor | Model ilk kullanımda eğitiliyor | Normal. Sonraki çağrılar diskteki modeli kullanır. |
| Türkçe karakterler Excel'de bozuk | Dosya BOM'suz açılmış veya farklı ayırıcı | Uygulamanın ürettiği CSV UTF-8 BOM'lu ve `;` ayırıcılıdır. Excel'de doğrudan açın. Başka bir araçla kaydettiyseniz yeniden dışa aktarın. |
| Visual Studio tasarımcısı formu açmıyor | **DOĞRULANMADI**: tasarımcı hiç denenmedi | `docs/UI_HANDOFF.md` ve `docs/UI_TASKS.md`'deki adımları izleyin |

## 10. Windows teslimi için DevExpress doğrulaması (30.12.2026)

Bkz. [WINDOWS_ENVIRONMENT_AUDIT.md](WINDOWS_ENVIRONMENT_AUDIT.md). Kurulumlar kullanıcı tarafından
tamamlandıktan sonra yetkili DevExpress paket sürümünü belirleyin; resmi WinForms deneme/lisans
ve NuGet yapılandırması dışında yöntem kullanmayın.

    .\scripts\validate-windows-devexpress.ps1 -DevExpressVersion <kurulu-tam-surum> -LaunchIsolated

Otomatik başarılı derleme, 21 maddeli manuel testin yerine geçmez. Ayrı test veritabanında
[WINDOWS_MANUAL_TEST_REPORT.md](WINDOWS_MANUAL_TEST_REPORT.md) adımlarını uygulayın; gerçek
ekran görüntülerini yalnız çalıştırılan uygulamadan alın.