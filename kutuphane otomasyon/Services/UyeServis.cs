using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyon.Data;
using KutuphaneOtomasyon.Models;

namespace KutuphaneOtomasyon.Services
{
    public class UyeServis
    {
        public UyeServis()
        {
        }

        public void Ekle(Uye u)
        {
            Veritabani.Calistir(
                "INSERT INTO Uyeler (AdSoyad, Telefon, Email, KayitTarihi) VALUES (@ad, @tel, @mail, @tarih)",
                new SqlParameter("@ad", u.AdSoyad),
                new SqlParameter("@tel", u.Telefon),
                new SqlParameter("@mail", u.Email),
                new SqlParameter("@tarih", u.KayitTarihi));
        }

        public void Guncelle(Uye u)
        {
            Veritabani.Calistir(
                "UPDATE Uyeler SET AdSoyad=@ad, Telefon=@tel, Email=@mail WHERE Id=@id",
                new SqlParameter("@ad", u.AdSoyad),
                new SqlParameter("@tel", u.Telefon),
                new SqlParameter("@mail", u.Email),
                new SqlParameter("@id", u.Id));
        }

        public void Sil(int id)
        {
            object sonuc = Veritabani.Skaler(
                "SELECT COUNT(*) FROM Oduncler WHERE UyeId=@id", new SqlParameter("@id", id));
            if (Convert.ToInt32(sonuc) > 0)
                throw new InvalidOperationException("Bu üyenin ödünç kaydı olduğu için silinemez.");

            Veritabani.Calistir("DELETE FROM Uyeler WHERE Id=@id", new SqlParameter("@id", id));
        }

        public DataTable Listele()
        {
            return Ara("");
        }

        public DataTable Ara(string metin)
        {
            return Veritabani.Tablo(
                @"SELECT Id, AdSoyad, Telefon, Email, KayitTarihi
                  FROM Uyeler
                  WHERE AdSoyad LIKE @m OR Telefon LIKE @m OR Email LIKE @m
                  ORDER BY AdSoyad",
                new SqlParameter("@m", "%" + metin + "%"));
        }
    }
}
