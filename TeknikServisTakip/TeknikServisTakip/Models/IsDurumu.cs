namespace TeknikServisTakip.Models;

/// <summary>ENUM: iş emrinin alabileceği durumlar.</summary>
public enum IsDurumu
{
    Bekliyor,
    Inceleniyor,
    ParcaBekliyor,
    Tamamlandi
}

public static class IsDurumuYardimcisi
{
    /// <summary>Ekranda ve veritabanında kullanılan Türkçe karşılık.</summary>
    public static string Metin(this IsDurumu durum) => durum switch
    {
        IsDurumu.Bekliyor => "Bekliyor",
        IsDurumu.Inceleniyor => "İnceleniyor",
        IsDurumu.ParcaBekliyor => "Parça Bekliyor",
        IsDurumu.Tamamlandi => "Tamamlandı",
        _ => throw new ArgumentOutOfRangeException(nameof(durum))
    };

    public static IsDurumu Coz(string metin) =>
        Enum.GetValues<IsDurumu>().First(d => d.Metin() == metin);
}
