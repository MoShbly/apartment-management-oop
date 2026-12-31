"""Proje raporunun düzenlenebilir DOCX ve A4 PDF sürümünü üretir.

Python 3 ve Windows Arial yazı tipleri yeterlidir; harici paket veya Word
otomasyonu gerekmez. PDF ve DOCX aynı içerik listesinden üretilir. Ekran
görüntüleri ve doğrulanmamış bulgular için sahte kanıt üretilmez.
"""
from pathlib import Path
import html
import struct
import zlib
import zipfile
import xml.etree.ElementTree as ET

OUT = Path(__file__).resolve().parent
TITLE = "Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi"

# Each section starts on a new page. (Kind, content.)
pages = [
    ("1. Kapak", [
        ("cover", "NESNE TABANLI PROGRAMLAMA"),
        ("title", TITLE),
        ("subtitle", "Dönem Projesi Raporu"),
        ("p", "C# • DevExpress Windows Forms • SQLite • ML.NET"),
        ("table", [["Üniversite", "Fırat Üniversitesi"],
                   ["Fakülte / Bölüm", "Teknoloji Fakültesi / Yazılım Mühendisliği Bölümü"],
                   ["Sunan öğrenci", "Muhammed Elşibli"],
                   ["Öğrenci numarası", "220541609"],
                   ["Öğretim elemanı", "[Öğrenci dolduracak]"],
                   ["Teslim tarihi", "31.12.2026"]]),
        ("note", "31 Aralık 2026: Resmi DevExpress 26.2.3 deneme sürümü ile Windows derlemesi ve canlı arayüz doğrulandı. Visual Studio 2026 kurulumu/doğrulaması bekliyor."),
    ]),
    ("İçindekiler", [
        ("toc", [["1. Kapak", "1"], ["2. Özet ve Projenin Amacı", "3"],
                 ["3. Kullanılan Teknolojiler", "4"], ["4. Veritabanı Tasarımı", "5"],
                 ["5. Sınıf Yapısı ve Mimari", "6"], ["5.1 Nesne Tabanlı Programlama örnekleri", "7"],
                 ["6. Ekran Görüntüleri ile Uygulamanın Tanıtımı", "8"],
                 ["7. Karşılaşılan Zorluklar ve Çözümler", "9"],
                 ["8. Sonuç, GitHub Bağlantısı ve Kaynaklar", "10"],
                 ["8.1 Teknik Kaynaklar ve Yapay Zekâ Kullanımı", "11"], ["Ek A. Standart WinForms önizlemesi", "12–18"], ["Ek A. DevExpress uygulama ekranları", "19–26"]]),
        ("note", "PDF içindekileri bu A4 sayfa düzenine karşılık gelir. Word dosyasında gerçek TOC alanı bulunur; düzenleme sonrasında içindekiler alanına sağ tıklayıp Alanı Güncelleştir seçilebilir."),
    ]),
    ("2. Özet ve Projenin Amacı", [
        ("p", "Apartmanlarda arıza ve bakım taleplerinin sözlü olarak, telefonla veya farklı notlar üzerinden bildirilmesi; hangi talebin açık kaldığının, sorumlu dairenin ve önceliğin takibini zorlaştırabilir. Bu proje, daire ve sakin kayıtları ile arıza taleplerini aynı masaüstü uygulamasında yönetmek için hazırlanmıştır."),
        ("p", "Uygulamada daire ve sakinler kaydedilir; her talep mevcut bir sakin ve onun dairesiyle ilişkilendirilir. Talep başlık ve açıklama, kategori, öncelik ve durum alanlarını içerir. Kategori ve öncelik elle seçilebilir. İstenirse yerel makine öğrenmesi modeli metne göre bir öneri üretir. Kullanıcı öneriyi kabul edebilir veya değiştirebilir; nihai karar kullanıcıya aittir."),
        ("h2", "Temel kullanım akışı"),
        ("diagram", [["1. Daire ve sakin kaydı", "2. Talep açıklaması", "3. AI önerisi (isteğe bağlı)"],
                     ["↓", "↓", "↓"],
                     ["Sakin daireye bağlanır", "Başlık ve açıklama girilir", "Kategori / öncelik önerilir"],
                     ["→", "→", "→"],
                     ["4. Kullanıcı onayı", "5. Talep takibi", "6. Raporlama"]]),
        ("caption", "Şekil 1. Daire ve talep yönetimi iş akışı (kaynak: proje kodu)."),
        ("p", "Sistem açık ve tamamlanan talepleri ayırmayı, yüksek öncelikli başvuruları belirlemeyi, kategori ve durum dağılımlarını hesaplamayı ve CSV olarak dışa aktarmayı hedefler. Başlıca faydaları kayıtların düzenli tutulması, daha tutarlı sınıflandırma ve yönetici için ölçülebilir raporlardır. Uygulama tek bina için yerel veritabanı kullanan bir ders projesidir; mobil bildirim veya çok kullanıcılı sunucu özellikleri bu sürümde bulunmaz."),
    ]),
    ("3. Kullanılan Teknolojiler", [
        ("p", "Aşağıdaki sürümler proje dosyalarındaki bağımlılıklardan alınmıştır. Kurulu araçlar ile hedef sürümler aynı şey değildir."),
        ("table", [["Teknoloji", "Projede kullanım"],
                   ["C# / .NET 10", "İş mantığı, varlıklar, asenkron servisler; net10.0, masaüstü için net10.0-windows."],
                   ["Windows Forms", "Olay tabanlı masaüstü ekranları, veri bağlama ve kullanıcı girişleri."],
                   ["SQLite", "Sunucu gerektirmeyen ilişkisel, dosya tabanlı veritabanı."],
                   ["Entity Framework Core 10.0.16", "SQLite sağlayıcısı, nesne-ilişkisel eşleme ve migration."],
                   ["ML.NET 5.0.1", "Türkçe metinden kategori ve öncelik tahmini için iki yerel model."],
                   ["Microsoft.Extensions DI 10.0.16", "Servis ve depo nesnelerinin yaşam döngüsü ile bağımlılık enjeksiyonu."],
                   ["xUnit 2.9.3", "Domain, Application, Infrastructure ve AI test projeleri."],
                   ["Git", "Yerel geliştirme geçmişi ve kaynak kodu sürüm yönetimi."]]),
        ("caption", "Tablo 1. Kaynak kodunda kullanılan araçlar ve paketler."),
        ("h2", "Teslim ortamı ve DevExpress doğrulaması"),
        ("p", "Föy Visual Studio 2026, C# ve DevExpress şartını belirtir (s. 1). .NET 10 SDK 10.0.405 ve Windows Desktop Runtime 10.0.16 kurulu. DevExpress modunda XtraForm, SimpleButton, TextEdit, MemoEdit, LookUpEdit, GridControl/GridView, AccordionControl ve ChartControl kaynakta yer alır. Resmi DevExpress 26.2.3 paketleri geri yüklendi. Resmi deneme lisansı ile 10 proje derlendi: 0 hata, 1 beklenen DX1000 deneme uyarısı. DevExpress arayüzü gerçek Windows oturumunda çalıştı. Deneme lisansı 30.01.2027 tarihine kadar geçerlidir. Visual Studio 2026 doğrulaması bekliyor."),
    ]),
    ("4. Veritabanı Tasarımı", [
        ("p", "SQLite dosya tabanlıdır ve ayrı veritabanı sunucusu kurmayı gerektirmez. EF Core code-first yaklaşımı kullanılır. InitialCreate (20261219173040) migration dosyası aşağıdaki üç iş tablosunu, yabancı anahtarları ve indeksleri oluşturur."),
        ("diagram", [["Apartments", "People (TPH)", "MaintenanceRequests"],
                     ["PK: Id", "PK: Id", "PK: Id"],
                     ["ApartmentNumber (UQ)", "PersonType", "FK: ResidentId"],
                     ["Floor / Status", "FK: ApartmentId (nullable)", "FK: ApartmentId"],
                     ["CreatedAt", "FirstName / LastName", "Category / Priority / Status"],
                     ["", "PhoneNumber / Email", "AiSuggestedCategory / AiConfidence"]]),
        ("relations", ["Apartments.Id (1) → People.ApartmentId (0..N)",
                       "People.Id [Resident] (1) → MaintenanceRequests.ResidentId (0..N)",
                       "Apartments.Id (1) → MaintenanceRequests.ApartmentId (0..N)"]),
        ("caption", "Şekil 2. ER şeması; PK birincil, FK yabancı, UQ tekil anahtar. Önemli alanlar seçilmiştir."),
        ("p", "People tablosunda PersonType ayırt edici alanı ile Resident ve BuildingManager birlikte saklanır (Table-Per-Hierarchy). Yöneticinin dairesi olmadığından ApartmentId sütunu veritabanında boş olabilir; Resident için C# modelinde daire zorunludur. Bir daire birden fazla sakine ve birden fazla talebe bağlanabilir."),
        ("p", "Yabancı anahtar ilişkilerinde Restrict silme davranışı bulunur. Daire numarası tekil indeksle korunur. SQLite TEXT uzunluklarını kendiliğinden sınırlamaz; Domain ve Application doğrulamaları alan uzunluklarını ve iş kurallarını uygular. Talebin dairesi oluşturma anında seçilen sakinden türetilir; sakin taşınsa bile eski talebin dairesi korunur."),
    ]),
    ("5. Sınıf Yapısı ve Mimari", [
        ("p", "Katmanlı mimarinin amacı veri erişimini, iş kurallarını, yapay zekâyı ve kullanıcı arayüzünü birbirinden ayırmaktır. Desktop ve DemoConsole aynı servisleri kullanır. Arayüz doğrudan SQL çalıştırmaz."),
        ("diagram", [["Desktop / DemoConsole", "Application", "Domain"],
                     ["→ Application / Infrastructure / AI", "→ Domain", "Bağımsız iş kuralları"],
                     ["Infrastructure → Domain", "AI → Application", "Arayüzler / varlıklar"]]),
        ("caption", "Şekil 3. Katman bağımlılıkları (ok: proje referansı)."),
        ("table", [["Katman", "Sorumluluk / örnek"],
                   ["Domain", "Apartment, Resident, MaintenanceRequest; Guard, istisnalar ve depo arayüzleri."],
                   ["Application", "ApartmentService, ResidentService, MaintenanceRequestService; DTO ve doğrulama."],
                   ["Infrastructure", "AppDbContext, Repository<T>, UnitOfWork, migration ve tohum veri."],
                   ["AI", "MlNetRequestClassificationService, ModelTrainer, TextPreprocessor ve veri seti."],
                   ["Desktop", "MainForm, görünümler, düzenleme formları, ServiceRunner."],
                   ["DemoConsole", "Aynı servisleri kullanan komut satırı doğrulama uygulaması."]]),
        ("caption", "Tablo 2. Katman sorumlulukları."),
        ("p", "Program.cs başlangıçta DI kayıtlarını oluşturur. ServiceRunner kullanıcı işlemi başına yeni bir kapsam açar; böylece DbContext yaşam döngüsü sınırlanır. DTO'lar form ile servis arasında veri taşır. IUnitOfWork.SaveChangesAsync tek kayıt noktasını sağlar."),
    ]),
    ("5.1 Nesne Tabanlı Programlama örnekleri", [
        ("diagram", [["BaseEntity [abstract]", "Person [abstract]", "Resident / BuildingManager"],
                     ["+ Id, CreatedAt", "+ FullName", "+ GetRoleDescription() override"],
                     ["Apartment : BaseEntity", "MaintenanceRequest : BaseEntity", "Person : BaseEntity"]]),
        ("relations", ["Resident ve BuildingManager → Person → BaseEntity (kalıtım)",
                       "Apartment ve MaintenanceRequest → BaseEntity (kalıtım)"]),
        ("caption", "Şekil 4. Basitleştirilmiş UML sınıf ilişkileri; ok alt sınıftan üst sınıfa gider."),
        ("table", [["OOP kavramı", "Gerçek kod örneği"],
                   ["Sınıf ve nesne", "Apartment ve MaintenanceRequest sınıfları; servislerin new ile ürettiği varlık örnekleri."],
                   ["Kapsülleme", "MaintenanceRequest.Status private set; ChangeStatus() izinli geçişleri uygular."],
                   ["Kalıtım / soyutlama", "Person : BaseEntity soyuttur, Resident ve BuildingManager ortak özellikleri devralır."],
                   ["Çok biçimlilik", "ContactDirectoryService List<Person> tutar; role açıklaması alt sınıf override metodundan gelir."],
                   ["Arayüzler / generic", "IRepository<T> ve IRequestClassificationService; gerçek bağımlılıkların DI ile verilmesi."],
                   ["Koleksiyonlar / LINQ", "ReportService.CountByEnum<TEnum>: GroupBy, ToDictionary, Select; tüm enum değerleri sayılır."],
                   ["İstisnalar", "InvalidStatusTransitionException, BusinessRuleException ve DomainValidationException; kullanıcıya Türkçe mesaj."]]),
        ("caption", "Tablo 3. Nesne tabanlı kavramların kaynak koddaki karşılıkları."),
        ("p", "Örneğin Domain/Entities/MaintenanceRequest.cs içindeki ChangeStatus(), tamamlanan veya iptal edilen talebin yeniden açılmasını engeller; izinli geçişler AllowedTransitions sözlüğünde tanımlıdır. Application/Services/ContactDirectoryService.cs içindeki List<Person> ve ToPersonDto() eşlemesi, rehberde her nesnenin gerçek rolünü gösterir."),
    ]),
    ("6. Ekran Görüntüleri ile Uygulamanın Tanıtımı", [
        ("note", "Ek A, önceki standart WinForms önizlemesinden 7 ve resmi DevExpress deneme sürümünden 8 gerçek ekran görüntüsü içerir. Her iki ortam ayrı sentetik SQLite test verileri kullanmıştır."),
        ("table", [["Ekran", "Gözlenen davranış"],
                   ["Gösterge Paneli", "DevExpress: 8 başlangıç dairesi, 10 sakin, 12 talep, 7 açık talep ve 4 açık/yüksek öncelikli talep."],
                   ["Daireler", "DevExpress: DX-DEMO-01 adlı boş daire oluşturuldu; 9. kayıt olarak listelendi."],
                   ["Sakinler", "10 sentetik sakinin liste ve daire ilişkisi görüntülendi."],
                   ["Arıza Talepleri", "12 kayıt, filtreler, seçili talebin açıklaması ve düzenleme formu görüntülendi."],
                   ["AI Sınıflandırma", "Mevcut asansör talebinde gerçek model önerisi: Asansör %100, Yüksek %90 (ekrandaki yuvarlanmış güven)."],
                   ["Raporlar", "DevExpress: 12 talep, 4 kayıtlı AI önerisi, 1 değiştirilen öneri; kategori kabul oranı %75. CSV kaydı başarılı."],
                   ["İletişim Rehberi", "10 sakin ve 1 bina yöneticisi aynı Person tabanlı listede; farklı rol açıklamaları."]]),
        ("caption", "Tablo 4. 31.12.2026 etkileşimli GUI gözlemleri. Gerçek ekran görüntüleri Ek A'dadır."),
        ("p", "AI ile Öner düğmesi yerel ML.NET modelini çağırır. Görüntülenen güven değerleri tek girdinin tahmin güvenidir, genel model doğruluğu değildir. Öneri kullanıcı kararı yerine geçmez. İstatistikler test verisindeki değişikliklerden etkilenir; ekranların çekildiği andaki değerlerdir."),
        ("p", "DevExpress ile daire ekleme, AI tahmini, rapor ekranı, CSV kaydı (12 veri satırı, 13 sütun, UTF-8 BOM) ve altı ana ekran doğrulandı. Sakin/talep CRUD işlemlerinin tamamı, silme ve durum geçişleri GUI üzerinden ayrıca doğrulanmadı; servis testleri ayrı kanıttır."),
    ]),
    ("7. Karşılaşılan Zorluklar ve Çözümler", [
        ("h2", "Teknik sorunlar ve tasarım kararları"),
        ("p", "Türkçe karakter duyarsız arama için SQLite'ın varsayılan ASCII davranışı yerine TextSearch ile normalleştirme ve küçük veri kümesinde bellek içi arama tercih edilmiştir. Telefon numarası PhoneNumber değer nesnesinde normalleştirilir ve doğrulanır. Birden fazla katmanda tekrar eden iş kuralları servislere ve Domain metotlarına taşınmıştır."),
        ("p", "AI tarafında ModelTrainer Türkçe metni kelime 1-gram ve karakter 4-gram özelliklerine dönüştürür, SDCA Maximum Entropy çok sınıflı eğitimi kullanır. İki model farklı etiket için eğitilir. Ayrılmış test kümesinde ölçüm alınır, ardından son model tüm veriyle yeniden eğitilir. Önceki belgelerde 292 etiketli örnek ve kategori %87,8, öncelik %63,3 doğruluk bildirilmiştir; bu ölçümler mevcut Windows ortamında yeniden üretilmemiştir. Küçük/sentetik veri gerçek dünyadaki başarımı garanti etmez."),
        ("h2", "Test ve ortam durumu"),
        ("table", [["Test projesi", "31.12.2026 güncel Windows testleri"],
                   ["Domain", "119"], ["Application", "87"], ["Infrastructure", "81"], ["AI", "92"],
                   ["Toplam", "379 / 379 başarılı"]]),
        ("caption", "Tablo 5. Güncel dört test projesinin Windows sonuçları; DevExpress GUI testi değildir."),
        ("p", "31.12.2026 tarihinde DevExpress 26.2.3 deneme lisansı ile güncel 10 proje restore/build başarılı: 0 hata, 1 beklenen DX1000 deneme uyarısı. Dört güncel test projesinde 379 test geçti; başarısız ve atlanan test yok. İzole DevExpress GUI testi, gerçek ML.NET tahmini ve 12 satırlık CSV dışa aktarma başarılı. DemoConsole senaryosu da daha önce başarıyla doğrulandı."),
    ]),
    ("8. Sonuç, GitHub Bağlantısı ve Kaynaklar", [
        ("p", "Bu proje, apartman kayıtlarının ve taleplerinin bir ilişkisel veritabanında yönetimini, yerel AI önerisini ve katmanlı bir C# tasarımını aynı çözümde birleştirir. OOP kavramları yalnızca tanım olarak kalmaz; veri modeli, iş kuralları ve raporlama servislerinde gerçek kod karşılıkları bulunur."),
        ("p", "Güncel çözüm resmi DevExpress deneme lisansı ile Windows'ta 0 hata ve 1 beklenen deneme uyarısıyla derlendi; 379 test başarılı. Gerçek DevExpress arayüzü, AI önerisi ve CSV dışa aktarma doğrulandı. Özel GitHub deposu mevcut. Visual Studio 2026 ve öğretim elemanı erişimi bekliyor."),
        ("h2", "GitHub bilgisi"),
        ("table", [["Alan", "Durum"], ["Yerel dal", "feat/apartment-management-oop-mvp"],
                   ["Geçmiş", "İlk 12 commit korunarak güncel geliştirme sürümü GitHub’a yüklendi."],
                   ["GitHub URL", "https://github.com/MoShbly/apartment-management-oop"],
                   ["Depo hedefi", "MoShbly/apartment-management-oop (Private, doğrulandı)"],
                   ["Öğretim elemanı erişimi", "MoShbly sahipliği API ile doğrulandı. Öğretim elemanının erişim daveti bekliyor."]]),
        ("caption", "Tablo 6. Güncel Git ve GitHub teslim durumu."),
        ("h2", "Öğrenme çıktıları"),
        ("p", "Projeyi sunmaya hazırlanırken nesne, kalıtım, kapsülleme, çok biçimlilik ve soyutlama ilişkileri; repository ve Unit of Work; yabancı anahtar ve migration; metin sınıflandırması, güven ve doğruluk ayrımı açıklanabilmelidir. Sonraki adımlar Visual Studio 2026 doğrulaması, öğretim elemanı erişimi ve canlı sunum provasıdır."),
    ]),
    ("8.1 Teknik Kaynaklar ve Yapay Zekâ Kullanımı", [
        ("h2", "Resmî teknik kaynaklar"),
        ("ref", "1. Microsoft Learn — Windows Forms Overview. https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview"),
        ("ref", "2. Microsoft Learn — SQLite EF Core Database Provider. https://learn.microsoft.com/en-us/ef/core/providers/sqlite"),
        ("ref", "3. Microsoft Learn — Migrations Overview. https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/"),
        ("ref", "4. Microsoft Learn — Overview of ML.NET. https://learn.microsoft.com/en-us/dotnet/machine-learning/overview"),
        ("ref", "5. DevExpress Documentation — WinForms Controls (entegrasyon kaynağı). https://docs.devexpress.com/WindowsForms/7874/winforms-controls"),
        ("ref", "6. GitHub Docs — About repositories (teslim hazırlığı). https://docs.github.com/en/repositories/creating-and-managing-repositories/about-repositories"),
        ("ref", "7. xUnit.net — Resmî site. https://xunit.net/"),
        ("p", "Dönem Projesi Föyü, Nesne Tabanlı Programlama, 4 sayfa, §2–8 (öğrenci tarafından sağlandı). Kaynak kodu: src/ApartmentManagement.Domain, Application, Infrastructure, AI ve Desktop; ilişkili migration, testler ve docs/ARCHITECTURE.md, docs/DATABASE.md, docs/AI_CLASSIFICATION.md, docs/TESTING.md."),
        ("h2", "Yapay zekâ kullanımı beyanı"),
        ("p", "Uygulamanın yapay zekâ bileşeni, ML.NET ile çalışan yerel kategori ve öncelik sınıflandırıcılarıdır. Bu, yazılım geliştirme sırasında kullanılan üretken AI araçlarından farklıdır. Yerel Git geçmişindeki Co-Authored-By kayıtları, önceki geliştirme ve dokümantasyonda Claude (Opus 5.5) katkısı olduğunu göstermektedir. Bu rapor ve sunum hazırlığı, ChatGPT/Codex tarafından mevcut kaynak kodun incelenmesiyle hazırlanmıştır; yapay zekâ katkısı saklanmamıştır. Proje, Muhammed Elşibli (220541609) tarafından sunulacaktır. Yalnızca doğrulanmış sonuçlar sunulmalıdır."),
    ]),
]

