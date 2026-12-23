namespace TeknikServisTakip.Models;

/// <summary>Müşteri, cihaz ve personel nesnelerini bir araya getirir.</summary>
public class IsEmri
{
    private string _arizaAciklamasi = "";
    private decimal _tahminiUcret;

    public int Id { get; set; }
    public Musteri Musteri { get; private set; }
    public Cihaz Cihaz { get; private set; }
    public Personel Personel { get; private set; }
    public DateTime TeslimTarihi { get; set; } = DateTime.Today;

    // VERİ GİZLEME: durum ve yapılan işlem yalnızca DurumDegistir() ile değişir.
    public IsDurumu Durum { get; private set; } = IsDurumu.Bekliyor;
    public string YapilanIslem { get; private set; } = "";

    public string ArizaAciklamasi
    {
        get => _arizaAciklamasi;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 10)
                throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
            _arizaAciklamasi = value.Trim();
        }
    }

    public decimal TahminiUcret
    {
        get => _tahminiUcret;
        set
        {
            if (value < 0)
                throw new ArgumentException("Tahmini ücret 0'dan küçük olamaz.");
            _tahminiUcret = value;
        }
    }

    public IsEmri(Musteri musteri, Cihaz cihaz, Personel personel, string ariza, decimal ucret)
    {
        Musteri = musteri ?? throw new ArgumentException("Müşteri seçilmelidir.");
        Cihaz = cihaz ?? throw new ArgumentException("Cihaz seçilmelidir.");
        Personel = personel ?? throw new ArgumentException("Personel seçilmelidir.");
        ArizaAciklamasi = ariza;
        TahminiUcret = ucret;
    }

    /// <summary>Veritabanından okunan kaydın durumunu geri yükler.</summary>
    public void KayittanYukle(IsDurumu durum, string yapilanIslem)
    {
        Durum = durum;
        YapilanIslem = yapilanIslem ?? "";
    }

    /// <summary>İş kurallarını uygulayarak durumu değiştirir.</summary>
    public void DurumDegistir(IsDurumu yeniDurum, string yapilanIslem)
    {
        // Tamamlanan iş emri kapanmıştır. Başka bir duruma izin verseydik
        // Tamamlandı -> İnceleniyor -> Bekliyor yoluyla kural aşılabilirdi.
        if (Durum == IsDurumu.Tamamlandi && yeniDurum != IsDurumu.Tamamlandi)
            throw new InvalidOperationException(
                $"Tamamlanmış bir iş emri tekrar '{yeniDurum.Metin()}' durumuna alınamaz.");

        string metin = (yapilanIslem ?? "").Trim();
        if (yeniDurum == IsDurumu.Tamamlandi && metin.Length == 0)
            throw new ArgumentException("İş emri tamamlanırken 'Yapılan İşlem' boş bırakılamaz.");

        Durum = yeniDurum;
        YapilanIslem = metin;
    }
}
