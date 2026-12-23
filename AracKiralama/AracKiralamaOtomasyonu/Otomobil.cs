using System;

namespace AracKiralamaOtomasyonu
{
    public class Otomobil : Arac
    {
        public int kapiSayisi;
        public string yakitTuru;
        public string vitesTuru;

        public Otomobil(
            string marka,
            string model,
            string renk,
            int uretimYili,
            decimal gunlukUcret,
            int kapiSayisi,
            string yakitTuru,
            string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.kapiSayisi = kapiSayisi;
            this.yakitTuru = yakitTuru;
            this.vitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            decimal toplam = gunlukUcret * gun;

            // Ekstra Özellik 1: Yakıt türü "Elektrik" ise %5 indirim
            if (!string.IsNullOrWhiteSpace(yakitTuru) &&
                yakitTuru.Equals("Elektrik", StringComparison.OrdinalIgnoreCase))
            {
                toplam *= 0.95m;
            }

            // Ekstra Özellik 2: 7 gün ve üzeri kiralamalarda %10 indirim
            if (gun >= 7)
            {
                toplam *= 0.90m;
            }

            return Math.Round(toplam, 2);
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} | {kapiSayisi} Kapı, {yakitTuru}, {vitesTuru}";
        }
    }
}