# Genuine window captures from the interactive test; preserve the original JPEG bytes.
captures = [
    ("01-dashboard.jpg", "Gösterge Paneli", "Şekil A.1. İzole test ortamının güncel özet değerleri: 9 daire, 10 sakin, 12 talep ve 7 açık talep. Kategori ve durum grafikleri gerçek kayıtlarla hesaplanır."),
    ("02-apartments.jpg", "Daireler", "Şekil A.2. Ekleme ve düzenleme testinde oluşturulan DEMO-TEST kaydı: arama sonucunda ikinci katta, boş durumunda görünür."),
    ("03-residents.jpg", "Sakinler", "Şekil A.3. Örnek sakinler ve daire eşleşmeleri. Ad, telefon ve e-posta bilgileri sentetiktir."),
    ("04-maintenance-requests.jpg", "Arıza Talepleri", "Şekil A.4. Talep listesi, filtre seçenekleri ve seçili kaydın açıklaması. AI önerisi ile kullanıcı kategorisinin ayrımı saklanır."),
    ("05-ai-classification.jpg", "Yapay Zekâ Önerisi", "Şekil A.5. Gerçek ML.NET tahmini: asansör arızası için Asansör (%100), Yüksek öncelik (%90). Ekrandaki yuvarlanmış güvenlerdir; genel doğruluk değildir."),
    ("06-reports.jpg", "Raporlar", "Şekil A.6. 12 talep, 4 AI önerisi, 2 değiştirilen öneri ve %50 kategori kabul oranı; bu izole veritabanının o andaki durumudur."),
    ("07-contacts.jpg", "İletişim Rehberi", "Şekil A.7. Person sınıfı üzerinden bina yöneticisi ve sakinler kendi rol tanımlarıyla aynı listede yer alır; çok biçimlilik örneği."),
]
captures.extend([
    ("08-devexpress-trial.jpg", "DevExpress deneme lisansı", "Şekil A.8. Resmi DevExpress 26.2.3 deneme bildirimi; geçerlilik tarihi 30.01.2027."),
    ("09-devexpress-dashboard.jpg", "DevExpress Gösterge Paneli", "Şekil A.9. DevExpress ChartControl ve özet kartları: başlangıçta 8 daire, 10 sakin, 12 talep, 7 açık talep."),
    ("10-devexpress-apartments.jpg", "DevExpress Daireler", "Şekil A.10. GridControl üzerinde DX-DEMO-01 adlı yeni daire kaydı; toplam 9 daire."),
    ("11-devexpress-requests.jpg", "DevExpress Arıza Talepleri", "Şekil A.11. Gerçek DevExpress talep listesi, filtreler ve örnek arıza kayıtları."),
    ("12-devexpress-ai.jpg", "DevExpress Yapay Zekâ Önerisi", "Şekil A.12. Var olan asansör talebinde ML.NET kategori Asansör (%100), öncelik Yüksek (%90); tek tahminin yuvarlanmış güveni."),
    ("13-devexpress-reports.jpg", "DevExpress Raporlar", "Şekil A.13. 12 talep, 4 AI önerisi, 1 değiştirilmiş öneri, %75 kabul ve 4 açık yüksek öncelikli talep. GUI üzerinden CSV kaydedildi."),
    ("14-devexpress-residents.jpg", "DevExpress Sakinler", "Şekil A.14. On sentetik sakin ve daire ilişkileri, GridControl üzerinde."),
    ("15-devexpress-contacts.jpg", "DevExpress İletişim Rehberi", "Şekil A.15. On sakin ve bina yöneticisinin rol tanımları aynı listede; çok biçimlilik örneği."),
])
for i, (filename, label, caption) in enumerate(captures, 1):
    pages.append((f"Ek A.{i} — {label}", [
        ("note", "Gerçek uygulama ekranı | " + ("Standart WinForms önizlemesi" if i <= 7 else "Resmi DevExpress deneme sürümü") + " | Sentetik test verileri"),
        ("image", filename), ("caption", caption),
    ]))

