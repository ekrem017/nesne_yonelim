# Kütüphane Otomasyonu (C# Windows Forms)

## Çalıştırma
1. `KutuphaneOtomasyon.csproj` dosyasını Visual Studio ile aç.
2. F5 ile çalıştır. Veritabanı (`KutuphaneDB`) ve tablolar ilk açılışta otomatik oluşur.
   - Veritabanı: SQL Server LocalDB (Visual Studio ile birlikte gelir, ayrıca kurulum gerekmez).
   - Örnek 3 kitap ve 2 üye otomatik eklenir.

> Proje .NET Framework 4.8 hedefler. Kendi projene eklemek istersen `Models`, `Data`, `Services`, `Forms`
> klasörlerini kopyala, `Program.cs` içeriğini kendi `Program.cs` dosyana taşı.
> Projen .NET 6/7/8 ise NuGet'ten `System.Data.SqlClient` paketini kur.

## Tablolar (3 adet)
| Tablo | Alanlar |
|---|---|
| Kitaplar | Id, Ad, Yazar, Kategori, BasimYili, Stok |
| Uyeler | Id, AdSoyad, Telefon, Email, KayitTarihi |
| Oduncler | Id, KitapId (FK), UyeId (FK), OduncTarihi, SonTeslimTarihi, IadeTarihi |

## Formlar (5 adet)
- **AnaForm**: menü + özet bilgi (kitap / üye / ödünçte / geciken sayısı)
- **KitapForm**: ekle, güncelle, sil, arama
- **UyeForm**: üye kayıt, güncelle, sil, arama
- **OduncForm**: ödünç verme, iade alma (stok otomatik güncellenir)
- **RaporForm**: filtreli raporlar (tarih aralığı, metin, durum)
  - Ödünç Geçmişi
  - **En Çok Ödünç Alınan Kitaplar**
  - En Aktif Üyeler
  - Geciken İadeler

## Sınıf / nesne / constructor
- `Models/Kitap.cs`, `Uye.cs`, `Odunc.cs`: birden fazla constructor (boş, parametreli, `this(...)` zincirleme)
- `Services/*Servis.cs`: iş mantığı sınıfları, formlara constructor ile verilir (`new KitapForm(kitapServis)`)
- `Data/Veritabani.cs`: bağlantı ve ortak SQL metotları

## İş kuralları
- Stokta olmayan kitap ödünç verilemez.
- Bir üye aynı kitabı iade etmeden tekrar alamaz.
- Bir üye aynı anda en fazla 5 kitap alabilir (`OduncServis.MaxAktifOdunc`).
- Ödünç geçmişi olan kitap / üye silinemez.
- Süresi geçen ödünçler listelerde kırmızı gösterilir.
