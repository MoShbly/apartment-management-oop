# Sunum Konuşma Metni (TR)

**Sunan öğrenci:** Muhammed Elşibli, 220541609
**Akademik sunum:** Yaklaşık 6–7 dakika + 4–5 dakika canlı demo

## 1. Kapak
Merhaba hocam. Bugün Yapay Zekâ Destekli Apartman Arıza ve Talep Takip Sistemi isimli projeyi sunacağım. Uygulamanın amacını, mimarisini, veri modelini ve nesne tabanlı programlama örneklerini anlattıktan sonra bir arıza talebinin nasıl oluşturulup takip edildiğini göstereceğim.

## 2. Amaç ve kapsam
Apartmanda arızalar farklı kanallardan bildirilince hangi daireye ait olduğu ve çözülüp çözülmediği takibi zorlaşabiliyor. Uygulamada daire ve sakin bilgileri veritabanında tutuluyor. Bir talebe başlık ve açıklama ekleniyor, kategori ve öncelik belirtilebiliyor. Kullanıcı ayrıca açık bir talebi arayabiliyor, güncelleyebiliyor veya durumunu değiştirebiliyor. Aynı kayıtlar raporlarda da kullanılıyor.

## 3. Katmanlı mimari
Proje C# ve .NET 10 ile hazırlanmış katmanlı bir Windows Forms uygulamasıdır. Domain katmanı varlıkları ve kuralları içeriyor. Application katmanında servisler, veri aktarım nesneleri ve servis arayüzleri var. Infrastructure katmanında EF Core ve SQLite kullanılıyor. AI katmanı sınıflandırıcıyı içeriyor. Desktop bu servisleri kullanıyor; doğrudan SQL sorgusu yazmıyor. Bu ayrım, iş mantığının arayüzden bağımsız test edilmesini kolaylaştırıyor.

## 4. Veritabanı
Üç temel tablo var: Apartments, People ve MaintenanceRequests. Bir dairenin birden fazla sakini veya talebi olabilir. Talep hem sakin hem daire ile ilişkilidir. People tablosundaki PersonType alanı sakin ve bina yöneticisini ayırır. ApartmentNumber benzersiz tutulur. Yabancı anahtarların silme kuralı ilişkili verilerin yanlışlıkla silinmesini engeller.

## 5. Sınıf yapısı
BaseEntity'de ortak Id ve CreatedAt alanları var. Soyut Person sınıfı ortak kişi özelliklerini içerir. Resident ve BuildingManager bu sınıftan türetilir. GetRoleDescription metodu iki alt sınıfta farklı şekilde uygulanır. İletişim rehberi nesneleri Person olarak ele alır; çağrılan metodun gerçek tipe göre değişmesi çok biçimlilik örneğidir.

## 6. OOP ve kurallar
MaintenanceRequest sınıfındaki Status alanının set erişimi private olarak belirlenmiş. Durumu değiştirmek için ChangeStatus metodu kullanılmalı. Bu metot AllowedTransitions sözlüğüyle geçişi denetliyor. İzin verilmeyen durumda InvalidStatusTransitionException oluşuyor. Böylece tamamlanmış bir talep kurallara aykırı biçimde açılmıyor. IRepository<T> genel depo arayüzü de veri erişimini somut uygulamadan ayırıyor.

## 7. Yapay zekâ
ML.NET iki sınıflandırıcı kullanıyor: kategori ve öncelik. Kullanıcı açıklama yazdığında yerel model tahmin ve güven skoru üretiyor. Bir Windows DemoConsole denemesinde asansör arızası metni Asansör kategorisi için yüzde 99,9; Yüksek öncelik için yüzde 95,1 güven verdi. Bu oranlar tek girdinin tahmin güvenidir, modelin genel doğruluğunu göstermez. Son karar kullanıcıya bırakılır.

## 8. Canlı demo
Lisanslı DevExpress sürümü doğrulanmışsa ayrı test veritabanını açın. DEMO-01 dairesi ve örnek sakin oluşturun. Yeni talep formunda asansör açıklamasını yazın, AI önerisini inceleyin, kaydedin ve durum değişikliklerini gösterin. Tamamlanmış talebi yeniden açmayı deneyin. Dashboard ve filtreleri kontrol edin. Silme işlemini uygun bir bağımsız deneme kaydında yapın. Lisanslı GUI doğrulanmamışsa standart WinForms önizlemesini açıkça bu adla gösterin; bunu DevExpress canlı demosu olarak sunmayın.

## 9. Testler
31 Aralık 2026 tarihinde güncel standart WinForms çözümünün 10 projesi Windows'ta sıfır hata ve uyarıyla derlendi. Domain 119, Application 87, Infrastructure 81 ve AI 92 olmak üzere 379 test geçti; başarısız veya atlanan test yok. Güncel konsol gösterimi ve CSV dışa aktarma başarılı. Standart WinForms GUI'si açıldı; daire ekleme, düzenleme ve arama, AI tahmini, rapor ve rehber gözlendi. Yedi gerçek ekran raporda bulunmaktadır. DevExpress 26.2.3 paketleri restore edildi, 39 dosyalık semantik kontrol 0 hata; lisanslı DevExpress çalışma testi ve Visual Studio 2026 doğrulaması bekliyor.

## 10. Sonuç
Projede ilişkisel veritabanı, katman ayrımı, OOP kavramları ve yerel AI sınıflandırma birlikte kullanılıyor. Gerçek standart WinForms ekranları rapor Ek A'dadır. Lisanslı DevExpress testi ve öğretim elemanının GitHub erişimi tamamlanmalıdır. Teşekkür ederim. Sorularınızı alabilirim.

## Hazırlık notu
Sunumu yapan öğrenci her sınıfın ve servis çağrısının anlamını kendisi açıklayabilmelidir. Geliştirme desteği ve katkılar raporda doğru biçimde belirtilmelidir.