def jpeg_dimensions(data):
    assert data[:2] == b"\xff\xd8"
    i = 2
    while i < len(data):
        assert data[i] == 255
        while data[i] == 255: i += 1
        marker = data[i]; i += 1
        if marker in (0xC0, 0xC1, 0xC2):
            height, width = struct.unpack_from(">HH", data, i+3)
            assert data[i+7] == 3
            return width, height
        size = struct.unpack_from(">H", data, i)[0]; i += size
    raise ValueError("JPEG dimensions not found")

def image_info(filename):
    data=(OUT/"screenshots"/filename).read_bytes()
    return data, *jpeg_dimensions(data)

def wi(filename, idx):
    data, w, h = image_info(filename)
    cx = 5590000
    cy = round(cx*h/w)
    return f"""<w:p><w:pPr><w:jc w:val="center"/></w:pPr><w:r><w:drawing>
    <wp:inline distT="0" distB="0" distL="0" distR="0"><wp:extent cx="{cx}" cy="{cy}"/>
    <wp:docPr id="{idx}" name="{filename}"/><a:graphic><a:graphicData uri="http://schemas.openxmlformats.org/drawingml/2006/picture">
    <pic:pic><pic:nvPicPr><pic:cNvPr id="{idx}" name="{filename}"/><pic:cNvPicPr/></pic:nvPicPr>
    <pic:blipFill><a:blip r:embed="rId{idx+3}"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>
    <pic:spPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom></pic:spPr>
    </pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>"""

