using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyon.Forms
{
    /// <summary>
    /// Formlarda tekrar eden kontrol oluşturma kodlarını kısaltan yardımcı sınıf.
    /// </summary>
    internal static class UI
    {
        private static readonly Dictionary<string, string> Basliklar = new Dictionary<string, string>
        {
            { "Ad", "Kitap Adı" },
            { "AdSoyad", "Ad Soyad" },
            { "BasimYili", "Basım Yılı" },
            { "KayitTarihi", "Kayıt Tarihi" },
            { "OduncTarihi", "Ödünç Tarihi" },
            { "SonTeslimTarihi", "Son Teslim" },
            { "IadeTarihi", "İade Tarihi" },
            { "OduncSayisi", "Ödünç Sayısı" },
            { "GecikenGun", "Gecikme (gün)" },
            { "Uye", "Üye" }
        };

        public static Label Etiket(Control ebeveyn, string metin, int x, int y)
        {
            var l = new Label { Text = metin, Left = x, Top = y + 4, AutoSize = true };
            ebeveyn.Controls.Add(l);
            return l;
        }

        public static TextBox Kutu(Control ebeveyn, int x, int y, int genislik)
        {
            var t = new TextBox { Left = x, Top = y, Width = genislik };
            ebeveyn.Controls.Add(t);
            return t;
        }

        public static NumericUpDown Sayi(Control ebeveyn, int x, int y, int genislik, int min, int max, int deger)
        {
            var n = new NumericUpDown { Left = x, Top = y, Width = genislik, Minimum = min, Maximum = max, Value = deger };
            ebeveyn.Controls.Add(n);
            return n;
        }

        public static ComboBox Combo(Control ebeveyn, int x, int y, int genislik)
        {
            var c = new ComboBox { Left = x, Top = y, Width = genislik, DropDownStyle = ComboBoxStyle.DropDownList };
            ebeveyn.Controls.Add(c);
            return c;
        }

        public static DateTimePicker Tarih(Control ebeveyn, int x, int y, int genislik, DateTime deger)
        {
            var d = new DateTimePicker { Left = x, Top = y, Width = genislik, Format = DateTimePickerFormat.Short, Value = deger };
            ebeveyn.Controls.Add(d);
            return d;
        }

        public static Button Buton(Control ebeveyn, string metin, int x, int y, int genislik, EventHandler tikla)
        {
            var b = new Button { Text = metin, Left = x, Top = y, Width = genislik, Height = 30 };
            b.Click += tikla;
            ebeveyn.Controls.Add(b);
            return b;
        }

        public static DataGridView Grid(Control ebeveyn, int x, int y, int genislik, int yukseklik)
        {
            var g = new DataGridView
            {
                Left = x,
                Top = y,
                Width = genislik,
                Height = yukseklik,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            // Veri bağlandıktan sonra başlıkları / biçimi düzenle
            g.DataBindingComplete += GridDuzenle;
            ebeveyn.Controls.Add(g);
            return g;
        }

        public static void Doldur(DataGridView grid, DataTable tablo)
        {
            grid.DataSource = tablo;
        }

        private static void GridDuzenle(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var g = (DataGridView)sender;

            foreach (DataGridViewColumn c in g.Columns)
            {
                if (c.Name == "Id") c.Visible = false;

                string baslik;
                if (Basliklar.TryGetValue(c.Name, out baslik)) c.HeaderText = baslik;

                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            // Geciken kayıtları kırmızı göster
            if (g.Columns.Contains("Durum"))
            {
                foreach (DataGridViewRow r in g.Rows)
                {
                    if (Convert.ToString(r.Cells["Durum"].Value) == "GECİKMİŞ")
                    {
                        r.DefaultCellStyle.ForeColor = Color.Firebrick;
                        r.DefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
                    }
                }
            }

            // Hiçbir satır kendiliğinden seçili gelmesin
            g.ClearSelection();
            g.CurrentCell = null;
        }

        public static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Hata(Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Onay(string mesaj)
        {
            return MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
