# QA, Güvenlik ve Test Raporu (Agent 7)

**Tarih:** 2026-12-19 · **Dal:** `feat/apartment-management-oop-mvp` · **Kapsam:** `src/ApartmentManagement.{Domain,Application,Infrastructure,AI}`, bunların testleri ve depo yapılandırma dosyaları.
Desktop ve DemoConsole bu incelemenin **kapsamı dışında** kaldı (o sırada başka bir ajan üzerinde çalışıyordu).
Kaynak kodda hiçbir değişiklik yapılmadı. Doğrulama, depo kopyası üzerinde (`/tmp/.../scratchpad/qa/repo`) çalıştırılan geçici bir entegrasyon test projesiyle yapıldı.

## 1. Test sonuçları (gerçek çıktılar)

| Proje | Geçen | Kalan | Toplam |
|---|---|---|---|
| Domain.Tests | 119 | 0 | 119 |
| Application.Tests | 84 | 0 | 84 |
| Infrastructure.Tests | 80 | 0 | 80 |
| AI.Tests | 90 | 0 | 90 |
| **Toplam** | **373** | **0** | **373** |

- Testler `tr_TR.UTF-8`, `en_US.UTF-8` ve `C.UTF-8` yerel ayarlarında çalıştırıldı ve hepsi geçti.
- `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` ile çalıştırıldığında **AI.Tests'te 2 test başarısız oluyor** (bkz. M2).
- Geçici entegrasyon testleri gerçek servisleri ve migration ile oluşturulmuş SQLite veritabanını birlikte çalıştırdı. 6 testin 6'sı da geçti ve şunları doğruladı:
  - Son sakin başka daireye taşındığında eski daire Boş, yeni daire Dolu oluyor.
  - Son sakin silinince daire Boş oluyor; dairede başka sakin kalıyorsa Dolu kalıyor.
  - UnitOfWork, UNIQUE ihlalinden sonra bellekteki varlığı geri alıyor ve bağlam yeniden kullanılabiliyor.
  - CSV'de formül önleme ve tırnak/virgül/satır sonu kaçışı çalışıyor.
  - Seeder hatası M1 gerçekten oluşuyor.

## 2. Derleme uyarıları (`dotnet build --no-incremental`)
4 kaynak projesi ve 4 test projesi derlendi: **0 uyarı, 0 hata**.

## 3. Bulgular

### Kritik / Yüksek
Yok.

### Orta
- **M1 – Örnek veri tekrar ekleniyor ve yönetici kaydı çoğalıyor.** `Infrastructure/Persistence/Seed/DbSeeder.cs:22`
  - Seeder yalnızca `Apartments.Any()` sonucuna bakıyor.
  - Senaryo: kullanıcı talepleri, sakinleri ve daireleri siler, sonra uygulamayı yeniden başlatır. Örnek veriler geri gelir ve 2. bir "Murat Öztürk" yöneticisi eklenir. Yönetici kayıtları arayüzden silinemediği için bu kalıcı olur. Test ile doğrulandı: `managers=2`.
  - Öneri: `Apartments`, `People` ve `MaintenanceRequests` tablolarından herhangi birinde kayıt varsa seed işlemini atlayın.
- **M2 – ICU olmayan ortamda "İ" harfi dönüştürülmüyor.** `AI/Training/TextPreprocessor.cs:17,43,74`
  - Kod, `tr-TR` kültürü bulunamazsa Invariant kültüre düşüyor. Invariant kültürde `"İ".ToLower()` sonucu yine `"İ"` oluyor ve `FoldTurkishCharacter` fonksiyonu `'İ'` harfini işlemiyor.
  - Sonuç: `"İSTANBUL'da"` → `"İstanbul da"`. Bu, satır 17'deki "sonuç yine aynıdır" yorumuyla çelişiyor ve modele eğitimde görmediği kelimeler gidiyor.
  - Öneri: `'İ' or 'I' => 'i'` eşlemesini ekleyin (ya da küçük harfe çevirmeden önce bu harfleri katlayın).