W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main"
def esc(s): return html.escape(str(s), quote=True)

def wp(s, style="Normal", align=None):
    return (f'<w:p><w:pPr><w:pStyle w:val="{style}"/>'
            + (f'<w:jc w:val="{align}"/>' if align else "") +
            f'</w:pPr><w:r><w:t xml:space="preserve">{esc(s)}</w:t></w:r></w:p>')

def wt(rows, kind):
    n = len(rows[0])
    width = 9500 // n
    if kind in ("table", "toc") and n == 2:
        widths = [3100, 6400] if kind == "table" else [8500, 1000]
    else:
        widths = [width] * n
    out = ['<w:tbl><w:tblPr><w:tblW w:w="9500" w:type="dxa"/>'
           '<w:tblBorders><w:top w:val="single" w:sz="5" w:color="CBD5E1"/>'
           '<w:left w:val="single" w:sz="5" w:color="CBD5E1"/>'
           '<w:bottom w:val="single" w:sz="5" w:color="CBD5E1"/>'
           '<w:right w:val="single" w:sz="5" w:color="CBD5E1"/>'
           '<w:insideH w:val="single" w:sz="5" w:color="CBD5E1"/>'
           '<w:insideV w:val="single" w:sz="5" w:color="CBD5E1"/></w:tblBorders>'
           '<w:tblCellMar><w:top w:w="75" w:type="dxa"/><w:left w:w="100" w:type="dxa"/>'
           '<w:bottom w:w="75" w:type="dxa"/><w:right w:w="100" w:type="dxa"/></w:tblCellMar>'
           '</w:tblPr><w:tblGrid>' + "".join(f'<w:gridCol w:w="{x}"/>' for x in widths) + '</w:tblGrid>']
    for i, row in enumerate(rows):
        header = i == 0 and kind != "toc"
        out.append("<w:tr><w:trPr><w:cantSplit/></w:trPr>")
        for j, val in enumerate(row):
            fill = "123047" if header else ("EAF0F4" if i % 2 else "FFFFFF")
            out.append(f'<w:tc><w:tcPr><w:tcW w:w="{widths[j]}" w:type="dxa"/><w:shd w:fill="{fill}"/></w:tcPr>'
                       + wp(val, "TableHead" if header else "TableText", "center" if kind == "diagram" else None) + '</w:tc>')
        out.append("</w:tr>")
    out.append("</w:tbl>")
    return "".join(out)

