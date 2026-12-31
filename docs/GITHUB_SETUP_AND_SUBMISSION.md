# GitHub kurulum ve teslim rehberi

Denetim tarihi: 30.12.2026

Bu belge yerel Git denetiminin doğrulanmış sonuçlarını ve yalnızca gerekli onaylardan sonra uygulanacak teslim adımlarını içerir. Henüz GitHub deposu oluşturulmamış ve hiçbir dosya GitHub'a gönderilmemiştir.

## 1. Mevcut durum

| Kontrol | Sonuç |
| --- | --- |
| Git for Windows | 2.53.0.windows.2 |
| Git Credential Manager | 2.7.3 |
| GitHub CLI (`gh`) | PATH üzerinde bulunamadı; kurulması gerekiyor |
| WinGet | Komut mevcut; sürüm sorgusu ve GitHub CLI kurulum denemesi işletim sistemi tarafından engellendi |
| Dal | `feat/apartment-management-oop-mvp` |
| İlk denetimdeki HEAD | `f0b9e1d` |
| İlk denetimdeki commit sayısı | 12 |
| Uzak depo | `git remote -v` boş |
| Hedef depo adı | `apartment-management-oop` |
| Hedef görünürlük | Özel (private); öğrenci onayı bekleniyor |
| Doğrulanmış GitHub sahibi | Henüz doğrulanmadı |
| GitHub bağlantısı | Henüz mevcut değil |
| Push / öğretim elemanı erişimi | Yapılmadı |

İlk denetimde `scripts/build-and-test.sh`, `scripts/reset-database.sh` ve `scripts/run-demo.sh` dosyalarında yalnızca Git yürütülebilirlik biti değişiklikleri görülmüştür (100755 → 100644, satır değişikliği yok). Bu önceden var olan değişiklikler korunmuştur. GitHub tesliminden önce bu farklar gözden geçirilmelidir. Mevcut README yerel depoda bulunmaktadır; uzaktan erişimi henüz doğrulanmamıştır.

### Commit geçmişi ve sahiplik

| Commit | İçerik |
| --- | --- |
| `0abde48` | Katmanlı .NET 10 çözüm iskeleti |
| `c5a0bc8` | Domain varlıkları, değer nesneleri, istisnalar ve arayüzler |
| `1feec00` | WinForms isim alanı düzeltmesi |
| `fd063da` | Uygulama servisleri, DTO, doğrulama ve DI |
| `1a1141c` | EF Core ve SQLite, migration ve örnek veriler |
| `86c4b65` | ML.NET sınıflandırması ve Türkçe veri seti |
| `30129a8` | Mimari, OOP ve veritabanı belgeleri |
| `569ecde` | Domain, Application, Infrastructure ve AI kalite düzeltmeleri |
| `9e9ccc0` | WinForms ve Linux DemoConsole |
| `5398e8c` | README, kurulum/test/demonstrasyon belgeleri ve betikler |
| `bd50074` | İkinci gereksinim denetimi ve arayüz handoff |
| `f0b9e1d` | Öğretim elemanının gereksinimlerine karşı son denetim |

Mevcut 12 commitin tamamında Claude eş-yazar (co-author) kaydı yer almaktadır. Geçmiş yeniden yazılmamış, yazar bilgileri ve tarihler değiştirilmemiştir. Tarihsel commitlerin yazar adı ile bu makinedeki geçerli Git yazar adı farklıdır; bunlar GitHub oturumu veya proje sahipliği kanıtı değildir. Öğrenci, gerçek katkı sahiplerini ve teslim hesabını doğrulamalıdır. Bu makinedeki Git e-posta ayarı ve eski commitlerin yazar e-postaları GitHub noreply biçiminde değildir; mahremiyet sebebiyle adresler burada yer almaz. Gelecekteki commitler için gerçek katkı sahibinin GitHub hesabındaki noreply adresinin kullanılması önerilir; eski geçmiş ayrı açık yetki olmadan değiştirilmemelidir.

## 2. Güvenlik denetimi

İlk denetim anında 210 izlenen/yoksayılmayan çalışma dosyası ve bütün mevcut Git referanslarının işaret ettiği tarihte 249 benzersiz blob incelendi. Yaygın GitHub, AWS, Slack, Google, OpenAI anahtar biçimleri; özel anahtar blokları; JWT; URL içine gömülü parola; DevExpress özel besleme anahtarı; açık parola/anahtar atamaları; yerel veritabanı, lisans ve ortam dosyası isimleri arandı. Belirtilen örüntülerde somut eşleşme veya şüpheli dosya adı saptanmadı. İncelenen dosyalarda ikili içerik bulunmadı. Genel anahtar kelime aramaları yapılandırma/belge ve veri bağlantısı kodlarını işaretledi; uygulama ve konsol yapılandırmalarında `ConnectionStrings:Default` alanı varsayılan bağlantı seçimi için kullanılır ve parola içeren bağlantı parametresi görülmedi.

