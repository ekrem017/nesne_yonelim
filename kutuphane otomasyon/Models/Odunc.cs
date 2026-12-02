using System;

namespace KutuphaneOtomasyon.Models
{
    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int UyeId { get; set; }
        public DateTime OduncTarihi { get; set; }
        public DateTime SonTeslimTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }   // null ise kitap henüz iade edilmemiştir

        public Odunc()
        {
        }

        // Ödünç verirken: bugünden itibaren gunSayisi kadar süre tanınır
        public Odunc(int kitapId, int uyeId, int gunSayisi)
        {
            KitapId = kitapId;
            UyeId = uyeId;
            OduncTarihi = DateTime.Now;
            SonTeslimTarihi = OduncTarihi.AddDays(gunSayisi);
            IadeTarihi = null;
        }
    }
}
