namespace TeknikServisTakip.Models;

public class Bilgisayar : Cihaz, IBakimYapilabilir
{
    private int _ram;

    /// <summary>GB cinsinden RAM. Zorunludur.</summary>
    public int Ram
    {
        get => _ram;
        set
        {
            if (value < 1 || value > 1024)
                throw new ArgumentException("Bilgisayar için RAM zorunludur (1-1024 GB).");
            _ram = value;
        }
    }

    public string Islemci { get; set; } = "";

    public override string TurAdi => nameof(CihazTuru.Bilgisayar);
    public override string EkBilgi => $"{Ram};{Islemci}";

    public Bilgisayar() : base() { }

    public Bilgisayar(string marka, string model, string seriNo, int ram, string islemci)
        : base(marka, model, seriNo)
    {
        Ram = ram;
        Islemci = (islemci ?? "").Trim();
    }

    public override string BilgiGetir() => $"{base.BilgiGetir()} | RAM: {Ram} GB | İşlemci: {Islemci}";

    public string BakimOnerisi() => "Fan temizliği, termal macun yenileme ve disk sağlık kontrolü.";
}
