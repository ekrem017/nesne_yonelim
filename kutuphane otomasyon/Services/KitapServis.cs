using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyon.Data;
using KutuphaneOtomasyon.Models;

namespace KutuphaneOtomasyon.Services
{
    public class KitapServis
    {
        public KitapServis()
        {
        }

        public void Ekle(Kitap k)
        {
            Veritabani.Calistir(
                "INSERT INTO Kitaplar (Ad, Yazar, Kategori, BasimYili, Stok) VALUES (@ad, @yazar, @kat, @yil, @stok)",
                new SqlParameter("@ad", k.Ad),
                new SqlParameter("@yazar", k.Yazar),
                new SqlParameter("@kat", k.Kategori),
                new SqlParameter("@yil", k.BasimYili),
                new SqlParameter("@stok", k.Stok));
        }

        public void Guncelle(Kitap k)
        {
            Veritabani.Calistir(
                "UPDATE Kitaplar SET Ad=@ad, Yazar=@yazar, Kategori=@kat, BasimYili=@yil, Stok=@stok WHERE Id=@id",
                new SqlParameter("@ad", k.Ad),
                new SqlParameter("@yazar", k.Yazar),
                new SqlParameter("@kat", k.Kategori),
                new SqlParameter("@yil", k.BasimYili),
                new SqlParameter("@stok", k.Stok),
                new SqlParameter("@id", k.Id));
        }

        public void Sil(int id)
        {
            if (OduncKaydiVarMi(id))
                throw new InvalidOperationException(
                    "Bu kitabın ödünç geçmişi olduğu için silinemez.\nİsterseniz stok değerini 0 yapabilirsiniz.");

            Veritabani.Calistir("DELETE FROM Kitaplar WHERE Id=@id", new SqlParameter("@id", id));
        }

        public bool OduncKaydiVarMi(int kitapId)
        {
            object sonuc = Veritabani.Skaler(
                "SELECT COUNT(*) FROM Oduncler WHERE KitapId=@id", new SqlParameter("@id", kitapId));
            return Convert.ToInt32(sonuc) > 0;
        }

        public DataTable Listele()
        {
            return Ara("");
        }

        // Kitap adı, yazar veya kategoriye göre arama
        public DataTable Ara(string metin)
        {
            return Veritabani.Tablo(
                @"SELECT Id, Ad, Yazar, Kategori, BasimYili, Stok
                  FROM Kitaplar
                  WHERE Ad LIKE @m OR Yazar LIKE @m OR Kategori LIKE @m
                  ORDER BY Ad",
                new SqlParameter("@m", "%" + metin + "%"));
        }
    }
}
