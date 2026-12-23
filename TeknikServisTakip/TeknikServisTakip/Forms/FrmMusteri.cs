using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms;

public partial class FrmMusteri : Form
{
    public FrmMusteri() => InitializeComponent();

    private void FrmMusteri_Load(object sender, EventArgs e) => Listele();

    private void Listele() => FormYardimcisi.Dene(() =>
        dgvMusteriler.DataSource = MusteriDeposu.Listele()
            .Select(m => new { m.AdSoyad, m.Telefon, m.Eposta, m.Adres })
            .ToList());

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool basarili = FormYardimcisi.Dene(() =>
            MusteriDeposu.Ekle(new Musteri(txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text)));
        if (!basarili) return;

        FormYardimcisi.Bilgi("Müşteri kaydedildi.");
        txtAdSoyad.Clear();
        txtTelefon.Clear();
        txtEposta.Clear();
        txtAdres.Clear();
        Listele();
    }
}
