namespace TeknikServisTakip.Forms;

partial class FrmTakip
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblDurumFiltre = new System.Windows.Forms.Label();
        this.cmbDurumFiltre = new System.Windows.Forms.ComboBox();
        this.lblArama = new System.Windows.Forms.Label();
        this.txtArama = new System.Windows.Forms.TextBox();
        this.btnCihazBilgileri = new System.Windows.Forms.Button();
        this.lblOzet = new System.Windows.Forms.Label();
        this.dgvIsEmirleri = new System.Windows.Forms.DataGridView();
        this.lblDetay = new System.Windows.Forms.Label();
        this.lblYeniDurum = new System.Windows.Forms.Label();
        this.cmbYeniDurum = new System.Windows.Forms.ComboBox();
        this.lblYapilan = new System.Windows.Forms.Label();
        this.txtYapilanIslem = new System.Windows.Forms.TextBox();
        this.btnGuncelle = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)this.dgvIsEmirleri).BeginInit();
        this.SuspendLayout();
        // lblDurumFiltre
        this.lblDurumFiltre.Name = "lblDurumFiltre";
        this.lblDurumFiltre.Location = new System.Drawing.Point(20, 16);
        this.lblDurumFiltre.Size = new System.Drawing.Size(50, 23);
        this.lblDurumFiltre.TabIndex = 0;
        this.lblDurumFiltre.Text = "Durum";
        // cmbDurumFiltre
        this.cmbDurumFiltre.Name = "cmbDurumFiltre";
        this.cmbDurumFiltre.Location = new System.Drawing.Point(75, 12);
        this.cmbDurumFiltre.Size = new System.Drawing.Size(170, 23);
        this.cmbDurumFiltre.TabIndex = 1;
        this.cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.Filtre_Degisti);
        // lblArama
        this.lblArama.Name = "lblArama";
        this.lblArama.Location = new System.Drawing.Point(270, 16);
        this.lblArama.Size = new System.Drawing.Size(110, 23);
        this.lblArama.TabIndex = 2;
        this.lblArama.Text = "Müşteri / Seri No";
        // txtArama
        this.txtArama.Name = "txtArama";
        this.txtArama.Location = new System.Drawing.Point(385, 12);
        this.txtArama.Size = new System.Drawing.Size(250, 23);
        this.txtArama.TabIndex = 3;
        this.txtArama.TextChanged += new System.EventHandler(this.Filtre_Degisti);
        // btnCihazBilgileri
        this.btnCihazBilgileri.Name = "btnCihazBilgileri";
        this.btnCihazBilgileri.Location = new System.Drawing.Point(870, 8);
        this.btnCihazBilgileri.Size = new System.Drawing.Size(210, 30);
        this.btnCihazBilgileri.TabIndex = 4;
        this.btnCihazBilgileri.Text = "Tüm Cihaz Bilgileri";
        this.btnCihazBilgileri.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnCihazBilgileri.ForeColor = System.Drawing.Color.White;
        this.btnCihazBilgileri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCihazBilgileri.UseVisualStyleBackColor = false;
        this.btnCihazBilgileri.Click += new System.EventHandler(this.btnCihazBilgileri_Click);
        // lblOzet
        this.lblOzet.Name = "lblOzet";
        this.lblOzet.Location = new System.Drawing.Point(20, 48);
        this.lblOzet.Size = new System.Drawing.Size(1060, 24);
        this.lblOzet.TabIndex = 5;
        this.lblOzet.Text = "";
        // dgvIsEmirleri
        this.dgvIsEmirleri.Name = "dgvIsEmirleri";
        this.dgvIsEmirleri.Location = new System.Drawing.Point(20, 80);
        this.dgvIsEmirleri.Size = new System.Drawing.Size(1060, 340);
        this.dgvIsEmirleri.TabIndex = 6;
        this.dgvIsEmirleri.AllowUserToAddRows = false;
        this.dgvIsEmirleri.AllowUserToDeleteRows = false;
        this.dgvIsEmirleri.ReadOnly = true;
        this.dgvIsEmirleri.MultiSelect = false;
        this.dgvIsEmirleri.RowHeadersVisible = false;
        this.dgvIsEmirleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvIsEmirleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvIsEmirleri.BackgroundColor = System.Drawing.Color.White;
        this.dgvIsEmirleri.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvIsEmirleri.SelectionChanged += new System.EventHandler(this.dgvIsEmirleri_SelectionChanged);
        // lblDetay
        this.lblDetay.Name = "lblDetay";
        this.lblDetay.Location = new System.Drawing.Point(20, 428);
        this.lblDetay.Size = new System.Drawing.Size(1060, 40);
        this.lblDetay.TabIndex = 7;
        this.lblDetay.Text = "";
        this.lblDetay.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        // lblYeniDurum
        this.lblYeniDurum.Name = "lblYeniDurum";
        this.lblYeniDurum.Location = new System.Drawing.Point(20, 480);
        this.lblYeniDurum.Size = new System.Drawing.Size(90, 23);
        this.lblYeniDurum.TabIndex = 8;
        this.lblYeniDurum.Text = "Yeni Durum";
        this.lblYeniDurum.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        // cmbYeniDurum
        this.cmbYeniDurum.Name = "cmbYeniDurum";
        this.cmbYeniDurum.Location = new System.Drawing.Point(115, 476);
        this.cmbYeniDurum.Size = new System.Drawing.Size(170, 23);
        this.cmbYeniDurum.TabIndex = 9;
        this.cmbYeniDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbYeniDurum.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        // lblYapilan
        this.lblYapilan.Name = "lblYapilan";
        this.lblYapilan.Location = new System.Drawing.Point(20, 514);
        this.lblYapilan.Size = new System.Drawing.Size(90, 23);
        this.lblYapilan.TabIndex = 10;
        this.lblYapilan.Text = "Yapılan İşlem";
        this.lblYapilan.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        // txtYapilanIslem
        this.txtYapilanIslem.Name = "txtYapilanIslem";
        this.txtYapilanIslem.Location = new System.Drawing.Point(115, 512);
        this.txtYapilanIslem.Size = new System.Drawing.Size(965, 50);
        this.txtYapilanIslem.TabIndex = 11;
        this.txtYapilanIslem.Multiline = true;
        this.txtYapilanIslem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtYapilanIslem.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        // btnGuncelle
        this.btnGuncelle.Name = "btnGuncelle";
        this.btnGuncelle.Location = new System.Drawing.Point(115, 572);
        this.btnGuncelle.Size = new System.Drawing.Size(170, 34);
        this.btnGuncelle.TabIndex = 12;
        this.btnGuncelle.Text = "Güncelle";
        this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnGuncelle.ForeColor = System.Drawing.Color.White;
        this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGuncelle.UseVisualStyleBackColor = false;
        this.btnGuncelle.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
        // FrmTakip
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 620);
        this.MinimumSize = new System.Drawing.Size(1116, 659);
        this.BackColor = System.Drawing.Color.FromArgb(232, 241, 250);
        this.Controls.Add(this.lblDurumFiltre);
        this.Controls.Add(this.cmbDurumFiltre);
        this.Controls.Add(this.lblArama);
        this.Controls.Add(this.txtArama);
        this.Controls.Add(this.btnCihazBilgileri);
        this.Controls.Add(this.lblOzet);
        this.Controls.Add(this.dgvIsEmirleri);
        this.Controls.Add(this.lblDetay);
        this.Controls.Add(this.lblYeniDurum);
        this.Controls.Add(this.cmbYeniDurum);
        this.Controls.Add(this.lblYapilan);
        this.Controls.Add(this.txtYapilanIslem);
        this.Controls.Add(this.btnGuncelle);
        this.Name = "FrmTakip";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "İş Emri Takip";
        this.Load += new System.EventHandler(this.FrmTakip_Load);
        ((System.ComponentModel.ISupportInitialize)this.dgvIsEmirleri).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblDurumFiltre;
    private System.Windows.Forms.ComboBox cmbDurumFiltre;
    private System.Windows.Forms.Label lblArama;
    private System.Windows.Forms.TextBox txtArama;
    private System.Windows.Forms.Button btnCihazBilgileri;
    private System.Windows.Forms.Label lblOzet;
    private System.Windows.Forms.DataGridView dgvIsEmirleri;
    private System.Windows.Forms.Label lblDetay;
    private System.Windows.Forms.Label lblYeniDurum;
    private System.Windows.Forms.ComboBox cmbYeniDurum;
    private System.Windows.Forms.Label lblYapilan;
    private System.Windows.Forms.TextBox txtYapilanIslem;
    private System.Windows.Forms.Button btnGuncelle;
}
