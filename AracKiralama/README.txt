PROJE ADI: C# WinForms Kalıtım ve Veritabanı Entegrasyonlu Araç Kiralama Otomasyonu

1. VERİTABANI KURULUMU
- Kullanılan Sunucu: SQL Server (Varsayılan örnek: Server=.)
- Veritabanı Adı: AracKiralamaDB
- Kurulum: Klasör içerisindeki "AracKiralamaDB.sql" dosyasını SQL Server Management Studio (SSMS) üzerinde açıp Execute (F5) ile çalıştırınız.

2. BAĞLANTI AYARI
- Form1.cs içerisindeki bağlantı cümlesi:
  Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;
- Eğer bilgisayarınızda SQL Server Express kuruluysa "Server=." kısmını "Server=.\SQLEXPRESS" olarak güncelleyiniz.

3. PROJE DOSYALARI
- AracKiralamaOtomasyonu.sln : Visual Studio Solution dosyası
- Arac.cs : Ana sınıf (marka, model, renk, uretimYili, gunlukUcret, AracBilgiGetir)
- Otomobil.cs : Arac sınıfından türeyen alt sınıf (kapiSayisi, yakitTuru, vitesTuru, KiralamaUcretiHesapla)
- Kamyon.cs : Arac sınıfından türeyen ikinci alt sınıf (yukKapasitesi)
- Form1.cs & Form1.Designer.cs : WinForms arayüzü ve veritabanı işlemleri
