using System.Diagnostics;

namespace TeknikServisTakip.Models;

/// <summary>Bilgisayar ve Telefon için temel sınıf.</summary>
public class Cihaz
{
    private string _marka = "";
    private string _model = "";
    private string _seriNo = "";

    public int Id { get; set; }
    public int MusteriId { get; set; }

    public string Marka
    {
        get => _marka;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Marka boş olamaz.");
            _marka = value.Trim();
        }
    }

    public string Model
    {
        get => _model;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Model boş olamaz.");
            _model = value.Trim();
        }
    }

    // VERİ GİZLEME: "private set" sayesinde seri no dışarıdan değiştirilemez,
    // yalnızca constructor içinde bir kez atanır.
    public string SeriNo
    {
        get => _seriNo;
        private set
        {
            string metin = (value ?? "").Trim().ToUpperInvariant();
            if (metin.Length < 5 || metin.Length > 30 || !metin.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
                throw new ArgumentException("Seri no 5-30 karakter olmalı; yalnızca İngilizce harf, rakam ve '-' içerebilir.");
            _seriNo = metin;
        }
    }

    public virtual string TurAdi => "Cihaz";

    /// <summary>Alt sınıfa özel bilginin veritabanındaki EkBilgi sütununa yazılan hali.</summary>
    public virtual string EkBilgi => "";

    public Cihaz()
    {
        Debug.WriteLine("Cihaz() çalıştı.");
    }

    public Cihaz(string marka, string model, string seriNo) : this()
    {
        Marka = marka;
        Model = model;
        SeriNo = seriNo;
        Debug.WriteLine($"Cihaz oluşturuldu: {SeriNo}");
    }

    public virtual string BilgiGetir() => $"{TurAdi}: {Marka} {Model} (Seri No: {SeriNo})";

    public override string ToString() => $"{Marka} {Model} - {SeriNo}";

    // FINALIZER (destructor) - YALNIZCA EĞİTİM AMAÇLIDIR.
    // Ne zaman çalışacağı GARANTİ EDİLMEZ; çöp toplayıcı (Garbage Collector) karar verir,
    // program kapanırken hiç çalışmayabilir. Veritabanı bağlantısı gibi kaynaklar için
    // finalizer değil "using / Dispose" kullanılır (bkz. DataAccess klasörü).
    ~Cihaz()
    {
        Debug.WriteLine($"~Cihaz finalizer çalıştı: {_seriNo}");
    }
}
