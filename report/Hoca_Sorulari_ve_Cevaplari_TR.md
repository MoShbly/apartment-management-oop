# Öğretim elemanının sorabileceği sorular ve kısa cevaplar

Bu cevaplar ezberlenmek yerine ilgili dosyalar açılıp anlaşılmalıdır. Testin veya DevExpress'in çalıştığı iddiası yalnızca gerçek çalışma kanıtıyla yapılmalıdır.

## Mimari ve nesne tabanlı programlama

1. **Projenin amacı nedir?** Bir apartmanın dairelerini, sakinlerini ve arıza taleplerini ilişkili olarak yönetmek; talep durumunu izlemek ve AI ile kategori/öncelik önerisi sunmaktır.
2. **Neden katmanlı mimari?** Kullanıcı arayüzü, veritabanı, model ve iş kuralları ayrı sorumluluklar taşır. Aynı Application servislerini Desktop ve DemoConsole kullanabilir.
3. **Kapsülleme nerede kullanılmış?** `MaintenanceRequest.Status` private set özelliğidir. Değişiklik `ChangeStatus()` metodu üzerinden iş kurallarına göre yapılır.
4. **Kalıtım örneğiniz nedir?** `Person : BaseEntity`; `Resident : Person` ve `BuildingManager : Person`. Ortak kimlik, oluşturulma zamanı ve kişi bilgileri paylaşılır.
5. **Soyut sınıf ne işe yarıyor?** `Person` doğrudan oluşturulamaz. Ortak davranış sağlar ve alt sınıfların `GetRoleDescription()` metodunu uygulamasını ister.
6. **Çok biçimlilik nasıl kullanılıyor?** `ContactDirectoryService` içinde `List<Person>` türünde hem sakin hem yönetici saklanır. Gerçek nesnenin override ettiği rol metodu çalışır.
7. **Generic örnek?** `IRepository<T> where T : BaseEntity` aynı CRUD sözleşmesini farklı varlıklarda kullanır. `ReportService.CountByEnum<TEnum>` farklı enum alanlarını sayar.
8. **LINQ nerede kullanılıyor?** `ReportService` içinde `GroupBy` ve `ToDictionary` ile kategori/durum/öncelik adetleri çıkarılır; `Where`, `OrderBy` ve `Select` ile açık yüksek öncelikli talepler DTO'ya çevrilir.
9. **DTO nedir? Neden entity taşımıyorsunuz?** DTO, servis ve form arasında veri taşımak için kullanılır. Form, Domain nesnesini doğrudan değiştirmez.
10. **DI ne sağlar?** Servis constructor'ında depo ve sınıflandırma arayüzleri alınır. Somut sınıflar başlangıçta DI container tarafından bağlanır. Testte sahte depo verilebilir.
11. **Neden yeni scope?** `ServiceRunner` her işlemde yeni DI scope açar ve kapatır; reddedilen işlemden kalan değişiklikleri izleyen DbContext sonraki işleme taşınmaz.
12. **Hatalar nasıl ele alınıyor?** Domain ve Application, Türkçe mesaj içeren istisnalar oluşturur; UI bunları kullanıcıya gösterir. Beklenmeyen hata teknik ayrıntıları loglanır.

## Veritabanı ve işlemler

13. **Neden SQLite?** Sunucusuz, dosya tabanlı ve ilişkisel; tek bina ve ders demosu için kurulum kolaylığı sağlar.
14. **Kaç tablo var?** Üç iş tablosu: Apartments, People, MaintenanceRequests; EF Core migration geçmişini ayrıca saklar.
15. **TPH nedir?** Kalıtım hiyerarşisi tek tabloya eşlenir; People.PersonType değerinden gerçek alt sınıf anlaşılır.
16. **Neden People.ApartmentId nullable?** TPH nedeniyle bina yöneticisinin dairesi yoktur. Resident için domain/model düzeyinde daire gereklidir.
17. **Daire numarasının tekrarını nasıl engelliyorsunuz?** Normalize edilip servis düzeyinde benzersizlik kontrol edilir; migration da tekil indeks oluşturur.
18. **Sakini veya talebi olan daireyi silebilir miyiz?** Hayır; iş kuralları ve yabancı anahtar Restrict silmeyi engeller. İlgili veri önce kurallara uygun şekilde ele alınmalıdır.
19. **Talep neden ApartmentId ve ResidentId tutuyor?** Oluşturma anındaki daireyi saklar; sakin taşındığında tarihi talebin dairesi değişmez.
20. **Migration ne işe yarar?** Veritabanı şemasını C# modelindeki sürümle eşlemek; InitialCreate tabloları, indeksleri ve FK'leri oluşturur.
21. **SQL nerede?** Formda SQL yoktur. Infrastructure uygulaması EF Core üzerinden sorgu ve kayıt yapar. Application yalnızca depo arayüzlerini bilir.
22. **Durum geçişi kuralı nedir?** Yeni talep Beklemede başlar. Beklemede → İşlemde veya İptal; İşlemde → Beklemede, Tamamlandı veya İptal. Tamamlandı ve İptal son durumdur.
23. **Kapanmış talebi güncelleyebilir miyiz?** Hayır. Application güncellemede `IsOpen` kontrolü yapar. Geçersiz durum geçişi Domain'de reddedilir.
24. **CSV güvenliği nasıl sağlanıyor?** CSV formatter ayırıcı ve özel alanları işler; formül başlatabilen metinleri etkisizleştirir. UTF-8 BOM ile Türkçe karakter uyumluluğu hedeflenir.

