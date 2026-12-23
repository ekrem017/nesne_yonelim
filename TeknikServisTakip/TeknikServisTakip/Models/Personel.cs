namespace TeknikServisTakip.Models;

public class Personel : Kisi
{
    private string _personelNo = "";

    public string PersonelNo
    {
        get => _personelNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Personel numarası boş olamaz.");
            _personelNo = value.Trim().ToUpperInvariant();
        }
    }

    public string Uzmanlik { get; set; } = "";

    public Personel() : base() { }

    public Personel(string adSoyad, string telefon, string personelNo, string uzmanlik)
        : base(adSoyad, telefon)
    {
        PersonelNo = personelNo;
        Uzmanlik = (uzmanlik ?? "").Trim();
    }

    public override string BilgiGetir() => $"Personel {PersonelNo}: {base.BilgiGetir()} ({Uzmanlik})";
}
