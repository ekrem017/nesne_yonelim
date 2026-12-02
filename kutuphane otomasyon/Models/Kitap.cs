namespace KutuphaneOtomasyon.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Kategori { get; set; }
        public int BasimYili { get; set; }
        public int Stok { get; set; }

        // Boş constructor
        public Kitap()
        {
        }

        // Yeni kitap eklerken kullanılır (Id veritabanı tarafından verilir)
        public Kitap(string ad, string yazar, string kategori, int basimYili, int stok)
        {
            Ad = ad;
            Yazar = yazar;
            Kategori = kategori;
            BasimYili = basimYili;
            Stok = stok;
        }

        // Güncelleme için Id'li constructor
        public Kitap(int id, string ad, string yazar, string kategori, int basimYili, int stok)
            : this(ad, yazar, kategori, basimYili, stok)
        {
            Id = id;
        }
    }
}
