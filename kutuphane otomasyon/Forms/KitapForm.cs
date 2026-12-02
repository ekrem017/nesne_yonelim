using System;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyon.Models;
using KutuphaneOtomasyon.Services;

namespace KutuphaneOtomasyon.Forms
{
    public class KitapForm : Form
    {
        private readonly KitapServis servis;
        private readonly TextBox txtAd, txtYazar, txtKategori, txtAra;
        private readonly NumericUpDown nudYil, nudStok;
        private readonly DataGridView grid;
        private int seciliId;

        public KitapForm(KitapServis servis)
        {
            this.servis = servis;

            Text = "Kitap İşlemleri";
            ClientSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterParent;

            UI.Etiket(this, "Kitap Adı", 20, 20);
            txtAd = UI.Kutu(this, 100, 20, 230);
            UI.Etiket(this, "Yazar", 20, 55);
            txtYazar = UI.Kutu(this, 100, 55, 230);
            UI.Etiket(this, "Kategori", 20, 90);
            txtKategori = UI.Kutu(this, 100, 90, 230);

            UI.Etiket(this, "Basım Yılı", 360, 20);
            nudYil = UI.Sayi(this, 440, 20, 100, 0, 2100, DateTime.Today.Year);
            UI.Etiket(this, "Stok", 360, 55);
            nudStok = UI.Sayi(this, 440, 55, 100, 0, 10000, 1);

            UI.Buton(this, "Ekle", 20, 130, 90, Ekle_Click);
            UI.Buton(this, "Güncelle", 120, 130, 90, Guncelle_Click);
            UI.Buton(this, "Sil", 220, 130, 90, Sil_Click);
            UI.Buton(this, "Temizle", 320, 130, 90, (s, e) => Temizle());

            UI.Etiket(this, "Ara (ad / yazar / kategori)", 590, 20);
            txtAra = UI.Kutu(this, 590, 45, 190);
            txtAra.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { Ara_Click(s, e); e.SuppressKeyPress = true; }
            };
            UI.Buton(this, "Ara", 790, 43, 90, Ara_Click);
            UI.Buton(this, "Tümünü Göster", 590, 85, 190, (s, e) => { txtAra.Clear(); Yenile(); });

            grid = UI.Grid(this, 20, 180, 860, 360);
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
            txtAd.Clear();
            txtYazar.Clear();
            txtKategori.Clear();
            nudYil.Value = DateTime.Today.Year;
            nudStok.Value = 1;
            grid.ClearSelection();
            txtAd.Focus();
        }

        private bool Dogrula()
        {
            if (txtAd.Text.Trim() == "" || txtYazar.Text.Trim() == "")
            {
                UI.Uyari("Kitap adı ve yazar boş bırakılamaz.");
                return false;
            }
            return true;
        }

        private Kitap FormdanKitapOlustur(int id)
        {
            return new Kitap(id, txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(),
                (int)nudYil.Value, (int)nudStok.Value);
        }

        private void Ekle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                servis.Ekle(FormdanKitapOlustur(0));
                Yenile();
                Temizle();
                UI.Bilgi("Kitap eklendi.");
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Guncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0) { UI.Uyari("Önce listeden bir kitap seçin."); return; }
            if (!Dogrula()) return;
            try
            {
                servis.Guncelle(FormdanKitapOlustur(seciliId));
                Yenile();
                Temizle();
                UI.Bilgi("Kitap güncellendi.");
            }
            catch (Exception ex) { UI.Hata(ex); }
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            if (seciliId == 0) { UI.Uyari("Önce listeden bir kitap seçin."); return; }
            if (!UI.Onay("Seçili kitap silinsin mi?")) return;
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

        // Satıra tıklayınca bilgiler kutulara dolar
        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = grid.Rows[e.RowIndex];

            seciliId = Convert.ToInt32(r.Cells["Id"].Value);
            txtAd.Text = Convert.ToString(r.Cells["Ad"].Value);
            txtYazar.Text = Convert.ToString(r.Cells["Yazar"].Value);
            txtKategori.Text = Convert.ToString(r.Cells["Kategori"].Value);
            nudYil.Value = Convert.ToDecimal(r.Cells["BasimYili"].Value);
            nudStok.Value = Convert.ToDecimal(r.Cells["Stok"].Value);
        }
    }
}
