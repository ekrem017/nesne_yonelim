using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess;

public static class PersonelDeposu
{
    public static void Ekle(Personel p)
    {
        using var baglanti = Veritabani.BaglantiAc();

        using var kontrol = Veritabani.Komut(baglanti,
            "SELECT COUNT(*) FROM Personeller WHERE PersonelNo = $no", ("$no", p.PersonelNo));
        if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Bu personel numarası zaten kayıtlı.");

        using var komut = Veritabani.Komut(baglanti,
            @"INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
              VALUES ($ad, $tel, $no, $uzmanlik);
              SELECT last_insert_rowid();",
            ("$ad", p.AdSoyad), ("$tel", p.Telefon), ("$no", p.PersonelNo), ("$uzmanlik", p.Uzmanlik));
        p.Id = Convert.ToInt32(komut.ExecuteScalar());
    }

    public static List<Personel> Listele()
    {
        var liste = new List<Personel>();
        using var baglanti = Veritabani.BaglantiAc();
        using var komut = Veritabani.Komut(baglanti,
            "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY AdSoyad");
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            liste.Add(new Personel(o.GetString(1), o.GetString(2), o.GetString(3), o.GetString(4))
            {
                Id = o.GetInt32(0)
            });
        }
        return liste;
    }
}
