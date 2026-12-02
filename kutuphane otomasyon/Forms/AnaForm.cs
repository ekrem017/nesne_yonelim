using System;
using System.Drawing;
using System.Windows.Forms;
using KutuphaneOtomasyon.Services;

namespace KutuphaneOtomasyon.Forms
{
    public class AnaForm : Form
    {
        private readonly KitapServis kitapServis;
        private readonly UyeServis uyeServis;
        private readonly OduncServis oduncServis;
        private readonly RaporServis raporServis;
        private readonly Label lblOzet;

        public AnaForm()
        {
            kitapServis = new KitapServis();
            uyeServis = new UyeServis();
            oduncServis = new OduncServis();
            raporServis = new RaporServis();

            Text = "Kütüphane Otomasyonu";
            ClientSize = new Size(520, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var baslik = new Label
            {
                Text = "KÜTÜPHANE OTOMASYONU",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0,
                Top = 20,
                Width = ClientSize.Width,
                Height = 50
            };
            Controls.Add(baslik);

            lblOzet = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0,
                Top = 75,
                Width = ClientSize.Width,
                Height = 25,
                ForeColor = Color.DimGray
            };
            Controls.Add(lblOzet);

            YanButon("Kitap İşlemleri", 120, (s, e) => new KitapForm(kitapServis).ShowDialog(this));
            YanButon("Üye İşlemleri", 175, (s, e) => new UyeForm(uyeServis).ShowDialog(this));
            YanButon("Ödünç / İade İşlemleri", 230, (s, e) => new OduncForm(oduncServis).ShowDialog(this));
            YanButon("Raporlar", 285, (s, e) => new RaporForm(raporServis).ShowDialog(this));
            YanButon("Çıkış", 340, (s, e) => Close());

            // Alt formdan dönünce özet güncellensin
            Activated += (s, e) => OzetYenile();
        }

        private void YanButon(string metin, int top, EventHandler tikla)
        {
            var b = new Button
            {
                Text = metin,
                Left = 130,
                Top = top,
                Width = 260,
                Height = 42,
                Font = new Font("Segoe UI", 11)
            };
            b.Click += tikla;
            Controls.Add(b);
        }

        private void OzetYenile()
        {
            try
            {
                lblOzet.Text = raporServis.OzetMetni();
            }
            catch (Exception ex)
            {
                lblOzet.Text = ex.Message;
            }
        }
    }
}
