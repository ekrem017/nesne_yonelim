using System;

namespace AracKiralamaOtomasyonu
{
    public class Kamyon : Arac
    {
        public double yukKapasitesi; // Ton cinsinden

        public Kamyon(
            string marka,
            string model,
            string renk,
            int uretimYili,
            decimal gunlukUcret,
            double yukKapasitesi)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.yukKapasitesi = yukKapasitesi;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            decimal toplam = gunlukUcret * gun;
            if (gun >= 7)
            {
                toplam *= 0.90m;
            }
            return Math.Round(toplam, 2);
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} | Yük Kapasitesi: {yukKapasitesi} Ton";
        }
    }
}
