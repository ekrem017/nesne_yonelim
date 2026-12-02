using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyon.Services;

namespace KutuphaneOtomasyon.Forms
{
    public class RaporForm : Form
    {
        private readonly RaporServis servis;
        private readonly ComboBox cmbRapor, cmbDurum;
        private readonly DateTimePicker dtBas, dtBit;
        private readonly TextBox txtFiltre;
        private readonly NumericUpDown nudAdet;
        private readonly Label lblBas, lblBit, lblDurum, lblAdet, lblSonuc;
        private readonly DataGridView grid;

        public RaporForm(RaporServis servis)
        {
            this.servis = servis;

            Text = "Raporlar";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterParent;

            UI.Etiket(this, "Rapor", 20, 20);
            cmbRapor = UI.Combo(this, 90, 20, 260);
            cmbRapor.Items.AddRange(new object[]
            {
                "Ödünç Geçmişi",
                "En Çok Ödünç Alınan Kitaplar",
                "En Aktif Üyeler",
                "Geciken İadeler"
            });
            cmbRapor.SelectedIndex = 1;   // varsayılan: en çok ödünç alınan kitaplar
            cmbRapor.SelectedIndexChanged += (s, e) => AlanlariAyarla();

            lblBas = UI.Etiket(this, "Başlangıç", 380, 20);
            dtBas = UI.Tarih(this, 450, 20, 110, DateTime.Today.AddYears(-1));
            lblBit = UI.Etiket(this, "Bitiş", 580, 20);
            dtBit = UI.Tarih(this, 620, 20, 110, DateTime.Today);

            UI.Etiket(this, "Filtre", 20, 60);
            txtFiltre = UI.Kutu(this, 90, 60, 260);

            lblDurum = UI.Etiket(this, "Durum", 380, 60);
            cmbDurum = UI.Combo(this, 450, 60, 130);
            cmbDurum.Items.AddRange(new object[] { "Tümü", "İade Edilmedi", "İade Edildi", "Geciken" });
            cmbDurum.SelectedIndex = 0;

            lblAdet = UI.Etiket(this, "İlk", 600, 60);
            nudAdet = UI.Sayi(this, 630, 60, 60, 1, 1000, 10);

            UI.Buton(this, "Listele", 780, 18, 110, Listele_Click);
            UI.Buton(this, "Filtreyi Temizle", 780, 56, 150, (s, e) =>
            {
                txtFiltre.Clear();
                cmbDurum.SelectedIndex = 0;
                dtBas.Value = DateTime.Today.AddYears(-1);
                dtBit.Value = DateTime.Today;
                Listele_Click(s, e);
            });

            lblSonuc = new Label { Left = 20, Top = 100, AutoSize = true, ForeColor = Color.DimGray };
            Controls.Add(lblSonuc);

            grid = UI.Grid(this, 20, 130, 960, 470);

            AlanlariAyarla();
            Listele_Click(null, EventArgs.Empty);
        }

        // Seçilen rapora göre ilgili filtre alanlarını göster / gizle
        private void AlanlariAyarla()
        {
            int i = cmbRapor.SelectedIndex;

            bool tarihVar = i != 3;                 // geciken iadelerde tarih filtresi yok
            lblBas.Visible = lblBit.Visible = dtBas.Visible = dtBit.Visible = tarihVar;

            lblDurum.Visible = cmbDurum.Visible = (i == 0);
            lblAdet.Visible = nudAdet.Visible = (i == 1 || i == 2);
        }

        private void Listele_Click(object sender, EventArgs e)
        {
            if (dtBas.Value.Date > dtBit.Value.Date)
            {
                UI.Uyari("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                return;
            }

            try
            {
                string filtre = txtFiltre.Text.Trim();
                DateTime bas = dtBas.Value;
                DateTime bit = dtBit.Value;
                DataTable dt;

                switch (cmbRapor.SelectedIndex)
                {
                    case 0:
                        dt = servis.OduncGecmisi(bas, bit, filtre, cmbDurum.Text);
                        break;
                    case 1:
                        dt = servis.EnCokOduncAlinanKitaplar(bas, bit, filtre, (int)nudAdet.Value);
                        break;
                    case 2:
                        dt = servis.EnAktifUyeler(bas, bit, filtre, (int)nudAdet.Value);
                        break;
                    default:
                        dt = servis.GecikenIadeler(filtre);
                        break;
                }

                UI.Doldur(grid, dt);
                lblSonuc.Text = dt.Rows.Count + " kayıt listelendi.";
            }
            catch (Exception ex) { UI.Hata(ex); }
        }
    }
}