- **M3 – Eski model dosyaları fark edilmeden kullanılabiliyor.** `AI/Classification/MlNetRequestClassificationService.cs:220`
  - Diskteki modelin güncel olup olmadığı yalnızca veri setinin SHA değeriyle kontrol ediliyor.
  - Sonuç: `AiOptions.Algorithm`/`Seed` değiştirildiğinde ya da pipeline kodu (n-gram ayarları) değiştirildiğinde diskteki eski model sessizce yüklenmeye devam ediyor. Raporda da eski algoritma görünüyor.
  - Öneri: rapora `ModelSchemaVersion` sabiti ile `Algorithm` ve `Seed` alanlarını ekleyin ve modeli yüklerken bunları da karşılaştırın.

### Düşük
- **L1** `MlNetRequestClassificationService.cs:113`: `RetrainAsync` eski `LoadedModels` nesnesini dispose etmiyor, bu yüzden PredictionEngine'ler bellekte kalıyor. Öneri: eski nesneyi alın ve devam eden tahminler bittikten sonra dispose edin (ya da bunu belgeleyin).
- **L2** `Application/Services/CsvFormatter.cs:11`: Ayırıcı olarak `,` kullanılıyor. Türkçe Excel `;` bekler, bu yüzden dosya çift tıklanarak açıldığında tüm alanlar tek sütunda görünür. Öneri: ayırıcıyı `;` yapın ya da parametre olarak seçilebilir hale getirin.
- **L3** `ContactDirectoryService.cs:56`: Arama `CurrentCultureIgnoreCase` ile yapılıyor, bu yüzden "sahin" araması "Şahin" kaydını bulmuyor. Sakin aramasında kullanılan `TextSearch` ise bulur. Öneri: aynı normalleştirmeyi kullanın (TextSearch'ü Application katmanına taşıyın).
- **L4** `ReportService.cs:127`: Yüzde değeri `Math.Round` ile yuvarlanıyor; bu, varsayılan olarak "banker's rounding" kullanır. `ExplanationBuilder` ise `AwayFromZero` kullanıyor. Sonuç: 0.125 değeri CSV'de "%12", açıklamada "%13" görünüyor. Öneri: `MidpointRounding.AwayFromZero` kullanın.
- **L5** `DashboardService.cs:37`: `HighPriorityRequests` kapanmış talepleri de sayıyor; raporda ise yalnızca açık talepler var. Öneri: yalnızca açık talepleri sayın ya da etiketi değiştirin.
- **L6** `UnitOfWork.cs:73`: Hata türü, EF'in İngilizce hata metnindeki `"has been severed"` ifadesiyle ayırt ediliyor. Bu kırılgan bir yöntem ama başka seçenek yok; yorumla belgeleyin.
- **L7** Mimari: `Infrastructure.csproj:11` Application projesine referans veriyor ancak hiçbir Application tipini kullanmıyor (grep ile doğrulandı). Öneri: referansı kaldırın, böylece bağımlılık grafiği daha sade olur.
- **L8** Daire numarası normalleştirmesi (`Trim().ToUpperInvariant()`) üç yerde tekrarlanıyor: `Apartment.cs:60`, `ApartmentValidator.cs:25`, `ApartmentRepository.cs:20`. Öneri: Domain'de `public static Apartment.NormalizeNumber` tanımlayın ve diğer yerlerde onu kullanın.
- **L9 (Olası)** Yarış durumları:
  - Desktop ve DemoConsole ilk kez aynı anda çalıştırılırsa ikisi de aynı `*.zip.tmp` dosyasına yazar (`ModelTrainer.cs:155`, servis satır 257).
  - İki süreç aynı anda seed işlemi yaparsa UNIQUE hatası oluşur.
  - Öneri: geçici dosya adını benzersiz yapın (`Guid` ekleyin).
- **L10** `PhoneNumberConverter.cs:16`: Veritabanı dışarıdan elle düzenlenip geçersiz bir telefon girilirse okuma sırasında exception oluşur ve liste açılmaz. Bilinçli bir tercih olabilir; belgelenmeli.
- **L11** Test yan etkisi: `Infrastructure.Tests/DependencyInjectionTests.cs:64`, kullanıcının gerçek `~/.local/share/ApartmentManagement` klasörünü oluşturuyor. Veritabanı dosyası oluşturmuyor.

## 4. Güvenlik ve gizlilik
- `git log -p` ve çalışma ağacı tarandı: **gizli bilgi, parola, API anahtarı veya token bulunamadı.** Bağlantı cümlelerinde parola yok.
- Örnek veriler (seed) ve veri seti uydurma:
  - Telefonlar `0555 000 xx xx` biçiminde, e-postalar `@example.com` alan adında.
  - Veri setinde telefon veya e-posta yok.
- SQL injection: `FromSql`/`ExecuteSql`/`SqlQuery` kullanımı yok; tüm sorgular LINQ ile parametreli. Ham SQL yalnızca testlerde ve `scripts/sql` altında, sabit metin olarak var.
- Kullanıcıya gösterilen hata mesajları: `DatabaseOperationException` genel bir Türkçe mesaj veriyor; teknik ayrıntı yalnızca `InnerException` içinde. Domain mesajlarında yalnızca varlık adı ve Id var.
- `.gitignore` şunları kapsıyor: `bin/obj`, `*.db`, `*.db-shm/wal`, `.vs/`, `*.user`, `.env`, `**/MLModels/*.zip`, `*.tmp`, `appsettings.*.local.json`. Depoda takip edilen db/zip/bin dosyası yok. Modeller depo dışında, LocalAppData altında tutuluyor.
- Bilgi: commit yazar e-postası kişisel bir adres. Push öncesinde GitHub noreply adresine geçmeyi düşünün.

## 5. Bağımlılıklar
- **Paket sürümleri:**
  - EF Core Sqlite/Design 10.0.16
  - M.E.DependencyInjection(.Abstractions) 10.0.16
  - M.E.Configuration.Json 10.0.16
  - Microsoft.ML 5.0.1
  - Test paketleri: xunit 2.9.3, xunit.runner.visualstudio 3.1.4, Microsoft.NET.Test.Sdk 17.14.1, coverlet.collector 6.0.4
  - Preview sürüm yok.
- `dotnet list package --vulnerable --include-transitive`: **güvenlik açığı yok** (nuget.org'a erişildi).
- `--outdated` sonuçları:
  - Yeni major sürümler var: 11.0.1 (.NET 11 hattı) ve ML 6.0.0. .NET 10 LTS üzerinde kalmak doğru bir tercih.
  - Test araçları eski: Test.Sdk 18.x, coverlet 10.x, runner 4.x var. Düşük öncelik.

## 6. Mimari özeti
- Domain'in hiçbir paket veya proje bağımlılığı yok.
- Application yalnızca Domain'e ve DI.Abstractions paketine bağlı; EF veya ML kullanımı yok (grep ile doğrulandı).
- Döngüsel referans yok. Tek gereksiz bağımlılık L7'de belirtilen referans.

## 7. Test kapsamındaki boşluklar
- Servis + gerçek EF entegrasyonu için depoda test yok. QA geçici testleriyle doğrulandı; bu testlerin `Infrastructure.Tests` içine eklenmesi önerilir.
- Henüz test edilmeyenler:
  - Seed işleminin, tablolar boşaltıldıktan sonra tekrar çalışması (M1)
  - Invariant globalization (M2)
  - Ayarlar değiştiğinde eski modelin kullanılması (M3)
  - İletişim rehberinde Türkçe karakter araması (L3)
