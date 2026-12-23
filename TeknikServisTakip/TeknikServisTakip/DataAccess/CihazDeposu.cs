using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess;

public static class CihazDeposu
{
    private const string Secim = "SELECT Id, MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi FROM Cihazlar";

    /// <summary>Verilen bağlantı ve transaction içinde yeni cihaz ekler.</summary>
    internal static void Ekle(SqliteConnection baglanti, SqliteTransaction islem, Cihaz c)
    {
        // İŞ KURALI: aynı seri numarasıyla ikinci cihaz kaydedilemez.
        using var kontrol = Veritabani.Komut(baglanti,
            "SELECT COUNT(*) FROM Cihazlar WHERE SeriNo = $seri", ("$seri", c.SeriNo));
        kontrol.Transaction = islem;
        if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
            throw new InvalidOperationException(
                "Bu seri numarasıyla kayıtlı bir cihaz zaten var. Müşterinin 'Kayıtlı Cihaz' listesinden seçiniz.");

        using var komut = Veritabani.Komut(baglanti,
            @"INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi)
              VALUES ($musteri, $tur, $marka, $model, $seri, $ek);
              SELECT last_insert_rowid();",
            ("$musteri", c.MusteriId), ("$tur", c.TurAdi), ("$marka", c.Marka),
            ("$model", c.Model), ("$seri", c.SeriNo), ("$ek", c.EkBilgi));
        komut.Transaction = islem;
        c.Id = Convert.ToInt32(komut.ExecuteScalar());
    }

    // POLİMORFİZM: tek listede hem Bilgisayar hem Telefon nesneleri tutulur.
    public static List<Cihaz> Listele()
    {
        var liste = new List<Cihaz>();
        using var baglanti = Veritabani.BaglantiAc();
        using var komut = Veritabani.Komut(baglanti, Secim + " ORDER BY Marka, Model");
        using var o = komut.ExecuteReader();
        while (o.Read())
            liste.Add(Olustur(o));
        return liste;
    }

    private static Cihaz Olustur(SqliteDataReader o)
    {
        string tur = o.GetString(2);
        string marka = o.GetString(3), model = o.GetString(4), seri = o.GetString(5), ek = o.GetString(6);

        Cihaz cihaz;
        if (tur == nameof(CihazTuru.Bilgisayar))
        {
            string[] parcalar = ek.Split(';', 2); // "RAM;İşlemci"
            cihaz = new Bilgisayar(marka, model, seri, int.Parse(parcalar[0]), parcalar[1]);
        }
        else
        {
            cihaz = new Telefon(marka, model, seri, ek);
        }

        cihaz.Id = o.GetInt32(0);
        cihaz.MusteriId = o.GetInt32(1);
        return cihaz;
    }
}
