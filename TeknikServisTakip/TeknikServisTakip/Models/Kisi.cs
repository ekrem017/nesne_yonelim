using System.Diagnostics;

namespace TeknikServisTakip.Models;

/// <summary>Müşteri ve personelin ortak özelliklerini taşıyan temel sınıf.</summary>
public class Kisi
{
    // KAPSÜLLEME: alanlar private, erişim yalnızca property üzerinden.
    private string _adSoyad = "";
    private string _telefon = "";

    public int Id { get; set; }

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            // DOĞRULAMA: ad boş veya çok kısa olamaz.
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                throw new ArgumentException("Ad soyad en az 3 karakter olmalıdır.");
            _adSoyad = value.Trim();
        }
    }

    public string Telefon
    {
        get => _telefon;
        set
        {
            // DOĞRULAMA: boş, harfli veya "0000000000" gibi anlamsız numara kabul edilmez.
            string sade = (value ?? "").Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            bool gecerli = (sade.Length == 10 || sade.Length == 11)
                           && sade.All(char.IsAsciiDigit)
                           && sade.Distinct().Count() > 2;
            if (!gecerli)
                throw new ArgumentException("Geçerli bir telefon giriniz (10 veya 11 rakam). Örnek: 0532 123 45 67");
            _telefon = sade;
        }
    }

    // CONSTRUCTOR OVERLOADING: parametresiz ve parametreli iki constructor.
    public Kisi()
    {
        Debug.WriteLine("Kisi() çalıştı.");
    }

    public Kisi(string adSoyad, string telefon) : this() // CONSTRUCTOR CHAINING: this(...)
    {
        AdSoyad = adSoyad;
        Telefon = telefon;
    }

    public virtual string BilgiGetir() => $"{AdSoyad} - {Telefon}";

    public override string ToString() => AdSoyad; // ComboBox'ta görünen yazı
}
