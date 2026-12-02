using System;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyon.Models;
using KutuphaneOtomasyon.Services;

namespace KutuphaneOtomasyon.Forms
{
    public class UyeForm : Form
    {
        private readonly UyeServis servis;
        private readonly TextBox txtAdSoyad, txtTelefon, txtEmail, txtAra;
        private readonly DataGridView grid;
        private int seciliId;

        public UyeForm(UyeServis servis)
        {
            this.servis = servis;

            Text = "Üye İşlemleri";
            ClientSize = new Size(900, 540);
            StartPosition = FormStartPosition.CenterParent;

            UI.Etiket(this, "Ad Soyad", 20, 20);
            txtAdSoyad = UI.Kutu(this, 100, 20, 230);
            UI.Etiket(this, "Telefon", 20, 55);
            txtTelefon = UI.Kutu(this, 100, 55, 230);
            UI.Etiket(this, "E-posta", 20, 90);
            txtEmail = UI.Kutu(this, 100, 90, 230);

            UI.Buton(this, "Kaydet", 20, 130, 90, Ekle_Click);
            UI.Buton(this, "Güncelle", 120, 130, 90, Guncelle_Click);
            UI.Buton(this, "Sil", 220, 130, 90, Sil_Click);
            UI.Buton(this, "Temizle", 320, 130, 90, (s, e) => Temizle());

            UI.Etiket(this, "Ara (ad / telefon / e-posta)", 590, 20);
            txtAra = UI.Kutu(this, 590, 45, 190);
            txtAra.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { Ara_Click(s, e); e.SuppressKeyPress = true; }
            };
            UI.Buton(this, "Ara", 790, 43, 90, Ara_Click);
            UI.Buton(this, "Tümünü Göster", 590, 85, 190, (s, e) => { txtAra.Clear(); Yenile(); });

            grid = UI.Grid(this, 20, 180, 860, 340);
            grid.CellClick += Grid_CellClick;

            Yenile();
        }

        private void Yenile()
        {
            try { UI.Doldur(grid, servis.Listele()); }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            grid.ClearSelection();
            txtAdSoyad.Focus();
        }

        private bool Dogrula()
        {
            if (txtAdSoyad.Text.Trim() == "")
            {
                UI.Uyari("Ad soyad boş bırakılamaz.");
                return false;
            }
            return true;
        }

        private void Ekle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                servis.Ekle(new Uye(txtAdSoyad.Text.Trim(), txtTelefon.Text.Trim(), txtEmail.Text.Trim()));
                Yenile();
                Temizle();
                UI.Bilgi("Üye kaydedildi.");
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Guncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0) { UI.Uyari("Önce listeden bir üye seçin."); return; }
            if (!Dogrula()) return;
            try
            {
                servis.Guncelle(new Uye(seciliId, txtAdSoyad.Text.Trim(), txtTelefon.Text.Trim(), txtEmail.Text.Trim()));
                Yenile();
                Temizle();
                UI.Bilgi("Üye güncellendi.");
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            if (seciliId == 0) { UI.Uyari("Önce listeden bir üye seçin."); return; }
            if (!UI.Onay("Seçili üye silinsin mi?")) return;
            try
            {
                servis.Sil(seciliId);
                Yenile();
                Temizle();
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Ara_Click(object sender, EventArgs e)
        {
            try { UI.Doldur(grid, servis.Ara(txtAra.Text.Trim())); }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = grid.Rows[e.RowIndex];

            seciliId = Convert.ToInt32(r.Cells["Id"].Value);
            txtAdSoyad.Text = Convert.ToString(r.Cells["AdSoyad"].Value);
            txtTelefon.Text = Convert.ToString(r.Cells["Telefon"].Value);
            txtEmail.Text = Convert.ToString(r.Cells["Email"].Value);
        }
    }
}
