using System.Data;
using System.Data.SqlClient;

namespace KutuphaneOtomasyon.Data
{
    /// <summary>
    /// SQL Server LocalDB bağlantısı ve yardımcı metotlar.
    /// LocalDB, Visual Studio ile birlikte kurulur; ayrıca bir şey kurmak gerekmez.
    /// </summary>
    public static class Veritabani
    {
        private const string MasterBaglanti =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";

        private const string KutuphaneBaglanti =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=KutuphaneDB;Integrated Security=True";

        public static void Hazirla()
        {
            // 1) Veritabanı yoksa oluştur
            using (var con = new SqlConnection(MasterBaglanti))
            using (var cmd = new SqlCommand("IF DB_ID(N'KutuphaneDB') IS NULL CREATE DATABASE KutuphaneDB", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }

            // 2) Tabloları oluştur (Kitaplar, Uyeler, Oduncler)
            const string sql = @"
IF OBJECT_ID(N'dbo.Kitaplar', N'U') IS NULL
CREATE TABLE dbo.Kitaplar (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Ad        NVARCHAR(150) NOT NULL,
    Yazar     NVARCHAR(100) NOT NULL,
    Kategori  NVARCHAR(50)  NOT NULL DEFAULT N'',
    BasimYili INT NOT NULL DEFAULT 0,
    Stok      INT NOT NULL DEFAULT 1
);

IF OBJECT_ID(N'dbo.Uyeler', N'U') IS NULL
CREATE TABLE dbo.Uyeler (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad     NVARCHAR(100) NOT NULL,
    Telefon     NVARCHAR(20)  NOT NULL DEFAULT N'',
    Email       NVARCHAR(100) NOT NULL DEFAULT N'',
    KayitTarihi DATETIME NOT NULL DEFAULT GETDATE()
);

IF OBJECT_ID(N'dbo.Oduncler', N'U') IS NULL
CREATE TABLE dbo.Oduncler (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    KitapId         INT NOT NULL REFERENCES dbo.Kitaplar(Id),
    UyeId           INT NOT NULL REFERENCES dbo.Uyeler(Id),
    OduncTarihi     DATETIME NOT NULL,
    SonTeslimTarihi DATETIME NOT NULL,
    IadeTarihi      DATETIME NULL
);

IF NOT EXISTS (SELECT 1 FROM dbo.Kitaplar)
INSERT INTO dbo.Kitaplar (Ad, Yazar, Kategori, BasimYili, Stok) VALUES
    (N'Suç ve Ceza', N'Fyodor Dostoyevski', N'Roman', 1866, 3),
    (N'Sefiller', N'Victor Hugo', N'Roman', 1862, 2),
    (N'Nutuk', N'Mustafa Kemal Atatürk', N'Tarih', 1927, 4);

IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler)
INSERT INTO dbo.Uyeler (AdSoyad, Telefon, Email) VALUES
    (N'Ali Yılmaz', N'05551112233', N'ali@mail.com'),
    (N'Ayşe Demir', N'05554445566', N'ayse@mail.com');";

            Calistir(sql);
        }

        // INSERT / UPDATE / DELETE
        public static int Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var con = new SqlConnection(KutuphaneBaglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametreler);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // SELECT -> DataTable
        public static DataTable Tablo(string sql, params SqlParameter[] parametreler)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(KutuphaneBaglanti))
            using (var da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(parametreler);
                da.Fill(dt);
            }
            return dt;
        }

        // Tek değer döndüren sorgular (COUNT gibi)
        public static object Skaler(string sql, params SqlParameter[] parametreler)
        {
            using (var con = new SqlConnection(KutuphaneBaglanti))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametreler);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
