# Rapor içeriği ve teslim kanıtı kontrol listesi

**Durum:** 30.12.2026 — kaynak koduna dayalı dürüst ön rapor. Raporun oluşturulması, masaüstü uygulamasının eksiksiz bitmesi anlamına gelmez.

## Sekiz zorunlu bölüm

- [x] Kapak: proje ve ders adı; kişisel bilgiler ve gerçek teslim tarihi öğrenci tarafından doldurulacak.
- [x] Özet ve projenin amacı.
- [x] Kullanılan teknolojiler: kaynak paket sürümleri; eksik kurulumlar ve DevExpress durumu ayrılmış.
- [x] Veritabanı tasarımı: gerçek migration ve üç iş tablosuna dayalı ER şeması.
- [x] Sınıf yapısı ve mimari: katman/bağımlılık çizimi, basitleştirilmiş UML ve gerçek OOP örnekleri.
- [ ] Ekran görüntüleri ile uygulamanın tanıtımı: metin ve ekran envanteri hazır; altı gerçek ekran görüntüsü henüz alınmadı.
- [x] Karşılaşılan zorluklar ve çözümler: Türkçe normalleştirme, mimari, model eğitimi, güncel SDK engeli ve geçmiş testlerin niteliği.
- [ ] Sonuç, GitHub bağlantısı ve kaynaklar: sonuç ve resmî teknik kaynaklar hazır; uzak depo URL'si yok.

## Dosyalar ve biçim

- [x] `Proje_Raporu.docx` — düzenlenebilir Office Open XML; başlık stilleri, TOC alanı, sayfa alanı, tablo/şekil başlıkları.
- [x] `Proje_Raporu.pdf` — aynı içerik verisinden üretilen 11 A4 sayfa; Unicode Arial yazı tipleri gömülü.
- [x] `generate_report.py` — iki biçim için aynı belge içeriği ve yeniden üretim kaynağı.
- [x] `Sunum_Plani_TR.md` — 13 dakikalık sunum ve demo adımları.
- [x] `Hoca_Sorulari_ve_Cevaplari_TR.md` — kod temelli 41 soru ve cevap.
- [x] `screenshots/README.md` — gerçek kanıt dosyaları için çekim planı.
- [x] Yapay zekâ katkı beyanı, gerçek Git kayıtlarıyla uyumlu.
- [x] Yapısal doğrulama: DOCX bütün ZIP girdileri ve XML öğeleri okunup doğrulandı; PDF sayfa sınırları ve dosya yapısı üretici tarafından kontrol edildi.
- [ ] Word açılış / sayfa düzeni doğrulaması: Word otomasyonu erişim engeliyle karşılaştı; Word'de açıp İçindekiler alanını güncellemek gerekir.

## Nihai raporun tamamlanabilmesi için

1. Öğrenci kapaktaki gerçek kimlik, üniversite, bölüm, hoca ve teslim tarihi alanlarını doldurmalı.
2. .NET 10 ve lisanslı/yetkili DevExpress ile başarılı restore/build/test ve Windows elle doğrulama gerçekleştirilmeli. Raporun eski test durumunu güncel gerçek çıktılarla değiştir.
3. Test veritabanı ile gerçek ekran görüntülerini çek, bölüm 6'ya yerleştir ve Türkçe şekil açıklamalarını güncelle.
4. Öğrenci hesabı ve depo onaylandıktan sonra gerçek GitHub bağlantısı/erişim durumu eklenmeli.
5. İçerik değişirse `generate_report.py` ile iki dosyayı yeniden üret veya Word'de düzenleyip PDF olarak yeniden dışa aktar; DOCX ve PDF içeriği tutarlı olmalı.
6. Nihai DOCX ve PDF'nin tüm sayfalarını açıp başlık, kenar boşluğu, diyagram, içindekiler, sayfa numarası ve okunabilirlik kontrolünü tamamla.
