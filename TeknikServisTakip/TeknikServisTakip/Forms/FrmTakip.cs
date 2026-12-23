using System.Globalization;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms;

public partial class FrmTakip : Form
{
    private const string TumuYazisi = "Tümü";
    private static readonly CultureInfo Turkce = new("tr-TR");
    private List<IsEmri> _emirler = new();

    public FrmTakip() => InitializeComponent();

    private void FrmTakip_Load(object sender, EventArgs e)
    {
        string[] durumlar = Enum.GetValues<IsDurumu>().Select(d => d.Metin()).ToArray();
        cmbYeniDurum.Items.AddRange(durumlar);
        cmbDurumFiltre.Items.Add(TumuYazisi);
        cmbDurumFiltre.Items.AddRange(durumlar);

        Yukle();
        cmbDurumFiltre.SelectedIndex = 0; // filtreyi uygular
    }

    private void Yukle() => FormYardimcisi.Dene(() =>
    {
        _emirler = IsEmriDeposu.Listele();
        OzetGoster();
    });

    // DASHBOARD: durumlara göre adet ve toplam ücret
    private void OzetGoster()
    {
        lblOzet.Text = string.Join("     |     ", Enum.GetValues<IsDurumu>().Select(d =>
        {
            var grup = _emirler.Where(x => x.Durum == d).ToList();
            return $"{d.Metin()}: {grup.Count} adet, {grup.Sum(x => x.TahminiUcret).ToString("N2", Turkce)} TL";
        }));
    }

    private void Filtre_Degisti(object sender, EventArgs e) => Goster();

    private void Goster()
    {
        string durum = cmbDurumFiltre.SelectedItem as string ?? TumuYazisi;
        string aranan = txtArama.Text.Trim();

        var satirlar = _emirler
            .Where(x => durum == TumuYazisi || x.Durum.Metin() == durum)
            .Where(x => aranan.Length == 0
                        || Turkce.CompareInfo.IndexOf(x.Musteri.AdSoyad, aranan, CompareOptions.IgnoreCase) >= 0
                        || x.Cihaz.SeriNo.Contains(aranan, StringComparison.OrdinalIgnoreCase))
            .Select(x => new
            {
                No = x.Id,
                Müşteri = x.Musteri.AdSoyad,
                Cihaz = $"{x.Cihaz.Marka} {x.Cihaz.Model}",
                SeriNo = x.Cihaz.SeriNo,
                Personel = x.Personel.AdSoyad,
                Arıza = x.ArizaAciklamasi,
                Durum = x.Durum.Metin(),
                Teslim = x.TeslimTarihi.ToString("dd.MM.yyyy"),
                Ücret = x.TahminiUcret.ToString("N2", Turkce),
                Yapılanİşlem = x.YapilanIslem
            })
            .ToList();

        dgvIsEmirleri.DataSource = satirlar;
        SeciliyiGoster();
    }

    private IsEmri SeciliEmir()
    {
        if (dgvIsEmirleri.CurrentRow == null) return null;
        int no = (int)dgvIsEmirleri.CurrentRow.Cells["No"].Value;
        return _emirler.FirstOrDefault(x => x.Id == no);
    }

    private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e) => SeciliyiGoster();

    private void SeciliyiGoster()
    {
        IsEmri emir = SeciliEmir();
        btnGuncelle.Enabled = emir != null;
        if (emir == null)
        {
            lblDetay.Text = "";
            txtYapilanIslem.Clear();
            cmbYeniDurum.SelectedIndex = -1;
            return;
        }

        lblDetay.Text = emir.Cihaz.BilgiGetir(); // polimorfizm
        if (emir.Cihaz is IBakimYapilabilir bakim) // interface
            lblDetay.Text += "\nBakım önerisi: " + bakim.BakimOnerisi();

        cmbYeniDurum.SelectedItem = emir.Durum.Metin();
        txtYapilanIslem.Text = emir.YapilanIslem;
    }

    private void btnGuncelle_Click(object sender, EventArgs e)
    {
        IsEmri emir = SeciliEmir();
        if (emir == null || cmbYeniDurum.SelectedItem is not string metin) return;

        bool basarili = FormYardimcisi.Dene(() =>
        {
            emir.DurumDegistir(IsDurumuYardimcisi.Coz(metin), txtYapilanIslem.Text);
            IsEmriDeposu.DurumGuncelle(emir);
        });

        Yukle(); // hata olsa da bellekteki liste veritabanındaki gerçek duruma döner
        if (!basarili) return; // yazılan açıklama ekranda kalsın

        Goster();
        FormYardimcisi.Bilgi("İş emri güncellendi.");
    }

    // POLİMORFİZM: List<Cihaz> içindeki her nesne kendi BilgiGetir() metodunu çalıştırır.
    private void btnCihazBilgileri_Click(object sender, EventArgs e) => FormYardimcisi.Dene(() =>
    {
        List<Cihaz> cihazlar = CihazDeposu.Listele();
        FormYardimcisi.Bilgi(cihazlar.Count == 0
            ? "Kayıtlı cihaz yok."
            : string.Join("\n", cihazlar.Select(c => c.BilgiGetir())));
    });
}
