using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyon.Data;
using KutuphaneOtomasyon.Models;

namespace KutuphaneOtomasyon.Services
{
    public class OduncServis
    {
        // Bir üye aynı anda en fazla bu kadar kitap taşıyabilir
        public const int MaxAktifOdunc = 5;

        public OduncServis()
        {
        }

        // Combobox için: stokta olan kitaplar
        public DataTable MevcutKitaplar()
        {
            return Veritabani.Tablo(
                @"SELECT Id, Ad + N' - ' + Yazar + N' (Stok: ' + CAST(Stok AS NVARCHAR(10)) + N')' AS Gorunen
                  FROM Kitaplar WHERE Stok > 0 ORDER BY Ad");
        }

        // Combobox için: üyeler
        public DataTable Uyeler()
        {
            return Veritabani.Tablo("SELECT Id, AdSoyad FROM Uyeler ORDER BY AdSoyad");
        }

        public void OduncVer(Odunc o)
        {
            object ayni = Veritabani.Skaler(
                "SELECT COUNT(*) FROM Oduncler WHERE KitapId=@k AND UyeId=@u AND IadeTarihi IS NULL",
                new SqlParameter("@k", o.KitapId), new SqlParameter("@u", o.UyeId));
            if (Convert.ToInt32(ayni) > 0)
                throw new InvalidOperationException("Bu üye bu kitabı zaten ödünç almış ve henüz iade etmemiş.");

            object aktif = Veritabani.Skaler(
                "SELECT COUNT(*) FROM Oduncler WHERE UyeId=@u AND IadeTarihi IS NULL",
                new SqlParameter("@u", o.UyeId));
            if (Convert.ToInt32(aktif) >= MaxAktifOdunc)
                throw new InvalidOperationException(
                    "Bir üye aynı anda en fazla " + MaxAktifOdunc + " kitap ödünç alabilir.");

            // Stok düşme + ödünç kaydı tek işlemde (transaction) yapılır
            const string sql = @"
BEGIN TRANSACTION;
UPDATE Kitaplar SET Stok = Stok - 1 WHERE Id = @k AND Stok > 0;
IF @@ROWCOUNT = 0
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'Kitap stokta yok.', 16, 1);
    RETURN;
END
INSERT INTO Oduncler (KitapId, UyeId, OduncTarihi, SonTeslimTarihi) VALUES (@k, @u, @o, @s);
COMMIT TRANSACTION;";

            Veritabani.Calistir(sql,
                new SqlParameter("@k", o.KitapId),
                new SqlParameter("@u", o.UyeId),
                new SqlParameter("@o", o.OduncTarihi),
                new SqlParameter("@s", o.SonTeslimTarihi));
        }

        public void IadeAl(int oduncId)
        {
            const string sql = @"
BEGIN TRANSACTION;
UPDATE Oduncler SET IadeTarihi = @t WHERE Id = @id AND IadeTarihi IS NULL;
IF @@ROWCOUNT = 1
    UPDATE Kitaplar SET Stok = Stok + 1 WHERE Id = (SELECT KitapId FROM Oduncler WHERE Id = @id);
COMMIT TRANSACTION;";

            Veritabani.Calistir(sql,
                new SqlParameter("@t", DateTime.Now),
                new SqlParameter("@id", oduncId));
        }

        public DataTable OduncListesi(bool sadeceIadeEdilmeyenler)
        {
            return Veritabani.Tablo(
                @"SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, o.OduncTarihi, o.SonTeslimTarihi, o.IadeTarihi,
                         CASE WHEN o.IadeTarihi IS NOT NULL THEN N'İade Edildi'
                              WHEN o.SonTeslimTarihi < GETDATE() THEN N'GECİKMİŞ'
                              ELSE N'Ödünçte' END AS Durum
                  FROM Oduncler o
                  JOIN Kitaplar k ON k.Id = o.KitapId
                  JOIN Uyeler u ON u.Id = o.UyeId
                  WHERE (@sadece = 0 OR o.IadeTarihi IS NULL)
                  ORDER BY o.OduncTarihi DESC",
                new SqlParameter("@sadece", sadeceIadeEdilmeyenler));
        }
    }
}