def style(id, name, size, color="223444", bold=False, before=0, after=110, align=None):
    return (f'<w:style w:type="paragraph" w:styleId="{id}"><w:name w:val="{name}"/>'
            f'<w:pPr><w:spacing w:before="{before}" w:after="{after}" w:line="290" w:lineRule="auto"/>'
            + (f'<w:jc w:val="{align}"/>' if align else "")
            + ('<w:outlineLvl w:val="0"/>' if id == "Heading1" else '<w:outlineLvl w:val="1"/>' if id == "Heading2" else "")
            + '</w:pPr><w:rPr><w:rFonts w:ascii="Arial" w:hAnsi="Arial" w:cs="Arial"/>'
            + f'<w:color w:val="{color}"/><w:sz w:val="{size*2}"/><w:szCs w:val="{size*2}"/>'
            + ("<w:b/>" if bold else "") + '</w:rPr></w:style>')

def docx():
    r = []
    image_names = []
    for i, (head, blocks) in enumerate(pages):
        if i:
            r.append('<w:p><w:r><w:br w:type="page"/></w:r></w:p>')
            r.append(wp(head, "ContentsHeading" if i==1 else "Heading1"))
        for k, v in blocks:
            if k == "toc":
                # A real TOC field with cached, readable entries. Word can recalculate.
                r.append('<w:p><w:r><w:fldChar w:fldCharType="begin"/></w:r>'
                         '<w:r><w:instrText xml:space="preserve"> TOC \\o "1-2" \\h \\z \\u </w:instrText></w:r>'
                         '<w:r><w:fldChar w:fldCharType="separate"/></w:r></w:p>')
                for name, pn in v:
                    r.append(f'<w:p><w:pPr><w:pStyle w:val="ContentsEntry"/><w:tabs><w:tab w:val="right" w:leader="dot" w:pos="9400"/></w:tabs></w:pPr><w:r><w:t>{esc(name)}</w:t><w:tab/><w:t>{pn}</w:t></w:r></w:p>')
                r.append('<w:p><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>')
            elif k in ("table", "diagram"): r.append(wt(v,k))
            elif k == "relations": r.extend(wp(x, "Relation") for x in v)
            elif k == "image":
                image_names.append(v); r.append(wi(v, len(image_names)))
            else:
                r.append(wp(v, {"p":"Normal","h2":"Heading2","caption":"Caption","note":"Note",
                                "cover":"Cover","title":"Title","subtitle":"Subtitle","ref":"Reference"}[k]))
    r.append('<w:sectPr><w:headerReference w:type="default" r:id="rId2"/><w:footerReference w:type="default" r:id="rId3"/>'
             '<w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1150" w:right="1180" w:bottom="1100" w:left="1180" w:header="500" w:footer="500"/></w:sectPr>')
    doc = f'<w:document xmlns:w="{W}" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:wp="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:pic="http://schemas.openxmlformats.org/drawingml/2006/picture"><w:body>{"".join(r)}</w:body></w:document>'
    st = f'<w:styles xmlns:w="{W}">' + "".join([
        style("Normal","Normal",11),style("Heading1","heading 1",19,"123047",True,0,220),
        style("ContentsHeading","Contents heading",19,"123047",True,0,220),
        style("ContentsEntry","Contents entry",11,"223444",False,70,110),
        style("Heading2","heading 2",13,"126F73",True,130,100),style("TableHead","Table Head",10,"FFFFFF",True,0,0),
        style("TableText","Table Text",10,"223444",False,0,0),style("Caption","Caption",9,"536579",False,70,120),
        style("Note","Note",10,"8A4C10",True,130,130),style("Relation","Relation",10,"126F73",True,40,40),
        style("Reference","Reference",9,"223444",False,0,85),style("Cover","Cover",13,"126F73",True,1100,320,"center"),
        style("Title","Title",26,"123047",True,100,280,"center"),style("Subtitle","Subtitle",15,"536579",False,0,450,"center"),
        style("Footer","Footer",9,"536579",False,0,0,"center")
    ]) + '</w:styles>'
    hdr = f'<w:hdr xmlns:w="{W}">' + wp("NESNE TABANLI PROGRAMLAMA  |  DÖNEM PROJESİ", "Footer") + '</w:hdr>'
    ftr = (f'<w:ftr xmlns:w="{W}"><w:p><w:pPr><w:pStyle w:val="Footer"/></w:pPr><w:r><w:t>Sayfa </w:t></w:r>'
           '<w:fldSimple w:instr="PAGE"><w:r><w:t>1</w:t></w:r></w:fldSimple></w:p></w:ftr>')
    relns = "http://schemas.openxmlformats.org/package/2006/relationships"
    officens = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/"
    files = {
        "[Content_Types].xml": '<?xml version="1.0" encoding="UTF-8"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Default Extension="jpg" ContentType="image/jpeg"/>' + "".join(
            f'<Override PartName="/word/{part}.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.{ctype}+xml"/>' for part,ctype in [("document","document.main"),("styles","styles"),("header1","header"),("footer1","footer")]) + "</Types>",
        "_rels/.rels": f'<Relationships xmlns="{relns}"><Relationship Id="rId1" Type="{officens}officeDocument" Target="word/document.xml"/></Relationships>',
        "word/_rels/document.xml.rels": f'<Relationships xmlns="{relns}"><Relationship Id="rId1" Type="{officens}styles" Target="styles.xml"/><Relationship Id="rId2" Type="{officens}header" Target="header1.xml"/><Relationship Id="rId3" Type="{officens}footer" Target="footer1.xml"/>' + "".join(f'<Relationship Id="rId{idx+4}" Type="{officens}image" Target="media/{name}"/>' for idx,name in enumerate(image_names)) + '</Relationships>',
        "word/document.xml": doc, "word/styles.xml": st, "word/header1.xml": hdr, "word/footer1.xml": ftr,
    }
    with zipfile.ZipFile(OUT / "Proje_Raporu.docx","w",zipfile.ZIP_DEFLATED) as z:
        for n,v in files.items():
            ET.fromstring(v)
            z.writestr(n,v.encode("utf-8"))
        for name in image_names: z.writestr("word/media/"+name,image_info(name)[0])

