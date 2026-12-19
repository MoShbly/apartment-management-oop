# Yapay Zeka ile Talep Sınıflandırma (AI Classification)

**Proje:** Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi
**Son güncelleme:** 2026-12-19. Bu belgedeki tüm sayılar ve çıktılar bu tarihte Linux'ta DemoConsole ile
alınmış **gerçek** sonuçlardır.

---

## 1. Ne yapıyor?

Kullanıcı bir arıza açıklaması yazar (örn. "15. katta asansör çalışmıyor ve kapısı açılmıyor."). Sistem iki
şey **önerir**:

| Tahmin | Sınıflar |
|---|---|
| **Kategori** | `Elevator` (Asansör), `Electrical` (Elektrik), `Plumbing` (Su Tesisatı), `Cleaning` (Temizlik), `Security` (Güvenlik), `Other` (Diğer) |
| **Öncelik** | `Low` (Düşük), `Medium` (Orta), `High` (Yüksek) |

Her tahminle birlikte bir **güven yüzdesi** (modelin olasılığı), en yüksek skorlar ve **Türkçe bir açıklama**
gelir. Son kararı her zaman kullanıcı verir.

Açıkça belirtmek gerekirse:

- **Anahtar kelime kuralı yoktur.** "asansör geçiyorsa Elevator" gibi bir `if` kodu yoktur. Tahminin tamamı
  eğitilmiş modelden gelir.
- **Ücretli API, API anahtarı veya bulut hizmeti yoktur.** Model ML.NET ile yerelde eğitilir ve çalışır.
- **İnternet gerekmez** (tamamen çevrimdışı). Veri bilgisayardan dışarı gönderilmez.
- `ExplanationBuilder` yalnızca **şablon cümleler** üretir (örn. "Su/tesisat arızası tespit edildi…"). Tahmin
  yapmaz, sadece modelin verdiği kategoriye uygun cümleyi seçer.

## 2. İlgili dosyalar

