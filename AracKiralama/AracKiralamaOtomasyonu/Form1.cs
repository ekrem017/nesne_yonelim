using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    public partial class Form1 : Form
    {
        // SQL Server bağlantı cümlesi (Gerekirse Server=.\SQLEXPRESS olarak güncelleyiniz)
        private readonly string baglantiCumlesi =
            @"Server=localhost\SQLEXPRESS; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        private Otomobil seciliOtomobil = null;
        private string seciliAracDurum = string.Empty;
        private decimal hesaplananUcret = 0m;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });
            cmbYakitTuru.SelectedIndex = 0;
            cmbVitesTuru.SelectedIndex = 1;

            AraclariListele();
            KiralamalariListele();
            ToplamGelirGuncelle();
        }

        // ==================== LİSTELEME METOTLARI ====================

        private void AraclariListele(string aramaMetni = "", bool sadeceMusait = false)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"SELECT AracId, Marka, Model, Renk, UretimYili, 
                                            GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum 
                                     FROM Araclar WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sorgu += " AND (Marka LIKE @Arama OR Model LIKE @Arama)";
                    }

                    if (sadeceMusait)
                    {
                        sorgu += " AND Durum = N'Müsait'";
                    }

                    sorgu += " ORDER BY AracId DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaMetni))
                        {
                            da.SelectCommand.Parameters.AddWithValue("@Arama", "%" + aramaMetni.Trim() + "%");
                        }

                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvAraclar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken veritabanı hatası oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"SELECT k.KiralamaId, k.AracId, a.Marka, a.Model, 
                                            k.MusteriAdSoyad AS [Müşteri], k.Telefon,
                                            k.BaslangicTarihi AS [Başlangıç], k.GunSayisi AS [Gün], 
                                            k.ToplamUcret AS [Toplam Ücret], k.TeslimDurumu AS [Durum]
                                     FROM Kiralamalar k
                                     INNER JOIN Araclar a ON k.AracId = a.AracId
                                     ORDER BY k.KiralamaId DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvKiralamalar.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama geçmişi yüklenirken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToplamGelirGuncelle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "SELECT ISNULL(SUM(ToplamUcret), 0) FROM Kiralamalar";
                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        baglanti.Open();
                        decimal toplamGelir = Convert.ToDecimal(komut.ExecuteScalar());
                        lblToplamGelir.Text = $"Toplam Gelir: {toplamGelir:C2}";
                    }
                }
            }
            catch
            {
                lblToplamGelir.Text = "Toplam Gelir: 0,00 ₺";
            }
        }

        // ==================== ARAÇ EKLEME ====================

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Marka ve model alanları boş bırakılamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRenk.Text))
            {
                MessageBox.Show("Renk alanı boş bırakılamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uretimYili = (int)nudUretimYili.Value;
            if (uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçerli bir üretim yılı giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal gunlukUcret = nudGunlukUcret.Value;
            if (gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0 veya negatif olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Otomobil yeniOtomobil = new Otomobil(
                txtMarka.Text.Trim(),
                txtModel.Text.Trim(),
                txtRenk.Text.Trim(),
                uretimYili,
                gunlukUcret,
                (int)nudKapiSayisi.Value,
                cmbYakitTuru.SelectedItem.ToString(),
                cmbVitesTuru.SelectedItem.ToString()
            );

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"INSERT INTO Araclar 
                                     (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                                     VALUES 
                                     (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, N'Müsait')";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@Marka", yeniOtomobil.marka);
                        komut.Parameters.AddWithValue("@Model", yeniOtomobil.model);
                        komut.Parameters.AddWithValue("@Renk", yeniOtomobil.renk);
                        komut.Parameters.AddWithValue("@UretimYili", yeniOtomobil.uretimYili);
                        komut.Parameters.AddWithValue("@GunlukUcret", yeniOtomobil.gunlukUcret);
                        komut.Parameters.AddWithValue("@KapiSayisi", yeniOtomobil.kapiSayisi);
                        komut.Parameters.AddWithValue("@YakitTuru", yeniOtomobil.yakitTuru);
                        komut.Parameters.AddWithValue("@VitesTuru", yeniOtomobil.vitesTuru);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç başarıyla eklendi:\n" + yeniOtomobil.AracBilgiGetir(),
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AlanlariTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ARAÇ SEÇME ====================

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SecilenAracBilgileriniGetir(dgvAraclar.Rows[e.RowIndex]);
        }

        private void SecilenAracBilgileriniGetir(DataGridViewRow satir)
        {
            if (satir.Cells["AracId"].Value == null) return;

            txtSecilenAracId.Text = satir.Cells["AracId"].Value.ToString();
            string marka = satir.Cells["Marka"].Value.ToString();
            string model = satir.Cells["Model"].Value.ToString();
            string renk = satir.Cells["Renk"].Value.ToString();
            int yil = Convert.ToInt32(satir.Cells["UretimYili"].Value);
            decimal ucret = Convert.ToDecimal(satir.Cells["GunlukUcret"].Value);
            int kapi = Convert.ToInt32(satir.Cells["KapiSayisi"].Value);
            string yakit = satir.Cells["YakitTuru"].Value.ToString();
            string vites = satir.Cells["VitesTuru"].Value.ToString();
            seciliAracDurum = satir.Cells["Durum"].Value.ToString();

            seciliOtomobil = new Otomobil(marka, model, renk, yil, ucret, kapi, yakit, vites);
            txtSecilenAracBilgi.Text = $"{marka} {model} ({seciliAracDurum})";

            hesaplananUcret = 0m;
            lblToplamUcret.Text = "0,00 ₺";
        }

        // ==================== ÜCRET HESAPLAMA ====================

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (seciliOtomobil == null || string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Lütfen önce listeden bir araç seçiniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (int)nudGunSayisi.Value;
            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            hesaplananUcret = seciliOtomobil.KiralamaUcretiHesapla(gun);
            lblToplamUcret.Text = $"{hesaplananUcret:C2}";
        }

        // ==================== KİRALAMA İŞLEMİ ====================

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (seciliOtomobil == null || string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Lütfen kiralamak için bir araç seçiniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliAracDurum.Equals("Kirada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu araç şu anda kirada! Tekrar kiralanamaz.", "İşlem Engellendi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMusteri.Text))
            {
                MessageBox.Show("Müşteri adı ve soyadı boş bırakılamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (int)nudGunSayisi.Value;
            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            hesaplananUcret = seciliOtomobil.KiralamaUcretiHesapla(gun);
            lblToplamUcret.Text = $"{hesaplananUcret:C2}";

            int aracId = Convert.ToInt32(txtSecilenAracId.Text);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    string insertSorgu = @"INSERT INTO Kiralamalar 
                                           (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                                           VALUES 
                                           (@AracId, @Musteri, @Telefon, @Tarih, @Gun, @ToplamUcret, N'Kirada')";

                    using (SqlCommand komut = new SqlCommand(insertSorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@AracId", aracId);
                        komut.Parameters.AddWithValue("@Musteri", txtMusteri.Text.Trim());
                        komut.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@Tarih", dtpBaslangic.Value.Date);
                        komut.Parameters.AddWithValue("@Gun", gun);
                        komut.Parameters.AddWithValue("@ToplamUcret", hesaplananUcret);
                        komut.ExecuteNonQuery();
                    }
                }

                AracDurumGuncelle(aracId, "Kirada");

                MessageBox.Show($"Kiralama işlemi tamamlandı.\nToplam Tutar: {hesaplananUcret:C2}",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
                KiralamalariListele();
                ToplamGelirGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama sırasında hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== TESLİM ALMA İŞLEMİ ====================

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Lütfen teslim alınacak aracı üstteki listeden seçiniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!seciliAracDurum.Equals("Kirada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Seçilen araç zaten müsait durumda!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int aracId = Convert.ToInt32(txtSecilenAracId.Text);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    string updateKiralama = @"UPDATE Kiralamalar 
                                              SET TeslimDurumu = N'Teslim Edildi' 
                                              WHERE AracId = @AracId AND TeslimDurumu = N'Kirada'";

                    using (SqlCommand komut = new SqlCommand(updateKiralama, baglanti))
                    {
                        komut.Parameters.AddWithValue("@AracId", aracId);
                        komut.ExecuteNonQuery();
                    }
                }

                AracDurumGuncelle(aracId, "Müsait");

                MessageBox.Show("Araç teslim alındı ve durumu 'Müsait' olarak güncellendi.",
                    "Teslim Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
                KiralamalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== DURUM GÜNCELLEME & SİLME ====================

        private void AracDurumGuncelle(int id, string durum)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = "UPDATE Araclar SET Durum = @Durum WHERE AracId = @AracId";
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Durum", durum);
                    komut.Parameters.AddWithValue("@AracId", id);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecilenAracId.Text))
            {
                MessageBox.Show("Lütfen silmek istediğiniz aracı seçiniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aracId = Convert.ToInt32(txtSecilenAracId.Text);

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    string kontrolSorgu = "SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @AracId";
                    using (SqlCommand kontrolKomut = new SqlCommand(kontrolSorgu, baglanti))
                    {
                        kontrolKomut.Parameters.AddWithValue("@AracId", aracId);
                        int kayitSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());

                        if (kayitSayisi > 0)
                        {
                            MessageBox.Show("Bu aracın kiralama geçmişi bulunduğu için silinemez!",
                                "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string silSorgu = "DELETE FROM Araclar WHERE AracId = @AracId";
                    using (SqlCommand silKomut = new SqlCommand(silSorgu, baglanti))
                    {
                        silKomut.Parameters.AddWithValue("@AracId", aracId);
                        silKomut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ARAMA & FİLTRELEME ====================

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
        }

        private void chkSadeceMusait_CheckedChanged(object sender, EventArgs e)
        {
            AraclariListele(txtAra.Text, chkSadeceMusait.Checked);
        }

        // ==================== TEMİZLEME METOTLARI ====================

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudUretimYili.Value = 2024;
            nudGunlukUcret.Value = 1000;
            nudKapiSayisi.Value = 4;
            cmbYakitTuru.SelectedIndex = 0;
            cmbVitesTuru.SelectedIndex = 1;
        }

        private void KiralamaAlanlariniTemizle()
        {
            txtSecilenAracId.Clear();
            txtSecilenAracBilgi.Clear();
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Now;
            nudGunSayisi.Value = 1;
            lblToplamUcret.Text = "0,00 ₺";
            seciliOtomobil = null;
            seciliAracDurum = string.Empty;
            hesaplananUcret = 0m;
        }
    }
}
