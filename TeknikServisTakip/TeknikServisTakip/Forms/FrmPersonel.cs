using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms;

public partial class FrmPersonel : Form
{
    public FrmPersonel() => InitializeComponent();

    private void FrmPersonel_Load(object sender, EventArgs e) => Listele();

    private void Listele() => FormYardimcisi.Dene(() =>
        dgvPersoneller.DataSource = PersonelDeposu.Listele()
            .Select(p => new { p.PersonelNo, p.AdSoyad, p.Telefon, p.Uzmanlik })
            .ToList());

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        bool basarili = FormYardimcisi.Dene(() =>
            PersonelDeposu.Ekle(new Personel(txtAdSoyad.Text, txtTelefon.Text, txtPersonelNo.Text, txtUzmanlik.Text)));
        if (!basarili) return;

        FormYardimcisi.Bilgi("Personel kaydedildi.");
        txtAdSoyad.Clear();
        txtTelefon.Clear();
        txtPersonelNo.Clear();
        txtUzmanlik.Clear();
        Listele();
    }
}
