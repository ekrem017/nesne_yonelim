using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyon.Data;

namespace KutuphaneOtomasyon.Services
{
    public class RaporServis
    {
        public RaporServis()
        {
        }

        // Ana formdaki özet satırı
        public string OzetMetni()
        {
            DataTable dt = Veritabani.Tablo(
                @"SELECT (SELECT COUNT(*) FROM Kitaplar) AS Kitap,
                         (SELECT COUNT(*) FROM Uyeler) AS Uye,
                         (SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL) AS Odunc,
                         (SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL AND SonTeslimTarihi < GETDATE()) AS Geciken");
            DataRow r = dt.Rows[0];
            return string.Format("Kitap: {0}   |   Üye: {1}   |   Ödünçte: {2}   |   Geciken: {3}",
                r["Kitap"], r["Uye"], r["Odunc"], r["Geciken"]);
        }

        // Rapor 1: Ödünç geçmişi (tarih aralığı + metin + durum filtresi)
        public DataTable OduncGecmisi(DateTime bas, DateTime bit, string metin, string durum)
        {
            return Veritabani.Tablo(
                @"SELECT k.Ad AS Kitap, u.AdSoyad AS Uye, o.OduncTarihi, o.SonTeslimTarihi, o.IadeTarihi,
                         CASE WHEN o.IadeTarihi IS NOT NULL THEN N'İade Edildi'
                              WHEN o.SonTeslimTarihi < GETDATE() THEN N'GECİKMİŞ'
                              ELSE N'Ödünçte' END AS Durum
                  FROM Oduncler o
                  JOIN Kitaplar k ON k.Id = o.KitapId
                  JOIN Uyeler u ON u.Id = o.UyeId
                  WHERE o.OduncTarihi >= @bas AND o.OduncTarihi < @bit
                    AND (k.Ad LIKE @m OR k.Yazar LIKE @m OR u.AdSoyad LIKE @m)
                    AND (@durum = N'Tümü'
                         OR (@durum = N'İade Edilmedi' AND o.IadeTarihi IS NULL)
                         OR (@durum = N'İade Edildi'   AND o.IadeTarihi IS NOT NULL)
                         OR (@durum = N'Geciken'       AND o.IadeTarihi IS NULL AND o.SonTeslimTarihi < GETDATE()))
                  ORDER BY o.OduncTarihi DESC",
                new SqlParameter("@bas", bas.Date),
                new SqlParameter("@bit", bit.Date.AddDays(1)),
                new SqlParameter("@m", "%" + metin + "%"),
                new SqlParameter("@durum", durum));
        }

        // Rapor 2: En çok ödünç alınan kitaplar
        public DataTable EnCokOduncAlinanKitaplar(DateTime bas, DateTime bit, string metin, int adet)
        {
            return Veritabani.Tablo(
                @"SELECT TOP (@adet) k.Ad AS Kitap, k.Yazar, k.Kategori, COUNT(*) AS OduncSayisi
                  FROM Oduncler o
                  JOIN Kitaplar k ON k.Id = o.KitapId
                  WHERE o.OduncTarihi >= @bas AND o.OduncTarihi < @bit
                    AND (k.Ad LIKE @m OR k.Yazar LIKE @m OR k.Kategori LIKE @m)
                  GROUP BY k.Id, k.Ad, k.Yazar, k.Kategori
                  ORDER BY COUNT(*) DESC, k.Ad",
                new SqlParameter("@adet", adet),
                new SqlParameter("@bas", bas.Date),
                new SqlParameter("@bit", bit.Date.AddDays(1)),
                new SqlParameter("@m", "%" + metin + "%"));
        }

        // Rapor 3: En çok kitap ödünç alan üyeler
        public DataTable EnAktifUyeler(DateTime bas, DateTime bit, string metin, int adet)
        {
            return Veritabani.Tablo(
                @"SELECT TOP (@adet) u.AdSoyad, u.Telefon, COUNT(*) AS OduncSayisi
                  FROM Oduncler o
                  JOIN Uyeler u ON u.Id = o.UyeId
                  WHERE o.OduncTarihi >= @bas AND o.OduncTarihi < @bit
                    AND (u.AdSoyad LIKE @m OR u.Telefon LIKE @m)
                  GROUP BY u.Id, u.AdSoyad, u.Telefon
                  ORDER BY COUNT(*) DESC, u.AdSoyad",
                new SqlParameter("@adet", adet),
                new SqlParameter("@bas", bas.Date),
                new SqlParameter("@bit", bit.Date.AddDays(1)),
                new SqlParameter("@m", "%" + metin + "%"));
        }

        // Rapor 4: Süresi geçmiş, iade edilmemiş kitaplar
        public DataTable GecikenIadeler(string metin)
        {
            return Veritabani.Tablo(
                @"SELECT k.Ad AS Kitap, u.AdSoyad AS Uye, u.Telefon, o.OduncTarihi, o.SonTeslimTarihi,
                         DATEDIFF(DAY, o.SonTeslimTarihi, GETDATE()) AS GecikenGun
                  FROM Oduncler o
                  JOIN Kitaplar k ON k.Id = o.KitapId
                  JOIN Uyeler u ON u.Id = o.UyeId
                  WHERE o.IadeTarihi IS NULL AND o.SonTeslimTarihi < GETDATE()
                    AND (k.Ad LIKE @m OR u.AdSoyad LIKE @m)
                  ORDER BY GecikenGun DESC",
                new SqlParameter("@m", "%" + metin + "%"));
        }
    }
}
