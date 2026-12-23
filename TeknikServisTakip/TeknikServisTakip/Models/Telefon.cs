namespace TeknikServisTakip.Models;

/// <summary>Telefon CİHAZI. (Kisi.Telefon ise telefon numarasıdır.)</summary>
public class Telefon : Cihaz, IBakimYapilabilir
{
    private string _isletimSistemi = "";

    public string IsletimSistemi
    {
        get => _isletimSistemi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Telefon için işletim sistemi zorunludur.");
            _isletimSistemi = value.Trim();
        }
    }

    public override string TurAdi => nameof(CihazTuru.Telefon);
    public override string EkBilgi => IsletimSistemi;

    public Telefon() : base() { }

    public Telefon(string marka, string model, string seriNo, string isletimSistemi)
        : base(marka, model, seriNo)
    {
        IsletimSistemi = isletimSistemi;
    }

    public override string BilgiGetir() => $"{base.BilgiGetir()} | İşletim Sistemi: {IsletimSistemi}";

    public string BakimOnerisi() => "Batarya sağlığı kontrolü, şarj soketi temizliği ve yazılım güncellemesi.";
}