# Minimal PDF generator with embedded TrueType fonts and Unicode ToUnicode map.
class Font:
    def __init__(self, path):
        self.data = path.read_bytes()
        self.tabs = {}
        for i in range(self.u16(4)):
            p=12+16*i
            tag=self.data[p:p+4].decode("ascii")
            self.tabs[tag]=self.u32(p+8)
        h=self.tabs["head"]; self.units=self.u16(h+18)
        self.bbox=[self.s16(h+i) for i in (36,38,40,42)]
        hh=self.tabs["hhea"]; self.asc=self.s16(hh+4); self.desc=self.s16(hh+6)
        self.num_metrics=self.u16(hh+34)
        self.hm=self.tabs["hmtx"]
        cmap=self.tabs["cmap"]
        self.fmt=None
        for i in range(self.u16(cmap+2)):
            rec=cmap+4+i*8
            sub=cmap+self.u32(rec+4)
            if self.u16(sub)==4 and self.u16(rec)==3:
                self.fmt=sub
        assert self.fmt
        self.used=set()
    def u16(self,p): return struct.unpack_from(">H",self.data,p)[0]
    def s16(self,p): return struct.unpack_from(">h",self.data,p)[0]
    def u32(self,p): return struct.unpack_from(">I",self.data,p)[0]
    def gid(self,c):
        t=self.fmt; n=self.u16(t+6)//2
        e=t+14; s=e+2*n+2; d=s+2*n; r=d+2*n
        for i in range(n):
            if self.u16(s+2*i)<=c<=self.u16(e+2*i):
                ro=self.u16(r+2*i); delta=self.s16(d+2*i)
                if not ro:return (c+delta)&65535
                g=self.u16(r+2*i+ro+2*(c-self.u16(s+2*i)))
                return (g+delta)&65535 if g else 0
        return 0
    def width(self,c):
        g=self.gid(c); return round(self.u16(self.hm+4*min(g,self.num_metrics-1))*1000/self.units)
    def measure(self,s,size): return sum(self.width(ord(c)) for c in s)*size/1000
    def encode(self,s):
        for c in s:
            assert self.gid(ord(c)), f"Missing glyph: {c}"
            self.used.add(ord(c))
        return s.encode("utf-16-be").hex().upper()
    def wrap(self,s,size,maxw):
        lines=[]; current=""
        for word in s.split():
            candidate=(current+" "+word).strip()
            if self.measure(candidate,size)<=maxw: current=candidate; continue
            if current:lines.append(current)
            current=""
            for c in word:
                if self.measure(current+c,size)>maxw:
                    lines.append(current); current=""
                current+=c
        if current or not lines:lines.append(current)
        return lines

