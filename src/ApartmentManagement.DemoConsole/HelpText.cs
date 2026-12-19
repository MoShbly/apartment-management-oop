namespace ApartmentManagement.DemoConsole;

/// <summary>"help" komutunun çıktısı.</summary>
public static class HelpText
{
    public static void Print()
    {
        Console.WriteLine("""
            Yapay Zeka Destekli Apartman Arıza ve Talep Takip Sistemi — Demo Konsolu

            Kullanım:
              dotnet run --project src/ApartmentManagement.DemoConsole -- [genel seçenekler] <komut> [argümanlar]

            Genel seçenekler:
              --db <dosya.db>       Farklı bir SQLite dosyası kullan (varsayılan: LocalAppData/ApartmentManagement/apartment_management.db)
              --models <klasör>     ML model klasörü (varsayılan: LocalAppData/ApartmentManagement/MLModels)

            Komutlar:
              init                  Veritabanını oluştur/güncelle (migration) ve boşsa örnek verileri ekle
              dashboard             Gösterge paneli özet sayıları
              apartments [--search metin]   Daire listesi
              residents  [--search metin]   Sakin listesi
              requests [--category X] [--priority Y] [--status Z] [--search metin]
                                    Talep listesi ve filtreleme (X/Y/Z: İngilizce veya Türkçe ad, örn. Elevator / Asansör)
              contacts [--search metin]     İletişim rehberi (sakin + bina yöneticisi, polimorfik rol)
              classify "<metin>"    Yapay zekâ ile kategori/öncelik önerisi
              train                 ML modellerini yeniden eğit ve metrikleri göster
              report                Kategori/öncelik/durum raporu ve AI kabul oranı
              export-csv <yol.csv> [filtreler]  Talepleri CSV (UTF-8 BOM) olarak dışa aktar
              demo                  Uçtan uca senaryolu gösterim (kendi kayıtlarını sonunda siler)
              help                  Bu yardım metni

            Örnekler:
              dotnet run --project src/ApartmentManagement.DemoConsole -- init
              dotnet run --project src/ApartmentManagement.DemoConsole -- classify "Mutfak lavabosu tıkandı"
              dotnet run --project src/ApartmentManagement.DemoConsole -- requests --status Beklemede --priority High
              dotnet run --project src/ApartmentManagement.DemoConsole -- --db ./demo.db demo

            Çıkış kodları: 0 başarılı, 1 iş kuralı/doğrulama hatası, 2 kullanım hatası, 3 beklenmeyen hata.
            """);
    }
}