Son kaynak ve rapor dosyaları oluşturulduktan sonraki yeniden denetimde 220 izlenen/yoksayılmayan dosya incelendi. DOCX içindeki XML ve PDF dosyasının 11 sayfasındaki sıkıştırılmış UTF-16BE metin akışları çözümlendi; hiçbir dosya adı veya güçlü kimlik bilgisi örüntüsü eşleşmedi. PDF içindeki ikili font akışları yorumlanmadı. Bu sonucun tam kapsamlı sır taraması olmadığı unutulmamalıdır.

Bu sonuç **örüntü temelli sınırlı bir denetimdir**, tüm olası gizli bilgiler için mutlak kanıt değildir. Kurulumdan sonra eklenen dosyalar ve son değişikliklerin tamamı push öncesinde yeniden taranmalıdır. DevExpress lisans ve özel paket kaynağı kimlik bilgileri hiçbir durumda depoya eklenmemelidir. `.gitignore` ek SQLite uzantıları/yan dosyaları, özel dotenv dosyaları, NuGet yerel yapılandırması, lisans ve anahtar dosyaları için güçlendirilmiştir. NuGet yapılandırması gerekiyorsa kimlik bilgileri yalnızca kullanıcıya özel güvenli yapılandırma içinde kalmalıdır. Örnek dotenv dosyalarına gerçek sır yazılmamalıdır.

Denetim komutları: `git status --short --branch`, `git log --oneline --decorate -15`, `git branch -avv`, `git remote -v`, `git rev-list --count HEAD`, `git config --get user.name`, `git config --get user.email` (e-posta yalnızca biçim açısından denetlendi), `git ls-files`, `git rev-list --objects --all`, `git cat-file`, `git credential-manager --version`, `git --version`, `Get-Command gh`.

## 3. Windows'ta GitHub CLI ve oturum

Öğrenci resmî kurulum yöntemini onayladı. Ancak otomasyon ortamında hem `winget --version` hem de GitHub CLI kurulum denemesi `The file cannot be accessed by the system` hatasıyla işletim sistemi sınırında engellendi. Kurulum gerçekleşmedi; GitHub CLI ve hesap doğrulaması hâlâ bekliyor. Bu nedenle kullanıcı kendi Windows PowerShell oturumunda resmî yöntemi uygulamalıdır:

```powershell
winget install --id GitHub.cli --source winget
```

Kurulum yükseltilmiş yetki isterse işletim sistemi onayı kullanıcı tarafından verilmelidir. Yeni PowerShell oturumu açtıktan sonra:

```powershell
gh --version
gh auth status
```

Oturum yoksa hesap sahibi aşağıdaki tarayıcı tabanlı akışı kendisi tamamlar:

```powershell
gh auth login --hostname github.com --git-protocol https --web
gh api user --jq .login
gh auth status
```

Parola, iki faktörlü kod, kurtarma kodu veya kişisel erişim anahtarı paylaşılmamalıdır. `--show-token` veya `--insecure-storage` kullanılmamalı, kimlik bilgileri kaynak dosyalara yazılmamalıdır. Güvenli sistem kimlik bilgisi deposu kullanılmalıdır. Çıktıdaki kullanıcı adı teslimi yapan gerçek öğrenciye ait değilse devam edilmez.

## 4. Uzak deponun oluşturulması ve push (henüz uygulanmadı)

Ön koşullar:

- [ ] GitHub CLI kurulmuş ve hesap sahibinin oturumu doğrulanmış.
- [ ] Depo sahibi ve mevcut 12 commitin gerçek katkı sahipleri doğrulanmış.
- [ ] Güncel build ve testler başarılı; son güvenlik denetimi tamamlanmış.
- [ ] Son değişiklikler incelenmiş ve gerçek katkı bilgileriyle commitlenmiş.
- [ ] Öğrenci hesap adı, hedef depo adı, görünürlük, dal, commit sayısı ve mevcut remote durumu hakkında bilgilendirilmiş; açık oluşturma/push onayı alınmış.

Ön koşullar karşılandıktan sonra yalnızca doğrulanmış proje kökünde ve uzak depo yoksa çalıştırılacak komutlar:

```powershell
git status
git branch --show-current
git rev-list --count HEAD
git remote -v
gh repo create apartment-management-oop --private --source=. --remote=origin
git push -u origin HEAD
```