class PDF:
    def __init__(self):self.objs=[]
    def add(self,b=b""):self.objs.append(b.encode("ascii") if isinstance(b,str) else b);return len(self.objs)
    def set(self,i,b):self.objs[i-1]=b.encode("ascii") if isinstance(b,str) else b
    def stream(self,data,extras=""):
        if isinstance(data,str): data=data.encode("ascii")
        c=zlib.compress(data)
        return self.add(f"<< /Length {len(c)} /Filter /FlateDecode {extras} >>\nstream\n".encode()+c+b"\nendstream")
    def add_font(self,font,name):
        assert font.used
        f=self.stream(font.data,f"/Length1 {len(font.data)}")
        bb=" ".join(str(round(n*1000/font.units)) for n in font.bbox)
        desc=self.add(f"<< /Type /FontDescriptor /FontName /{name} /Flags 32 /FontBBox [{bb}] /ItalicAngle 0 /Ascent {round(font.asc*1000/font.units)} /Descent {round(font.desc*1000/font.units)} /CapHeight 700 /StemV 80 /FontFile2 {f} 0 R >>")
        mp=bytearray(2*(max(font.used)+1))
        for c in font.used:struct.pack_into(">H",mp,2*c,font.gid(c))
        cm=self.stream(bytes(mp))
        widths=" ".join(f"{c} [{font.width(c)}]" for c in sorted(font.used))
        cid=self.add(f"<< /Type /Font /Subtype /CIDFontType2 /BaseFont /{name} /CIDSystemInfo << /Registry (Adobe) /Ordering (Identity) /Supplement 0 >> /FontDescriptor {desc} 0 R /CIDToGIDMap {cm} 0 R /DW 1000 /W [{widths}] >>")
        lines=["/CIDInit /ProcSet findresource begin","12 dict begin","begincmap","/CIDSystemInfo << /Registry (Adobe) /Ordering (UCS) /Supplement 0 >> def","/CMapName /Adobe-Identity-UCS def","/CMapType 2 def","1 begincodespacerange","<0000> <FFFF>","endcodespacerange"]
        codes=sorted(font.used)
        for i in range(0,len(codes),100):
            block=codes[i:i+100]; lines.append(f"{len(block)} beginbfchar")
            lines.extend(f"<{c:04X}> <{c:04X}>" for c in block); lines.append("endbfchar")
        lines.extend(["endcmap","CMapName currentdict /CMap defineresource pop","end","end"])
        uni=self.stream("\n".join(lines))
        return self.add(f"<< /Type /Font /Subtype /Type0 /BaseFont /{name} /Encoding /Identity-H /DescendantFonts [{cid} 0 R] /ToUnicode {uni} 0 R >>")
    def save(self,path,root):
        data=bytearray(b"%PDF-1.4\n%\xe2\xe3\xcf\xd3\n"); positions=[0]
        for i,o in enumerate(self.objs,1):
            positions.append(len(data));data+=f"{i} 0 obj\n".encode()+o+b"\nendobj\n"
        x=len(data);data+=f"xref\n0 {len(positions)}\n0000000000 65535 f \n".encode()
        for p in positions[1:]:data+=f"{p:010} 00000 n \n".encode()
        data+=f"trailer\n<< /Size {len(positions)} /Root {root} 0 R >>\nstartxref\n{x}\n%%EOF\n".encode()
        path.write_bytes(data)

