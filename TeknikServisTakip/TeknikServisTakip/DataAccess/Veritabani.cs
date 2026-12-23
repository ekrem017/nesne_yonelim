using System.Reflection;
using Microsoft.Data.Sqlite;

namespace TeknikServisTakip.DataAccess;

/// <summary>Bağlantı kodu yalnızca bu sınıfta bulunur.</summary>
public static class Veritabani
{
    // Veritabanı dosyası .exe ile aynı klasörde oluşur.
    public static string DosyaYolu { get; set; } = Path.Combine(AppContext.BaseDirectory, "teknikservis.db");

    public static SqliteConnection BaglantiAc()
    {
        var baglanti = new SqliteConnection($"Data Source={DosyaYolu};Foreign Keys=True");
        baglanti.Open();
        return baglanti;
    }

    /// <summary>Parametreli komut oluşturur. Kullanıcı girdisi SQL metnine eklenmez.</summary>
    public static SqliteCommand Komut(SqliteConnection baglanti, string sql, params (string Ad, object Deger)[] parametreler)
    {
        SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = sql;
        foreach (var (ad, deger) in parametreler)
            komut.Parameters.AddWithValue(ad, deger);
        return komut;
    }

    /// <summary>Tablolar yoksa oluşturur.</summary>
    public static void Hazirla()
    {
        using Stream akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("Veritabani.sql");
        using var okuyucu = new StreamReader(akis);
        using var baglanti = BaglantiAc();
        using var komut = Komut(baglanti, okuyucu.ReadToEnd());
        komut.ExecuteNonQuery();
    }
}
