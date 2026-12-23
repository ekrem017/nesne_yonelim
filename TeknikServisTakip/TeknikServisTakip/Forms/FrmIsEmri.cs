using System.Globalization;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms;

public partial class FrmIsEmri : Form
{
    private const string YeniCihazYazisi = "— Yeni cihaz —";
    private List<Cihaz> _cihazlar = new();

    public FrmIsEmri() => InitializeComponent();

    private void FrmIsEmri_Load(object sender, EventArgs e) => FormYardimcisi.Dene(() =>
    {
        cmbCihazTuru.DataSource = Enum.GetValues<CihazTuru>();
        _cihazlar = CihazDeposu.Listele();
        cmbPersonel.DataSource = PersonelDeposu.Listele();
        cmbMusteri.DataSource = MusteriDeposu.Listele();
        Temizle();
    });

    // Seçilen müşterinin daha önce kaydedilmiş cihazları listelenir.
    private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
    {
        cmbCihaz.Items.Clear();
        cmbCihaz.Items.Add(YeniCihazYazisi);
        if (cmbMusteri.SelectedItem is Musteri musteri)
            cmbCihaz.Items.AddRange(_cihazlar.Where(c => c.MusteriId == musteri.Id).ToArray<object>());
        cmbCihaz.SelectedIndex = 0;
    }

    private void cmbCihaz_SelectedIndexChanged(object sender, EventArgs e)
    {
        var kayitli = cmbCihaz.SelectedItem as Cihaz;
        if (kayitli != null)
        {
            cmbCihazTuru.SelectedItem = kayitli is Bilgisayar ? CihazTuru.Bilgisayar : CihazTuru.Telefon;
            txtMarka.Text = kayitli.Marka;
            txtModel.Text = kayitli.Model;
            txtSeriNo.Text = kayitli.SeriNo;
            txtRam.Text = (kayitli as Bilgisayar)?.Ram.ToString() ?? "";
            txtIslemci.Text = (kayitli as Bilgisayar)?.Islemci ?? "";
            txtIsletimSistemi.Text = (kayitli as Telefon)?.IsletimSistemi ?? "";
        }
        else
        {
            CihazAlanlariniTemizle();
        }
        AlanlariAyarla();
    }

    private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e) => AlanlariAyarla();

    private void AlanlariAyarla()
    {
        bool yeni = cmbCihaz.SelectedItem is not Cihaz;
        bool bilgisayar = cmbCihazTuru.SelectedItem is CihazTuru.Bilgisayar;

        cmbCihazTuru.Enabled = yeni;
        txtMarka.Enabled = yeni;
        txtModel.Enabled = yeni;
        txtSeriNo.Enabled = yeni;
        txtRam.Enabled = yeni && bilgisayar;
        txtIslemci.Enabled = yeni && bilgisayar;
        txtIsletimSistemi.Enabled = yeni && !bilgisayar;
    }

    /// <summary>Seçilen türe göre Bilgisayar veya Telefon nesnesi oluşturur.</summary>
    private Cihaz CihazOlustur()
    {
        if (cmbCihaz.SelectedItem is Cihaz kayitli)
            return kayitli;

        if (cmbCihazTuru.SelectedItem is CihazTuru.Bilgisayar)
        {
            if (!int.TryParse(txtRam.Text.Trim(), out int ram))
                throw new ArgumentException("RAM alanına tam sayı giriniz (GB).");
            return new Bilgisayar(txtMarka.Text, txtModel.Text, txtSeriNo.Text, ram, txtIslemci.Text);
        }

        return new Telefon(txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);
    }

    private decimal UcretOku()
    {
        // Hem "1500,50" hem "1500.50" kabul edilir; "1.500" gibi belirsiz yazım reddedilir.
        string metin = txtUcret.Text.Trim().Replace(',', '.');
        bool sayi = decimal.TryParse(metin, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal ucret);
        int nokta = metin.IndexOf('.');
        if (!sayi || (nokta >= 0 && metin.Length - nokta - 1 > 2))
            throw new ArgumentException("Tahmini ücrete geçerli bir sayı giriniz (binlik ayırıcı kullanmayın). Örnek: 1500,50");
        return ucret;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool basarili = FormYardimcisi.Dene(() =>
        {
            var musteri = cmbMusteri.SelectedItem as Musteri
                ?? throw new ArgumentException("Müşteri seçiniz (kayıt yoksa önce müşteri ekleyiniz).");
            var personel = cmbPersonel.SelectedItem as Personel
                ?? throw new ArgumentException("Personel seçiniz.");

            var emir = new IsEmri(musteri, CihazOlustur(), personel, txtAriza.Text, UcretOku())
            {
                TeslimTarihi = dtpTeslim.Value.Date
            };
            IsEmriDeposu.Ekle(emir);
        });
        if (!basarili) return;

        FormYardimcisi.Bilgi("İş emri oluşturuldu.");
        FormYardimcisi.Dene(() => _cihazlar = CihazDeposu.Listele());
        Temizle();
    }

    private void CihazAlanlariniTemizle()
    {
        txtMarka.Clear();
        txtModel.Clear();
        txtSeriNo.Clear();
        txtRam.Clear();
        txtIslemci.Clear();
        txtIsletimSistemi.Clear();
    }

    private void Temizle()
    {
        cmbMusteri.SelectedIndex = -1;
        cmbMusteri.SelectedIndex = -1; // veri bağlı ComboBox bazen ilk seferde boşalmaz
        cmbPersonel.SelectedIndex = -1;
        cmbPersonel.SelectedIndex = -1; // veri bağlı ComboBox bazen ilk seferde boşalmaz
        cmbCihazTuru.SelectedIndex = 0;
        cmbMusteri_SelectedIndexChanged(this, EventArgs.Empty);
        CihazAlanlariniTemizle();
        txtAriza.Clear();
        txtUcret.Clear();
        dtpTeslim.Value = DateTime.Today;
        AlanlariAyarla();
    }
}
