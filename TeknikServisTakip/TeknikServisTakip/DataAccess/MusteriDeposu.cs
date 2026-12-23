using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess;

public static class MusteriDeposu
{
    public static void Ekle(Musteri m)
    {
        using var baglanti = Veritabani.BaglantiAc(); // using: bağlantı otomatik kapanır
        using var komut = Veritabani.Komut(baglanti,
            @"INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres)
              VALUES ($ad, $tel, $eposta, $adres);
              SELECT last_insert_rowid();",
            ("$ad", m.AdSoyad), ("$tel", m.Telefon), ("$eposta", m.Eposta), ("$adres", m.Adres));
        m.Id = Convert.ToInt32(komut.ExecuteScalar());
    }

    public static List<Musteri> Listele()
    {
        var liste = new List<Musteri>();
        using var baglanti = Veritabani.BaglantiAc();
        using var komut = Veritabani.Komut(baglanti,
            "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY AdSoyad");
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            liste.Add(new Musteri(o.GetString(1), o.GetString(2), o.GetString(3), o.GetString(4))
            {
                Id = o.GetInt32(0)
            });
        }
        return liste;
    }
}