def pdf():
    pdf=PDF(); root=pdf.add(); group=pdf.add()
    fp=Path("C:/Windows/Fonts")
    fonts={"F1":Font(fp/"arial.ttf"),"F2":Font(fp/"arialbd.ttf")}
    W,H=595.28,841.89; L=56; CW=W-2*L
    streams=[]
    image_resources={}
    for idx,(filename,_,_) in enumerate(captures,1):
        data,w,h=image_info(filename)
        object_id=pdf.add(f"<< /Type /XObject /Subtype /Image /Width {w} /Height {h} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {len(data)} >>\nstream\n".encode()+data+b"\nendstream")
        image_resources[filename]=(f"Im{idx}",object_id,w,h)
    def color(s):return " ".join(f"{int(s[i:i+2],16)/255:.4f}" for i in (0,2,4))
    for num,(title,blocks) in enumerate(pages,1):
        ops=[]; y=H-77
        def rect(x,top,w,h,fill,stroke=None):
            ops.append(f"{color(fill)} rg {x:.2f} {top-h:.2f} {w:.2f} {h:.2f} re f")
            if stroke:ops.append(f"{color(stroke)} RG 0.45 w {x:.2f} {top-h:.2f} {w:.2f} {h:.2f} re S")
        def textline(s,x,baseline,size,f="F1",c="223444"):
            ops.append(f"BT /{f} {size} Tf {color(c)} rg 1 0 0 1 {x:.2f} {baseline:.2f} Tm <{fonts[f].encode(s)}> Tj ET")
        def para(s,size=11,f="F1",c="223444",lead=None,after=8,align=False,indent=0):
            nonlocal y
            lead=lead or size*1.36
            for line in fonts[f].wrap(s,size,CW-indent):
                x=L+indent if not align else (W-fonts[f].measure(line,size))/2
                textline(line,x,y-size,size,f,c);y-=lead
            y-=after
        rect(L,H-40,CW,2,"126F73")
        textline("NESNE TABANLI PROGRAMLAMA  |  DÖNEM PROJESİ",L,H-30,8,"F2","536579")
        textline(f"Sayfa {num} / {len(pages)}",L,30,9,"F1","536579")
        if num>1:para(title,20,"F2","123047",after=18)
        for k,v in blocks:
            if k in ("table","diagram","toc"):
                n=len(v[0])
                widths=([CW*.34,CW*.66] if k=="table" else [CW*.88,CW*.12] if k=="toc" else [CW/n]*n)
                for i,row in enumerate(v):
                    head=i==0 and k!="toc";f="F2" if head else "F1"; size=9.8
                    wrapped=[fonts[f].wrap(cell,size,w-14) for cell,w in zip(row,widths)]
                    h=max(len(x) for x in wrapped)*13.5+12
                    x=L
                    for w,lines in zip(widths,wrapped):
                        rect(x,y,w,h,"123047" if head else "EAF0F4" if i%2 else "FFFFFF","CBD5E1")
                        for j,line in enumerate(lines):
                            xx=x+7 if k!="diagram" else x+(w-fonts[f].measure(line,size))/2
                            textline(line,xx,y-8-size-j*13.5,size,f,"FFFFFF" if head else "223444")
                        x+=w
                    y-=h
                y-=7
            elif k=="relations":
                for item in v:para(item,10,"F2","126F73",after=3)
            elif k=="image":
                name,_,w,h=image_resources[v]
                iw=CW; ih=iw*h/w; y-=8
                ops.append(f"q {iw:.2f} 0 0 {ih:.2f} {L:.2f} {y-ih:.2f} cm /{name} Do Q")
                y-=ih+12
            elif k=="p":para(v)
            elif k=="h2":y-=7;para(v,13,"F2","126F73",after=7)
            elif k=="caption":para(v,9,"F1","536579",after=12)
            elif k=="note":para(v,10,"F2","8A4C10",after=12)
            elif k=="ref":para(v,9.2,after=6)
            elif k=="cover":y-=52;para(v,14,"F2","126F73",after=22,align=True)
            elif k=="title":para(v,28,"F2","123047",after=18,align=True)
            elif k=="subtitle":para(v,16,"F1","536579",after=24,align=True)
        assert y>53, f"Page {num} overflow: {y}"
        streams.append(pdf.stream("\n".join(ops)))
        print(f"PDF page {num}: bottom margin {y:.1f} pt")
    f1=pdf.add_font(fonts["F1"],"Arial");f2=pdf.add_font(fonts["F2"],"Arial-Bold")
    xobjects=" ".join(f"/{name} {oid} 0 R" for name,oid,_,_ in image_resources.values())
    kids=[pdf.add(f"<< /Type /Page /Parent {group} 0 R /MediaBox [0 0 {W} {H}] /Resources << /Font << /F1 {f1} 0 R /F2 {f2} 0 R >> /XObject << {xobjects} >> >> /Contents {s} 0 R >>") for s in streams]
    pdf.set(group,f"<< /Type /Pages /Count {len(kids)} /Kids [{' '.join(f'{k} 0 R' for k in kids)}] >>")
    pdf.set(root,f"<< /Type /Catalog /Pages {group} 0 R >>")
    pdf.save(OUT/"Proje_Raporu.pdf",root)

if __name__=="__main__":
    docx()
    pdf()
    with zipfile.ZipFile(OUT/"Proje_Raporu.docx") as z:
        assert z.testzip() is None
        for n in z.namelist():
            if not n.endswith(".jpg"): ET.fromstring(z.read(n))
    assert (OUT/"Proje_Raporu.pdf").read_bytes().endswith(b"%%EOF\n")
    print("DOCX package and PDF syntax checks passed.")