## Yapay zekâ

25. **Bu gerçekten yapay zekâ mı?** Evet, kaynak kodunda ML.NET çok sınıflı metin sınıflandırma modelleri vardır; yalnızca sabit anahtar kelime kuralları kullanılmaz.
26. **Modelin veri kaynağı nedir?** `AI/Datasets/maintenance_requests_tr.csv` etiketli Türkçe örnekler. Önceki belgelere göre 292 örnektir; gerçek saha veri seti olduğu iddia edilmez.
27. **Hangi algoritma?** `FeaturizeText` ile kelime 1-gram ve karakter 4-gram özellikleri; varsayılan `SdcaMaximumEntropy`. Kategori ve öncelik için iki ayrı model eğitilir.
28. **Neden iki model?** Kategori etiketleri ile öncelik etiketleri farklıdır; her hedef için uygun ayrı tahmin üretilir.
29. **AI güveni ile doğruluk farkı?** Güven tek tahminin model skorudur. Doğruluk etiketli ve ayrı bir test kümesindeki toplam doğru tahmin oranıdır.
30. **Model güvenilir mi?** Veri seti küçük ve sentetiktir. Önceki ayrılmış test ölçümünde kategori %87,8, öncelik %63,3 raporlanmıştır; bu Windows denetiminde yeniden ölçülmemiştir ve gerçek dünyaya garanti değildir.
31. **İnternet gerekir mi?** Uygulamanın ML.NET sınıflandırıcısı yerel çalışır; ücretli harici API ve anahtar gerektirmez. Kurulumdaki paket restorasyonu ayrıca internet veya yetkili paket kaynağı gerektirebilir.
32. **Yanlış AI önerisi?** Kullanıcı kategori ve önceliği elle değiştirebilir. AI önerisi otomatik ve bağlayıcı karar değildir.
33. **AI kabul oranını nasıl hesaplıyorsunuz?** `ReportService`: (kategori önerisi alan talepler - kategori önerisi değiştirilenler) / kategori önerisi alanlar. Öneri yoksa oran null; öncelik kabul oranı bu ölçüme dahil değildir.
34. **Üretken AI kullandınız mı?** Git geçmişinde Claude katkısı kayıtlıdır; mevcut kod incelemesi, rapor ve sunum hazırlığında ChatGPT/Codex desteği kullanılmıştır. Bu katkılar saklanmaz; öğrenci gerçek kodu açıklamakla sorumludur.

## Test, arayüz ve teslim

35. **Testler nasıl bölünmüş?** Domain saf iş kuralları; Application servisler ve sahte depolar; Infrastructure gerçek SQLite bellek içi testleri; AI model ve ön işleme testleri.
36. **Test sonucu nedir?** Eski Linux kaydında 379/379 geçmiştir. 30.12.2026 Windows ortamı .NET 9 ile .NET 10 hedefini derleyemediğinden güncel başarı belirtilmez. Sunumdan önce yeniden çalıştırılmalıdır.
37. **DevExpress nerede?** İsteğe bağlı kaynak entegrasyonunda XtraForm, SimpleButton, TextEdit, MemoEdit, LookUpEdit, GridControl/GridView, AccordionControl ve ChartControl vardır. Yetkili paket ve çalışma doğrulanmadan “tamamlandı” demem.
38. **XtraReports / PDF çıktısı var mı?** Uygulamada mevcut doğrulanması gereken CSV işlevi var. XtraReports uygulama çıktısı veya Excel/PDF rapor özelliği tamamlanmış değildir; üniversite proje raporunun PDF'si farklı bir belgedir.
39. **Uygulama çalışıyor mu?** Önceki Linux derleme ve konsol kaydı mevcut; bu Windows ortamı uyumlu SDK olmadan doğrulayamadı. Canlı ekran kanıtı bulunmamaktadır.
40. **GitHub bağlantısı nerede?** İlk denetimde uzak depo yok. Öğrencinin kendi hesabı doğrulanıp özel depo onayı ve başarılı testlerden sonra bağlantı eklenmelidir.
41. **Nasıl geliştirebilirsiniz?** Testleri ve DevExpress kurulumu doğrulandıktan sonra daha büyük gerçek saha verisi, rol tabanlı kullanıcı yönetimi, çok bina desteği ve güvenli bildirim sistemi değerlendirilebilir.
