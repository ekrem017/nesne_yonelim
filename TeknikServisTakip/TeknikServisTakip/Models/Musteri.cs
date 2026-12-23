namespace TeknikServisTakip.Models;

/// <summary>KALITIM: Musteri, Kisi sınıfından türer.</summary>
public class Musteri : Kisi
{
    private string _eposta = "";

    public string Eposta
    {
        get => _eposta;
        set
        {
            string metin = (value ?? "").Trim();
            // E-posta isteğe bağlı; yazıldıysa biçimi doğru olmalı.
            if (metin.Length > 0 && (!metin.Contains('@') || !metin.Contains('.') || metin.Contains(' ')))
                throw new ArgumentException("E-posta adresi geçersiz.");
            _eposta = metin;
        }
    }

    public string Adres { get; set; } = "";

    public Musteri() : base() { }

    public Musteri(string adSoyad, string telefon, string eposta, string adres)
        : base(adSoyad, telefon) // temel sınıfın constructor'ı
    {
        Eposta = eposta;
        Adres = (adres ?? "").Trim();
    }

    public override string BilgiGetir() => $"Müşteri: {base.BilgiGetir()} - {Eposta}";
}
