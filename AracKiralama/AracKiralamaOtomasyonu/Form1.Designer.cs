using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpAracEkle;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtRenk;
        private NumericUpDown nudUretimYili;
        private NumericUpDown nudGunlukUcret;
        private NumericUpDown nudKapiSayisi;
        private ComboBox cmbYakitTuru;
        private ComboBox cmbVitesTuru;
        private Button btnAracEkle;

        private GroupBox grpKiralama;
        private TextBox txtSecilenAracId;
        private TextBox txtSecilenAracBilgi;
        private TextBox txtMusteri;
        private TextBox txtTelefon;
        private DateTimePicker dtpBaslangic;
        private NumericUpDown nudGunSayisi;
        private Label lblToplamUcret;
        private Button btnHesapla;
        private Button btnKirala;
        private Button btnTeslimAl;

        private GroupBox grpFiltre;
        private TextBox txtAra;
        private Button btnAra;
        private CheckBox chkSadeceMusait;
        private Button btnAracSil;
        private Label lblToplamGelir;

        private Label lblAraclarBaslik;
        private DataGridView dgvAraclar;
        private Label lblKiralamalarBaslik;
        private DataGridView dgvKiralamalar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Araç Kiralama Otomasyonu (Kalıtım & SQL Server)";
            this.Size = new Size(1180, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // ================= GROUPBOX 1: ARAÇ EKLEME =================
            grpAracEkle = new GroupBox
            {
                Text = "Araç Bilgileri (Yeni Otomobil Ekle)",
                Location = new Point(15, 12),
                Size = new Size(360, 345)
            };

            Label l1 = new Label { Text = "Marka:", Location = new Point(15, 30), AutoSize = true };
            txtMarka = new TextBox { Location = new Point(135, 27), Width = 200 };

            Label l2 = new Label { Text = "Model:", Location = new Point(15, 65), AutoSize = true };
            txtModel = new TextBox { Location = new Point(135, 62), Width = 200 };

            Label l3 = new Label { Text = "Renk:", Location = new Point(15, 100), AutoSize = true };
            txtRenk = new TextBox { Location = new Point(135, 97), Width = 200 };

            Label l4 = new Label { Text = "Üretim Yılı:", Location = new Point(15, 135), AutoSize = true };
            nudUretimYili = new NumericUpDown
            {
                Location = new Point(135, 132),
                Width = 200,
                Minimum = 1990,
                Maximum = 2030,
                Value = 2024
            };

            Label l5 = new Label { Text = "Günlük Ücret (₺):", Location = new Point(15, 170), AutoSize = true };
            nudGunlukUcret = new NumericUpDown
            {
                Location = new Point(135, 167),
                Width = 200,
                Minimum = 0,
                Maximum = 100000,
                DecimalPlaces = 2,
                Increment = 50,
                Value = 1250
            };

            Label l6 = new Label { Text = "Kapı Sayısı:", Location = new Point(15, 205), AutoSize = true };
            nudKapiSayisi = new NumericUpDown
            {
                Location = new Point(135, 202),
                Width = 200,
                Minimum = 2,
                Maximum = 6,
                Value = 4
            };

            Label l7 = new Label { Text = "Yakıt Türü:", Location = new Point(15, 240), AutoSize = true };
            cmbYakitTuru = new ComboBox
            {
                Location = new Point(135, 237),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label l8 = new Label { Text = "Vites Türü:", Location = new Point(15, 275), AutoSize = true };
            cmbVitesTuru = new ComboBox
            {
                Location = new Point(135, 272),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnAracEkle = new Button
            {
                Text = "ARAÇ EKLE",
                Location = new Point(135, 305),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(30, 115, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAracEkle.Click += btnAracEkle_Click;

            grpAracEkle.Controls.AddRange(new Control[]
            {
                l1, txtMarka, l2, txtModel, l3, txtRenk, l4, nudUretimYili,
                l5, nudGunlukUcret, l6, nudKapiSayisi, l7, cmbYakitTuru,
                l8, cmbVitesTuru, btnAracEkle
            });

            // ================= GROUPBOX 2: KİRALAMA İŞLEMLERİ =================
            grpKiralama = new GroupBox
            {
                Text = "Kiralama ve Teslim İşlemleri",
                Location = new Point(15, 365),
                Size = new Size(360, 320)
            };

            Label k1 = new Label { Text = "Seçilen Araç ID:", Location = new Point(15, 30), AutoSize = true };
            txtSecilenAracId = new TextBox
            {
                Location = new Point(135, 27),
                Width = 65,
                ReadOnly = true,
                BackColor = Color.WhiteSmoke
            };

            txtSecilenAracBilgi = new TextBox
            {
                Location = new Point(205, 27),
                Width = 130,
                ReadOnly = true,
                BackColor = Color.WhiteSmoke
            };

            Label k2 = new Label { Text = "Müşteri Ad Soyad:", Location = new Point(15, 65), AutoSize = true };
            txtMusteri = new TextBox { Location = new Point(135, 62), Width = 200 };

            Label k3 = new Label { Text = "Telefon:", Location = new Point(15, 100), AutoSize = true };
            txtTelefon = new TextBox { Location = new Point(135, 97), Width = 200 };

            Label k4 = new Label { Text = "Başlangıç Tarihi:", Location = new Point(15, 135), AutoSize = true };
            dtpBaslangic = new DateTimePicker
            {
                Location = new Point(135, 132),
                Width = 200,
                Format = DateTimePickerFormat.Short
            };

            Label k5 = new Label { Text = "Gün Sayısı:", Location = new Point(15, 170), AutoSize = true };
            nudGunSayisi = new NumericUpDown
            {
                Location = new Point(135, 167),
                Width = 200,
                Minimum = 0,
                Maximum = 365,
                Value = 1
            };

            Label k6 = new Label { Text = "Toplam Ücret:", Location = new Point(15, 207), AutoSize = true };
            lblToplamUcret = new Label
            {
                Text = "0,00 ₺",
                Location = new Point(135, 205),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            btnHesapla = new Button
            {
                Text = "Ücreti Hesapla",
                Location = new Point(15, 240),
                Size = new Size(155, 32),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnHesapla.Click += btnHesapla_Click;

            btnKirala = new Button
            {
                Text = "KİRALA",
                Location = new Point(180, 240),
                Size = new Size(155, 32),
                BackColor = Color.FromArgb(40, 150, 75),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnKirala.Click += btnKirala_Click;

            btnTeslimAl = new Button
            {
                Text = "SEÇİLİ ARACI TESLİM AL",
                Location = new Point(15, 278),
                Size = new Size(320, 30),
                BackColor = Color.FromArgb(215, 120, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTeslimAl.Click += btnTeslimAl_Click;

            grpKiralama.Controls.AddRange(new Control[]
            {
                k1, txtSecilenAracId, txtSecilenAracBilgi, k2, txtMusteri,
                k3, txtTelefon, k4, dtpBaslangic, k5, nudGunSayisi,
                k6, lblToplamUcret, btnHesapla, btnKirala, btnTeslimAl
            });

            // ================= SAĞ TARAF: FİLTRE & LİSTELER =================
            grpFiltre = new GroupBox
            {
                Text = "Arama, Filtre ve Yönetim",
                Location = new Point(390, 12),
                Size = new Size(760, 65)
            };

            Label f1 = new Label { Text = "Marka / Model:", Location = new Point(12, 28), AutoSize = true };
            txtAra = new TextBox { Location = new Point(112, 25), Width = 140 };

            btnAra = new Button
            {
                Text = "Ara",
                Location = new Point(258, 24),
                Size = new Size(65, 26)
            };
            btnAra.Click += btnAra_Click;

            chkSadeceMusait = new CheckBox
            {
                Text = "Sadece Müsait Araçlar",
                Location = new Point(335, 27),
                AutoSize = true
            };
            chkSadeceMusait.CheckedChanged += chkSadeceMusait_CheckedChanged;

            btnAracSil = new Button
            {
                Text = "Seçili Aracı Sil",
                Location = new Point(495, 24),
                Size = new Size(105, 26),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAracSil.Click += btnAracSil_Click;

            lblToplamGelir = new Label
            {
                Text = "Toplam Gelir: 0,00 ₺",
                Location = new Point(608, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.Navy
            };

            grpFiltre.Controls.AddRange(new Control[]
            {
                f1, txtAra, btnAra, chkSadeceMusait, btnAracSil, lblToplamGelir
            });

            lblAraclarBaslik = new Label
            {
                Text = "Kayıtlı Araçlar (Seçim yapmak için satıra tıklayınız)",
                Location = new Point(390, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            dgvAraclar = new DataGridView
            {
                Location = new Point(390, 108),
                Size = new Size(760, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvAraclar.CellClick += dgvAraclar_CellClick;

            lblKiralamalarBaslik = new Label
            {
                Text = "Kiralama Geçmişi (JOIN: Marka + Model + Müşteri + Toplam Ücret)",
                Location = new Point(390, 400),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            dgvKiralamalar = new DataGridView
            {
                Location = new Point(390, 423),
                Size = new Size(760, 262),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[]
            {
                grpAracEkle, grpKiralama, grpFiltre,
                lblAraclarBaslik, dgvAraclar, lblKiralamalarBaslik, dgvKiralamalar
            });

            this.Load += Form1_Load;
            this.ResumeLayout(false);
        }
    }
}