| Dosya | Görev |
|---|---|
| `src/ApartmentManagement.Application/Interfaces/IRequestClassificationService.cs` | Arayüz: `ClassifyAsync(string)` → `ClassificationResult` |
| `src/ApartmentManagement.AI/Classification/MlNetRequestClassificationService.cs` | Uygulama: model yükleme/eğitme, tahmin, yeniden eğitim (`IModelTrainingService` de uygular) |
| `src/ApartmentManagement.AI/Classification/ExplanationBuilder.cs` | Türkçe açıklama cümleleri, düşük güven uyarısı |
| `src/ApartmentManagement.AI/Training/ModelTrainer.cs` | ML.NET işlem hattı, eğitim/test ayrımı, metrikler |
| `src/ApartmentManagement.AI/Training/TextPreprocessor.cs` | Metin normalizasyonu (Türkçe karakter katlama) |
| `src/ApartmentManagement.AI/Training/DatasetLoader.cs` | CSV okuma, SHA-256 hesaplama |
| `src/ApartmentManagement.AI/Models/AiOptions.cs` | Ayarlar (model klasörü, eşik, tohum, test oranı, algoritma) |
| `src/ApartmentManagement.AI/Datasets/maintenance_requests_tr.csv` | Etiketli Türkçe veri seti (DLL'e gömülü) |
| `src/ApartmentManagement.AI/DependencyInjection.cs` | `AddAiClassification(options)`: **Singleton** kayıt |

## 3. Algoritma

İki **ayrı** çok sınıflı (multiclass) model eğitilir: biri kategori, biri öncelik için. İkisi de aynı işlem
hattını (pipeline) kullanır (`ModelTrainer.BuildPipeline`):

```text
Açıklama ──► TextPreprocessor.Normalize ──► FeaturizeText ──► SdcaMaximumEntropy ──► olasılıklar
                                            (kelime 1-gram      (çok sınıflı lojistik
                                             + karakter 4-gram)  regresyon)
```

1. **`MapValueToKey("Label")`**: "Elevator" gibi metin etiketlerini sayısal anahtara çevirir.
2. **`FeaturizeText`**: metni sayı vektörüne çevirir:
   - ML.NET normalizasyonu: küçük harf, aksan yok, noktalama yok, sayılar korunur.
   - **Kelime torbası (1-gram):** hangi kelimeler geçiyor.
   - **Karakter 4-gram:** "asan", "sans", "ansö" gibi parçalar. Türkçe ekler ("asansörü", "asansörde") ve
     yazım hataları için önemlidir: kelime farklı olsa da parçalar ortaktır.
   - L2 normalizasyonu (uzun ve kısa metinler eşit ağırlıkta).
3. **`SdcaMaximumEntropy`**: her sınıf için bir olasılık üreten çok sınıflı lojistik regresyon. Olasılıkların
   toplamı 1'dir (testi: `ClassifyAsync_ScoresCoverAllCategoriesAndSumToOne`). `NumberOfThreads = 1`
   kullanıldığı için aynı veri ve aynı tohumla her seferinde aynı model çıkar.
   `AiOptions.Algorithm = LbfgsMaximumEntropy` ile alternatif bir eğitici seçilebilir.
4. **`MapKeyToValue`**: tahmin edilen anahtarı tekrar "Elevator" metnine çevirir.

### Ön işleme (`TextPreprocessor.Normalize`)

Eğitimde ve tahminde **aynı** fonksiyon kullanılır:

- Türkçe karakterler ASCII'ye katlanır: `ç→c, ğ→g, ı→i, İ→i, ö→o, ş→s, ü→u`. Böylece "Asansor calismiyor"
  ile "Asansör çalışmıyor" aynı metne dönüşür (testi:
  `Normalize_TextsWithAndWithoutTurkishCharacters_ProduceSameResult`).
- `I/İ` dönüşümü elle yapılır, işletim sisteminin dil ayarına (ICU) bağlı değildir. Örnek:
  `"İSTANBUL'da su yok!!!"` → `"istanbul da su yok"`, `"IĞDIR İLİ"` → `"igdir ili"`. Testler
  `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` ile de geçiyor (92/92).
- Noktalama boşluğa çevrilir, fazla boşluklar silinir.
- Boş veya yalnızca noktalamadan oluşan girdi `DomainValidationException` fırlatır.

## 4. Veri seti

Dosya: `src/ApartmentManagement.AI/Datasets/maintenance_requests_tr.csv`. Başlık: `Description,Category,Priority`.

| Özellik | Değer |
|---|---|
| Satır sayısı | **292** (başlık hariç) |
| Kaynak | Proje için **elle yazılmış, sentetik** Türkçe cümleler. Gerçek kullanıcı verisi veya kişisel veri yoktur. |
| Ortalama uzunluk | ≈ 38 karakter (kısa, tek cümlelik açıklamalar) |
| Türkçe karaktersiz satır | 28 (bilerek: "Asansor calismiyor" gibi klavye alışkanlıkları) |
| Tekrar | Aynı açıklama iki kez yoktur (testi: `LoadEmbedded_HasNoDuplicateDescriptions`) |
| SHA-256 (ilk 16 hane) | `88BF257726F8F75C…` |

**Kategori dağılımı (dengeli):**

| Asansör | Elektrik | Su Tesisatı | Temizlik | Güvenlik | Diğer |
|---|---|---|---|---|---|
| 51 | 49 | 49 | 48 | 48 | 47 |

**Öncelik dağılımı:** Düşük 105, Orta 96, Yüksek 91.

**Kategori × öncelik:**

| Kategori | Yüksek | Orta | Düşük |
|---|---|---|---|
| Asansör | 22 | 16 | 13 |
| Elektrik | 19 | 15 | 15 |
| Su Tesisatı | 16 | 18 | 15 |
| Güvenlik | 17 | 18 | 13 |
| Diğer | 11 | 14 | 22 |
| Temizlik | 6 | 15 | 27 |

**Etiketler nasıl seçildi?**

- **Kategori:** arızayı kimin çözeceğine göre (asansör firması, elektrikçi, tesisatçı, temizlik görevlisi,
  güvenlik / kilit, diğer: gürültü, aidat, otopark, komşu sorunları). Kombi ve sıcak su arızaları Su Tesisatı
  sayıldı.
- **Öncelik:** can/mal güvenliği ve aciliyete göre. **Yüksek:** içeride kalma, su baskını, elektrik kesintisi,
  gaz kokusu, açık kalan giriş kapısı. **Orta:** günlük yaşamı etkileyen ama acil olmayan sorunlar.
  **Düşük:** konfor ve görünüm sorunları (kirli merdiven, yanmayan tek lamba).
- Öncelik etiketi **öznel** bir karardır; aynı cümleye iki kişi farklı öncelik verebilir. Bu, öncelik
  modelinin neden daha zayıf olduğunu açıklar (bölüm 6).

Veri seti DLL'e **gömülü kaynak** (`EmbeddedResource`) olarak eklenir ve ayrıca çıktı klasörüne kopyalanır.
Bu yüzden kurulumdan sonra ayrı bir dosya gerekmez. İki kopyanın aynı olduğu test edilir
(`DatasetFile_IsCopiedToOutputAndMatchesEmbeddedResource`).

## 5. Eğitim ve değerlendirme akışı

```mermaid
flowchart TD
    A[İlk ClassifyAsync çağrısı] --> B{MLModels klasöründe<br/>model + training_report.json var mı?}
    B -- Evet --> C{DatasetSha256 ve<br/>TrainingFingerprint aynı mı?}
    C -- Evet --> D[Modeli diskten yükle]
    C -- Hayır --> E[Yeniden eğit]
    B -- Hayır --> E
    D -- Dosya bozuk --> E
    E --> F[%80 eğitim / %20 test ayrımı, tohum 42]
    F --> G[Eğitim kümesiyle eğit → test kümesinde ölç]
    G --> H[Tüm veriyle yeniden eğit → kaydet]
    H --> I[category_model.zip, priority_model.zip, training_report.json]
    D --> J[Tahmin]
    I --> J
```

- **Ayrılmış test kümesi:** veri sabit tohumla (`Seed = 42`) %80 / %20 bölünür. Model %80 ile eğitilir ve
  hiç görmediği %20 üzerinde ölçülür. **Raporlanan metrikler bu test kümesinden gelir.**
- **Teslim edilen model:** ölçümden sonra işlem hattı **tüm** veriyle tekrar eğitilir (daha fazla örnek,
  daha iyi model) ve kaydedilir.
- **Kayıt yeri:** `LocalApplicationData/ApartmentManagement/MLModels/` (Windows: `%LOCALAPPDATA%\…`, Linux:
  `~/.local/share/…`). DemoConsole'da `--models <klasör>` ile değiştirilebilir. Dosyalar:
  `category_model.zip` (≈ 79 KB), `priority_model.zip` (≈ 79 KB), `training_report.json` (≈ 3 KB).
- **Ne zaman yeniden eğitilir?** Model dosyası yoksa veya bozuksa. `training_report.json` içindeki
  `DatasetSha256` mevcut veri setiyle uyuşmuyorsa. `TrainingFingerprint`
  (`v1|<Algorithm>|<Seed>|<TestFraction>`) değiştiyse. Testleri: `StaleModel_WhenDatasetHashDiffers_IsRetrainedFromDataset`,
  `StaleModel_WhenTrainingFingerprintDiffers_IsRetrainedFromDataset`, `CorruptModelFile_IsReplacedByRetraining`.
- **İş parçacığı güvenliği:** model ilk kullanımda bir kez yüklenir (`SemaphoreSlim` + çift kontrol).
  `PredictionEngine` thread-safe olmadığı için tahminler kilit içinde yapılır. Testleri:
  `ClassifyAsync_ParallelCalls_AreThreadSafe`, `FirstUse_ConcurrentCallsOnUnloadedService_LoadModelOnce`.
- İlk eğitim birkaç saniye sürer. Desktop'ta "Model hazırlanıyor, lütfen bekleyin..." mesajı gösterilir.

## 6. Metrikler (gerçek ölçüm)

Komut: `dotnet run --project src/ApartmentManagement.DemoConsole -- --db <deneme.db> --models <deneme-klasörü> train`.
292 örnek, 243 eğitim / 49 test, algoritma `SdcaMaximumEntropy`.

| Model | MicroAccuracy | MacroAccuracy | LogLoss |
|---|---|---|---|
| **Kategori** | **%87,8** | %88,7 | 0,341 |
| **Öncelik** | **%63,3** | %60,5 | 0,933 |

*MicroAccuracy:* doğru tahmin edilen test örneklerinin oranı. *MacroAccuracy:* her sınıfın doğruluğunun
ortalaması (az örnekli sınıflar da eşit sayılır). *LogLoss:* modelin olasılıklarının ne kadar isabetli
olduğu (küçük = iyi; rastgele tahmin 6 sınıfta ≈ 1,79, 3 sınıfta ≈ 1,10).

**Kategori — sınıf bazında (test kümesi):**

| Sınıf | Kesinlik (precision) | Duyarlılık (recall) | Test örneği |
|---|---|---|---|
| Asansör | %100 | %100 | 8 |
| Elektrik | %100 | %100 | 6 |
| Su Tesisatı | %100 | %100 | 9 |
| Temizlik | %87,5 | %77,8 | 9 |
| Güvenlik | %63,6 | %87,5 | 8 |
| Diğer | %85,7 | %66,7 | 9 |

Hatalar yalnızca Temizlik, Güvenlik ve Diğer arasında (karışıklık matrisinde: Temizlik→Güvenlik 2,
Güvenlik→Diğer 1, Diğer→Temizlik 1, Diğer→Güvenlik 2). Bu sınıfların cümleleri birbirine daha çok benziyor.

**Öncelik — karışıklık matrisi (satır = gerçek, sütun = tahmin):**

| Gerçek \ Tahmin | Yüksek | Orta | Düşük | Duyarlılık |
|---|---|---|---|---|
| Yüksek (13) | **7** | 5 | 1 | %53,8 |
| Orta (13) | 4 | **7** | 2 | %53,8 |
| Düşük (23) | 3 | 3 | **17** | %73,9 |

Not: test kümesi yalnızca 49 örnektir. Bir örneğin değişmesi doğruluğu yaklaşık 2 puan oynatır. Bu sayılar
"yaklaşık" olarak okunmalıdır. (Orkestratörün ayrıca çalıştırdığı 5 katlı çapraz doğrulama, öncelik için
≈ %67 verdi. Bu ölçüm koddaki bir komutla tekrarlanamaz.)

Otomatik testlerdeki alt sınırlar (`MlNetRequestClassificationServiceTests`): kategori Micro/Macro ≥ 0,75 ve
LogLoss < 1. Öncelik ≥ 0,5 (rastgele tahmin ≈ 0,33).

## 7. Örnek tahminler (gerçek çıktı)

Komut: `dotnet run --project src/ApartmentManagement.DemoConsole -- --db <deneme.db> --models <deneme-klasörü> classify "<metin>"`.
Hepsi çıkış kodu 0 ile tamamlandı.

| # | Girdi | Kategori (güven) | Öncelik (güven) | Sonraki skorlar | Yorum |
|---|---|---|---|---|---|
| 1 | "15. katta asansör çalışmıyor ve kapısı açılmıyor." *(brief örneği)* | **Asansör** (%99,9) | **Yüksek** (%95,1) | Elektrik %0,1 | Doğru |
| 2 | "Bodrum katta su borusu patladı, her yer su oldu" | **Su Tesisatı** (%99,3) | **Yüksek** (%85,2) | Temizlik %0,4 | Doğru |
| 3 | "Koridordaki lamba yanıp sönüyor" | **Elektrik** (%99,1) | Düşük (%71,2) | Diğer %0,3 | Kategori doğru. Veri setinde benzer cümle "Orta" etiketli. |
| 4 | "merdivenler cok kirli kimse temizlemiyor" *(Türkçe karaktersiz)* | **Temizlik** (%99,6) | **Düşük** (%98,6) | — | Doğru |
| 5 | "Gece apartman kapısı açık kalıyor, yabancılar giriyor" | **Güvenlik** (%97,7) | **Yüksek** (%92,4) | Elektrik %1,2 | Doğru |
| 6 | "Komşunun köpeği sürekli havlıyor" | **Diğer** (%78,8) | Orta (%97,1) | Su Tesisatı %6,4, Güvenlik %5,9 | Doğru, güven daha düşük |
| 7 | "Kombi çalışmıyor, evde sıcak su yok" | **Su Tesisatı** (%99,1) | Orta (%71,3) | — | Doğru (kombi = tesisat) |
| 8 | "Yönetim aidatı bu ay çok yüksek gelmiş" | **Temizlik** (%60,8) ✘ | Düşük (%93,2) | Diğer %26,9 | **Yanlış**: doğrusu Diğer. Bkz. sınırlamalar. |
| 9 | "asdkj qwe zxc" *(anlamsız)* | Diğer (%41,6) ⚠ | Düşük (%69,0) | Temizlik %20,3, Su Tesisatı %12,3 | Düşük güven uyarısı verildi |

Örnek 1'in tam açıklaması kategori cümlesiyle başlar ve her açıklama şu cümleyle biter: "Bu yalnızca bir
makine öğrenmesi önerisidir; kategori ve önceliği değiştirebilirsiniz." Örnek 2'deki tesisat cümlesi:
"Su/tesisat arızası tespit edildi. Tesisatçı tarafından kontrol edilmesi önerilir; gaz kokusu varsa gaz vanası
kapatılmalı ve 187 aranmalıdır."

Örnek 9'da (güven < %50) açıklamaya "Model bu tahminden emin değil (%42). Lütfen kategoriyi kontrol edin."
eklenir. DemoConsole ayrıca şu uyarıyı yazar: "⚠ Güven düşük: öneriyi kontrol edip gerekirse kategoriyi elle
seçin."

## 8. Öneriyi kabul etme veya değiştirme (override)

Yapay zeka **sadece önerir**. Akış (`docs/ARCHITECTURE.md` bölüm 5):

1. Desktop'ta `RequestEditForm` içinde "AI ile Öner" butonu → `IMaintenanceRequestService.SuggestClassificationAsync`
   → `ClassificationResult` ("Yapay Zekâ Önerisi" kutusunda kategori, güven, öncelik, en yüksek skorlar,
   açıklama). **(Desktop — DOĞRULANMADI)**
2. "Öneriyi Kabul Et" kategori ve önceliği forma kopyalar. Kullanıcı yine de istediğini seçebilir.
3. Kayıtta `CreateMaintenanceRequestDto` ile `AiSuggestedCategory` ve `AiConfidence` gönderilir ve talep
   satırında saklanır (`MaintenanceRequests.AiSuggestedCategory`, `AiConfidence`).
4. `IsAiSuggestionOverridden` hesaplanan bir değerdir: öneri varsa ve seçilen kategori önerilenden farklıysa `true`.
5. Rapor **AI kabul oranını** gösterir: örnek veride "öneri alınan 4, değiştirilen 1, kabul oranı %75,0"
   (`report` komutu). Değiştirilen kayıt: Id 5 "Giriş kapısı kilitlenmiyor". Öneri Diğer (%42), kullanıcının
   seçimi Güvenlik.

DemoConsole `demo` komutu 4.–5. adımlarda aynı akışı çalıştırır: öneri alır (Asansör/Yüksek) ve kabul ederek
talebi oluşturur ("Değiştirildi: Hayır (öneri kabul edildi)").

Bilinen boşluk: talep **düzenlenirken** yeni bir öneri alınırsa saklanmaz (`UpdateMaintenanceRequestDto`'da
AI alanları yok). Bkz. `docs/BASSAM_TASKS.md`.

## 9. Yeniden eğitme

- **Komut:** `dotnet run --project src/ApartmentManagement.DemoConsole -- train`. Bu komut
  `IModelTrainingService.RetrainAsync` çağırır, metrikleri ve karışıklık matrisini yazdırır, yeni modeli kaydeder.
- **Veri setini değiştirmek:** `src/ApartmentManagement.AI/Datasets/maintenance_requests_tr.csv` dosyasına satır
  ekleyin (`Açıklama,Kategori,Öncelik`; açıklamada virgül varsa tırnak içine alın). Ardından **projeyi yeniden
  derleyin** (`dotnet build`): veri seti DLL'e gömülü olduğu için derleme olmadan değişiklik görünmez.
  Uygulama bir sonraki açılışta SHA-256 farkını görür ve modeli **otomatik olarak** yeniden eğitir.
- Kategori adları enum adlarıyla birebir aynı olmalıdır (`Elevator`, `Electrical`, `Plumbing`, `Cleaning`,
  `Security`, `Other` / `Low`, `Medium`, `High`). Hatalı satır `InvalidDataException` verir.
- `AiOptions.DatasetPath` ile dış bir CSV kullanılabilir (testi: `DatasetPathOption_UsesExternalCsvFile`), ama bu
  ayar şu an `appsettings.json` veya komut satırından **verilemez**, yalnızca kodda ayarlanabilir.
- Modeli sıfırlamak için `MLModels` klasörünü silmek de yeterlidir. Bir sonraki kullanımda yeniden eğitilir.

## 10. Sınırlamalar

1. **Küçük ve sentetik veri seti.** 292 kısa cümle, tek kişinin yazım tarzını yansıtır. Gerçek sakinlerin
   uzun, karışık veya argo açıklamalarında doğruluk muhtemelen daha düşüktür (**DOĞRULANMADI**: gerçek veriyle
   ölçülmedi).
2. **Öncelik modeli zayıf** (%63 civarı). Öncelik etiketi öznel. Ayrıca aynı arıza türü farklı aciliyette
   olabilir ve model bağlamı (kat, saat, yaşlı sakin…) bilmez. Öncelik önerisi yalnızca ipucu olarak kullanılmalıdır.
3. **Görülmemiş konularda aşırı güven.** Model yalnızca 6 kategoriyi bilir. Veri setinde az örneği olan bir
   konu (örn. aidat) yanlış ama yüksek güvenle sınıflanabilir: örnek 8'de %60,8 Temizlik. Eşik %50 olduğundan
   uyarı **verilmedi**. Güven yüzdesi "doğru olma olasılığı" değil, modelin kendi skorudur.
4. **Yalnızca Türkçe.** İngilizce veya başka dildeki açıklamalar anlamlı sonuç vermez.
5. **Tek etiket.** "Asansör çalışmıyor ve koridor lambası yanmıyor" gibi iki sorunlu bir açıklamada yalnızca
   bir kategori seçilir.
6. **Küçük test kümesi** (49 örnek). Metriklerde birkaç puanlık oynama normaldir.
7. Eski model nesnesi `RetrainAsync` sonrası açıkça serbest bırakılmaz (QA bulgusu L1; küçük bellek etkisi,
   bilinçli olarak bırakıldı).

## 11. Testler

`tests/ApartmentManagement.AI.Tests`: 92 test, hepsi geçiyor. Gruplar: `DatasetLoaderTests` (veri seti
bütünlüğü, CSV ayrıştırma), `TextPreprocessorTests` (Türkçe katlama), `ExplanationBuilderTests` (şablonlar,
uyarılar), `MlNetRequestClassificationServiceTests` (doğruluk alt sınırları, brief örneği, geçersiz girdi,
iptal, eşzamanlılık), `ModelPersistenceTests` (kayıt/yükleme, bayat ve bozuk model), `DependencyInjectionTests`.
Ayrıntı: `docs/TESTING.md`.