Var olan bir remote tespit edilirse sahiplik ve hedef URL doğrulanmadan değiştirilmez. Yeni geçmiş oluşturulmaz, force-push yapılmaz. Son doğrulama:

```powershell
gh repo view --json owner,name,visibility,url,defaultBranchRef
git status
git remote -v
git ls-remote origin HEAD
git ls-remote --heads origin feat/apartment-management-oop-mvp
gh repo view --web
```

Uzak dalın commit SHA değeri yerel `git rev-parse HEAD` değeriyle karşılaştırılır. GitHub arayüzünde README, doğru görünürlük ve sahip kontrol edilir. Hedef dalın gönderildiği ve 12 özgün commitin korunduğu kanıtlanır. Doğrulama sonrası rapora bu komutların gerçek sonuçları ve gerçek depo URL'si eklenir.

## 5. Özel depoya öğretim elemanı erişimi

Öğretim elemanının gerçek GitHub kullanıcı adını kendisinden öğrenin. Depo sayfasında **Settings → Collaborators → Add people** yolunu kullanarak bu hesabı davet edin. Erişim, davet kabul edildikten sonra doğrulanır. Öğretim elemanının kullanıcı adı henüz bilinmediği için bu işlemler yapılmamıştır. Davetten önce deponun gerçekten doğru öğrenciye ait olduğunu doğrulayın.

## 6. Clone, Pull ve Push

Aşağıdaki komutlar depo oluşturulduktan sonra geçerli olacak örneklerdir; doğrulanmış depo URL'si kullanılmalıdır.

```powershell
# Giriş yapılmış ve erişim yetkisi olan kullanıcı için; <OWNER> yerine gerçek sahip.
gh repo clone "<OWNER>/apartment-management-oop"
Set-Location apartment-management-oop
git switch feat/apartment-management-oop-mvp
git pull --ff-only
```

Güncelleme yapmadan önce `git status` ile durumu inceleyin. Yalnızca amaçlanan dosyaları gözden geçirip ekleyin ve gerçek katkı bilgilerini kullanın. Hazır ve doğrulanmış commitlerin gönderimi:

```powershell
git status
git push
```

## 7. Resmî kaynaklar

- GitHub CLI Windows kurulumu: https://github.com/cli/cli/blob/trunk/docs/install_windows.md
- GitHub giriş komutları: https://cli.github.com/manual/gh_auth_login
- GitHub depo oluşturma: https://cli.github.com/manual/gh_repo_create
- GitHub depo doğrulama: https://cli.github.com/manual/gh_repo_view
- GitHub e-posta mahremiyeti: https://docs.github.com/en/account-and-profile/concepts/email-addresses
- Özel depoya kullanıcı daveti: https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/repository-access-and-collaboration/inviting-collaborators-to-a-personal-repository

### 30.12.2026 — Kullanıcı onayı ve güncel bağlantı durumu

GitHub CLI 2.108.0 kuruldu. Yerel auth durumu MoShbly hesabını gösterdi; kullanıcı bu hesabın
projeyi teslim edecek öğrenciye ait olduğunu açıkça doğruladı. Ancak bu ortamda api.github.com DNS erişimi
başarısız olduğundan `gh api user --jq .login` ile canlı hesap doğrulaması yapılamadı.
Kullanıcı, projeyi şimdi geliştirme sürümü olarak göndermek yerine DevExpress dahil nihai doğrulama
tamamlanana kadar beklemeyi seçti. Hiçbir uzak depo oluşturulmadı, push yapılmadı.

### 31.12.2026 — Güncel yayın onayı (önceki bekleme kararının yerine geçer)
Öğrenci sahibi MoShbly olarak teyit edildi; kullanıcı **özel geliştirme sürümünün şimdi yüklenmesini** onayladı. Tam çözümün standart WinForms restore/build ve güncel 379 otomatik testi başarılıdır. Lisanslı DevExpress ve gerçek GUI testi bekliyor; nihai teslim değildir. GitHub API şu anda HTTP 401 döndürüyor. Öğrenci kendi hesabıyla yeniden giriş yaptıktan sonra:
```powershell
& 'C:\Program Files\GitHub CLI\gh.exe' auth login --hostname github.com --git-protocol https --web
Set-Location 'D:\proje\ApartmentManagement\repository'
.\scripts\publish-private-github.ps1 -PublishDevelopmentSnapshot
```
Betiğin sahiplik, PRIVATE görünürlük, mevcut dal ve commit SHA kontrolleri başarıyla tamamlanmadan push doğrulanmış sayılmaz.
