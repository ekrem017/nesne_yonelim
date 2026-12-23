using System;

namespace AracKiralamaOtomasyonu
{
    public class Arac
    {
        public string marka;
        public string model;
        public string renk;
        public int uretimYili;
        public decimal gunlukUcret;

        public Arac(string marka, string model, string renk, int uretimYili, decimal gunlukUcret)
        {
            this.marka = marka;
            this.model = model;
            this.renk = renk;
            this.uretimYili = uretimYili;
            this.gunlukUcret = gunlukUcret;
        }

        public virtual string AracBilgiGetir()
        {
            return $"{uretimYili} {marka} {model} ({renk}) - Günlük: {gunlukUcret:C2}";
        }
    }
}
