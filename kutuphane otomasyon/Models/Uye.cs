using System;

namespace KutuphaneOtomasyon.Models
{
    public class Uye
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime KayitTarihi { get; set; }

        public Uye()
        {
        }

        // Yeni üye kaydı: kayıt tarihi otomatik bugün olur
        public Uye(string adSoyad, string telefon, string email)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            Email = email;
            KayitTarihi = DateTime.Now;
        }

        public Uye(int id, string adSoyad, string telefon, string email)
            : this(adSoyad, telefon, email)
        {
            Id = id;
        }
    }
}
