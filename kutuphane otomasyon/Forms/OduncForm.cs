using System;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyon.Models;
using KutuphaneOtomasyon.Services;

namespace KutuphaneOtomasyon.Forms
{
    public class OduncForm : Form
    {
        private readonly OduncServis servis;
        private readonly ComboBox cmbKitap, cmbUye;
        private readonly NumericUpDown nudGun;
        private readonly CheckBox chkSadece;
        private readonly DataGridView grid;

        public OduncForm(OduncServis servis)
        {
            this.servis = servis;

            Text = "Ödünç / İade İşlemleri";
            ClientSize = new Size(950, 580);
            StartPosition = FormStartPosition.CenterParent;

            UI.Etiket(this, "Kitap", 20, 20);
            cmbKitap = UI.Combo(this, 90, 20, 400);
            cmbKitap.DisplayMember = "Gorunen";
            cmbKitap.ValueMember = "Id";

            UI.Etiket(this, "Üye", 20, 55);
            cmbUye = UI.Combo(this, 90, 55, 400);
            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";

            UI.Etiket(this, "Süre (gün)", 520, 20);
            nudGun = UI.Sayi(this, 600, 20, 60, 1, 90, 15);

            UI.Buton(this, "Ödünç Ver", 520, 53, 140, OduncVer_Click);
            UI.Buton(this, "Seçili Kaydı İade Al", 720, 20, 190, IadeAl_Click);

            chkSadece = new CheckBox
            {
                Text = "Sadece iade edilmemişleri göster",
                Left = 720,
                Top = 60,
                Width = 220,
                Checked = true
            };
            chkSadece.CheckedChanged += (s, e) => ListeYenile();
            Controls.Add(chkSadece);

            grid = UI.Grid(this, 20, 110, 910, 450);

            Yukle();
        }

        // Combobox'ları ve listeyi yeniden doldurur
        private void Yukle()
        {
            try
            {
                cmbKitap.DataSource = servis.MevcutKitaplar();
                cmbUye.DataSource = servis.Uyeler();
                ListeYenile();
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void ListeYenile()
        {
            try { UI.Doldur(grid, servis.OduncListesi(chkSadece.Checked)); }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void OduncVer_Click(object sender, EventArgs e)
        {
            if (cmbKitap.SelectedValue == null) { UI.Uyari("Stokta ödünç verilebilecek kitap yok."); return; }
            if (cmbUye.SelectedValue == null) { UI.Uyari("Önce üye kaydı yapın."); return; }

            try
            {
                int kitapId = Convert.ToInt32(cmbKitap.SelectedValue);
                int uyeId = Convert.ToInt32(cmbUye.SelectedValue);

                var odunc = new Odunc(kitapId, uyeId, (int)nudGun.Value);
                servis.OduncVer(odunc);

                Yukle();
                UI.Bilgi("Kitap ödünç verildi. Son teslim tarihi: " + odunc.SonTeslimTarihi.ToString("dd.MM.yyyy"));
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void IadeAl_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { UI.Uyari("Önce listeden iade edilecek kaydı seçin."); return; }

            DataGridViewRow satir = grid.SelectedRows[0];
            if (Convert.ToString(satir.Cells["Durum"].Value) == "İade Edildi")
            {
                UI.Uyari("Bu kitap zaten iade edilmiş.");
                return;
            }

            try
            {
                servis.IadeAl(Convert.ToInt32(satir.Cells["Id"].Value));
                Yukle();
                UI.Bilgi("Kitap iade alındı.");
            }
            catch (Exception ex) { UI.Hata(ex); }
        }
    }
}
