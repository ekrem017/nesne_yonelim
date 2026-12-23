using System.Globalization;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess;

public static class IsEmriDeposu
{
    /// <summary>
    /// İş emrini kaydeder. Cihaz yeniyse (Id = 0) önce cihaz eklenir.
    /// Transaction sayesinde ikisinden biri başarısız olursa hiçbiri kaydedilmez.
    /// </summary>
    public static void Ekle(IsEmri e)
    {
        using var baglanti = Veritabani.BaglantiAc();
        using var islem = baglanti.BeginTransaction();

        bool yeniCihaz = e.Cihaz.Id == 0;
        try
        {
            if (yeniCihaz)
            {
                e.Cihaz.MusteriId = e.Musteri.Id;
                CihazDeposu.Ekle(baglanti, islem, e.Cihaz);
            }

            using var komut = Veritabani.Komut(baglanti,
                @"INSERT INTO IsEmirleri
                    (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                  VALUES ($cihaz, $personel, $ariza, $durum, $tarih, $ucret, $yapilan);
                  SELECT last_insert_rowid();",
                ("$cihaz", e.Cihaz.Id), ("$personel", e.Personel.Id), ("$ariza", e.ArizaAciklamasi),
                ("$durum", e.Durum.Metin()),
                ("$tarih", e.TeslimTarihi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                ("$ucret", e.TahminiUcret), ("$yapilan", e.YapilanIslem));
            komut.Transaction = islem;
            e.Id = Convert.ToInt32(komut.ExecuteScalar());

            islem.Commit();
        }
        catch
        {
            if (yeniCihaz) e.Cihaz.Id = 0; // geri alınan kaydın Id'si kalmasın
            throw;
        }
    }

    public static List<IsEmri> Listele()
    {
        Dictionary<int, Musteri> musteriler = MusteriDeposu.Listele().ToDictionary(m => m.Id);
        Dictionary<int, Personel> personeller = PersonelDeposu.Listele().ToDictionary(p => p.Id);
        Dictionary<int, Cihaz> cihazlar = CihazDeposu.Listele().ToDictionary(c => c.Id);

        var liste = new List<IsEmri>();
        using var baglanti = Veritabani.BaglantiAc();
        using var komut = Veritabani.Komut(baglanti,
            @"SELECT Id, CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem
              FROM IsEmirleri ORDER BY Id DESC");
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            Cihaz cihaz = cihazlar[o.GetInt32(1)];
            var emir = new IsEmri(musteriler[cihaz.MusteriId], cihaz, personeller[o.GetInt32(2)],
                o.GetString(3), o.GetDecimal(6))
            {
                Id = o.GetInt32(0),
                TeslimTarihi = DateTime.ParseExact(o.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
            emir.KayittanYukle(IsDurumuYardimcisi.Coz(o.GetString(4)), o.GetString(7));
            liste.Add(emir);
        }
        return liste;
    }

    public static void DurumGuncelle(IsEmri e)
    {
        using var baglanti = Veritabani.BaglantiAc();
        using var komut = Veritabani.Komut(baglanti,
            "UPDATE IsEmirleri SET Durum = $durum, YapilanIslem = $yapilan WHERE Id = $id",
            ("$durum", e.Durum.Metin()), ("$yapilan", e.YapilanIslem), ("$id", e.Id));
        komut.ExecuteNonQuery();
    }
}
