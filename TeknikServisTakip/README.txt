AKILLI TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ
==============================================

NASIL ÇALIŞTIRILIR
------------------
1. Visual Studio 2022 veya üzeri, ".NET masaüstü geliştirme" iş yükü kurulu olmalıdır.
2. TeknikServisTakip.sln dosyasını açın.
3. İlk derlemede NuGet, Microsoft.Data.Sqlite paketini indirir (internet gerekir).
4. F5 ile çalıştırın.

VERİTABANI
----------
SQLite. Kurulum gerekmez: teknikservis.db dosyası ilk açılışta .exe ile aynı klasörde
(TeknikServisTakip\bin\Debug\net8.0-windows\) oluşur.
Oluşturma scripti: TeknikServisTakip\DataAccess\Veritabani.sql
İlk açılışta iki örnek personel eklenir.

Tablolar: Musteriler, Personeller, Cihazlar, IsEmirleri
İlişkiler: Cihazlar.MusteriId -> Musteriler, IsEmirleri.CihazId -> Cihazlar,
           IsEmirleri.PersonelId -> Personeller

KATMANLAR
---------
Models      : sınıflar, enum, interface, iş kuralları
DataAccess  : veritabanı bağlantısı ve parametreli SQL sorguları
Forms       : WinForms ekranları

SINIFLAR VE KALITIM
-------------------
Kisi -> Musteri, Personel
Cihaz -> Bilgisayar, Telefon   (ikisi de IBakimYapilabilir arayüzünü uygular)
IsEmri : Musteri + Cihaz + Personel nesnelerini birlikte kullanır
Enum   : CihazTuru, IsDurumu

OOP KAVRAMLARI NEREDE
---------------------
Kapsülleme            : Kisi, Cihaz, Bilgisayar, Telefon, IsEmri (private alan + property)
Veri gizleme          : Cihaz.SeriNo (private set), IsEmri.Durum (private set)
Doğrulama             : AdSoyad, Telefon, SeriNo, Ram, ArizaAciklamasi, TahminiUcret
Constructor overload  : Kisi(), Kisi(adSoyad, telefon)
this(...) / base(...) : Kisi, Cihaz / Musteri, Personel, Bilgisayar, Telefon
virtual / override    : BilgiGetir()
Polimorfizm           : CihazDeposu.Listele() -> List<Cihaz>; İş Emri Takip > Tüm Cihaz Bilgileri
Finalizer             : Cihaz.~Cihaz() (yalnızca eğitim amaçlı)
using / Dispose       : DataAccess içindeki bütün bağlantılar

KULLANIM
--------
1. Müşteri Yönetimi'nden müşteri ekleyin.
2. Yeni İş Emri ekranında müşteri, cihaz ve personel seçip kaydedin.
   Daha önce gelen cihaz için "Kayıtlı Cihaz" listesini kullanın.
3. İş Emri Takip ekranında satır seçip durumu güncelleyin.

Not: Tamamlanan iş emri kapanır; başka bir duruma alınamaz.
