namespace TeknikServisTakip.Forms;

partial class FrmIsEmri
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
        this.lblMusteri = new System.Windows.Forms.Label();
        this.cmbMusteri = new System.Windows.Forms.ComboBox();
        this.lblCihaz = new System.Windows.Forms.Label();
        this.cmbCihaz = new System.Windows.Forms.ComboBox();
        this.lblTur = new System.Windows.Forms.Label();
        this.cmbCihazTuru = new System.Windows.Forms.ComboBox();
        this.lblMarka = new System.Windows.Forms.Label();
        this.txtMarka = new System.Windows.Forms.TextBox();
        this.lblModel = new System.Windows.Forms.Label();
        this.txtModel = new System.Windows.Forms.TextBox();
        this.lblSeriNo = new System.Windows.Forms.Label();
        this.txtSeriNo = new System.Windows.Forms.TextBox();
        this.lblRam = new System.Windows.Forms.Label();
        this.txtRam = new System.Windows.Forms.TextBox();
        this.lblIslemci = new System.Windows.Forms.Label();
        this.txtIslemci = new System.Windows.Forms.TextBox();
        this.lblIsletim = new System.Windows.Forms.Label();
        this.txtIsletimSistemi = new System.Windows.Forms.TextBox();
        this.lblPersonel = new System.Windows.Forms.Label();
        this.cmbPersonel = new System.Windows.Forms.ComboBox();
        this.lblAriza = new System.Windows.Forms.Label();
        this.txtAriza = new System.Windows.Forms.TextBox();
        this.lblUcret = new System.Windows.Forms.Label();
        this.txtUcret = new System.Windows.Forms.TextBox();
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtpTeslim = new System.Windows.Forms.DateTimePicker();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblMusteri
        this.lblMusteri.Name = "lblMusteri";
        this.lblMusteri.Location = new System.Drawing.Point(30, 24);
        this.lblMusteri.Size = new System.Drawing.Size(120, 23);
        this.lblMusteri.TabIndex = 0;
        this.lblMusteri.Text = "Müşteri";
        // cmbMusteri
        this.cmbMusteri.Name = "cmbMusteri";
        this.cmbMusteri.Location = new System.Drawing.Point(160, 20);
        this.cmbMusteri.Size = new System.Drawing.Size(450, 23);
        this.cmbMusteri.TabIndex = 1;
        this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbMusteri.SelectedIndexChanged += new System.EventHandler(this.cmbMusteri_SelectedIndexChanged);
        // lblCihaz
        this.lblCihaz.Name = "lblCihaz";
        this.lblCihaz.Location = new System.Drawing.Point(30, 60);
        this.lblCihaz.Size = new System.Drawing.Size(120, 23);
        this.lblCihaz.TabIndex = 2;
        this.lblCihaz.Text = "Kayıtlı Cihaz";
        // cmbCihaz
        this.cmbCihaz.Name = "cmbCihaz";
        this.cmbCihaz.Location = new System.Drawing.Point(160, 56);
        this.cmbCihaz.Size = new System.Drawing.Size(450, 23);
        this.cmbCihaz.TabIndex = 3;
        this.cmbCihaz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCihaz.SelectedIndexChanged += new System.EventHandler(this.cmbCihaz_SelectedIndexChanged);
        // lblTur
        this.lblTur.Name = "lblTur";
        this.lblTur.Location = new System.Drawing.Point(30, 96);
        this.lblTur.Size = new System.Drawing.Size(120, 23);
        this.lblTur.TabIndex = 4;
        this.lblTur.Text = "Cihaz Türü";
        // cmbCihazTuru
        this.cmbCihazTuru.Name = "cmbCihazTuru";
        this.cmbCihazTuru.Location = new System.Drawing.Point(160, 92);
        this.cmbCihazTuru.Size = new System.Drawing.Size(220, 23);
        this.cmbCihazTuru.TabIndex = 5;
        this.cmbCihazTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCihazTuru.SelectedIndexChanged += new System.EventHandler(this.cmbCihazTuru_SelectedIndexChanged);
        // lblMarka
        this.lblMarka.Name = "lblMarka";
        this.lblMarka.Location = new System.Drawing.Point(30, 132);
        this.lblMarka.Size = new System.Drawing.Size(120, 23);
        this.lblMarka.TabIndex = 6;
        this.lblMarka.Text = "Marka";
        // txtMarka
        this.txtMarka.Name = "txtMarka";
        this.txtMarka.Location = new System.Drawing.Point(160, 128);
        this.txtMarka.Size = new System.Drawing.Size(220, 23);
        this.txtMarka.TabIndex = 7;
        // lblModel
        this.lblModel.Name = "lblModel";
        this.lblModel.Location = new System.Drawing.Point(30, 168);
        this.lblModel.Size = new System.Drawing.Size(120, 23);
        this.lblModel.TabIndex = 8;
        this.lblModel.Text = "Model";
        // txtModel
        this.txtModel.Name = "txtModel";
        this.txtModel.Location = new System.Drawing.Point(160, 164);
        this.txtModel.Size = new System.Drawing.Size(220, 23);
        this.txtModel.TabIndex = 9;
        // lblSeriNo
        this.lblSeriNo.Name = "lblSeriNo";
        this.lblSeriNo.Location = new System.Drawing.Point(30, 204);
        this.lblSeriNo.Size = new System.Drawing.Size(120, 23);
        this.lblSeriNo.TabIndex = 10;
        this.lblSeriNo.Text = "Seri No";
        // txtSeriNo
        this.txtSeriNo.Name = "txtSeriNo";
        this.txtSeriNo.Location = new System.Drawing.Point(160, 200);
        this.txtSeriNo.Size = new System.Drawing.Size(220, 23);
        this.txtSeriNo.TabIndex = 11;
        // lblRam
        this.lblRam.Name = "lblRam";
        this.lblRam.Location = new System.Drawing.Point(30, 240);
        this.lblRam.Size = new System.Drawing.Size(120, 23);
        this.lblRam.TabIndex = 12;
        this.lblRam.Text = "RAM (GB)";
        // txtRam
        this.txtRam.Name = "txtRam";
        this.txtRam.Location = new System.Drawing.Point(160, 236);
        this.txtRam.Size = new System.Drawing.Size(220, 23);
        this.txtRam.TabIndex = 13;
        // lblIslemci
        this.lblIslemci.Name = "lblIslemci";
        this.lblIslemci.Location = new System.Drawing.Point(30, 276);
        this.lblIslemci.Size = new System.Drawing.Size(120, 23);
        this.lblIslemci.TabIndex = 14;
        this.lblIslemci.Text = "İşlemci";
        // txtIslemci
        this.txtIslemci.Name = "txtIslemci";
        this.txtIslemci.Location = new System.Drawing.Point(160, 272);
        this.txtIslemci.Size = new System.Drawing.Size(220, 23);
        this.txtIslemci.TabIndex = 15;
        // lblIsletim
        this.lblIsletim.Name = "lblIsletim";
        this.lblIsletim.Location = new System.Drawing.Point(30, 312);
        this.lblIsletim.Size = new System.Drawing.Size(120, 23);
        this.lblIsletim.TabIndex = 16;
        this.lblIsletim.Text = "İşletim Sistemi";
        // txtIsletimSistemi
        this.txtIsletimSistemi.Name = "txtIsletimSistemi";
        this.txtIsletimSistemi.Location = new System.Drawing.Point(160, 308);
        this.txtIsletimSistemi.Size = new System.Drawing.Size(220, 23);
        this.txtIsletimSistemi.TabIndex = 17;
        // lblPersonel
        this.lblPersonel.Name = "lblPersonel";
        this.lblPersonel.Location = new System.Drawing.Point(30, 348);
        this.lblPersonel.Size = new System.Drawing.Size(120, 23);
        this.lblPersonel.TabIndex = 18;
        this.lblPersonel.Text = "Personel";
        // cmbPersonel
        this.cmbPersonel.Name = "cmbPersonel";
        this.cmbPersonel.Location = new System.Drawing.Point(160, 344);
        this.cmbPersonel.Size = new System.Drawing.Size(450, 23);
        this.cmbPersonel.TabIndex = 19;
        this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        // lblAriza
        this.lblAriza.Name = "lblAriza";
        this.lblAriza.Location = new System.Drawing.Point(30, 384);
        this.lblAriza.Size = new System.Drawing.Size(120, 23);
        this.lblAriza.TabIndex = 20;
        this.lblAriza.Text = "Arıza Açıklaması";
        // txtAriza
        this.txtAriza.Name = "txtAriza";
        this.txtAriza.Location = new System.Drawing.Point(160, 380);
        this.txtAriza.Size = new System.Drawing.Size(450, 60);
        this.txtAriza.TabIndex = 21;
        this.txtAriza.Multiline = true;
        this.txtAriza.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        // lblUcret
        this.lblUcret.Name = "lblUcret";
        this.lblUcret.Location = new System.Drawing.Point(30, 456);
        this.lblUcret.Size = new System.Drawing.Size(120, 23);
        this.lblUcret.TabIndex = 22;
        this.lblUcret.Text = "Tahmini Ücret (TL)";
        // txtUcret
        this.txtUcret.Name = "txtUcret";
        this.txtUcret.Location = new System.Drawing.Point(160, 452);
        this.txtUcret.Size = new System.Drawing.Size(220, 23);
        this.txtUcret.TabIndex = 23;
        // lblTarih
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Location = new System.Drawing.Point(390, 456);
        this.lblTarih.Size = new System.Drawing.Size(80, 23);
        this.lblTarih.TabIndex = 24;
        this.lblTarih.Text = "Teslim Tarihi";
        // dtpTeslim
        this.dtpTeslim.Name = "dtpTeslim";
        this.dtpTeslim.Location = new System.Drawing.Point(480, 452);
        this.dtpTeslim.Size = new System.Drawing.Size(130, 23);
        this.dtpTeslim.TabIndex = 25;
        // btnKaydet
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Location = new System.Drawing.Point(160, 492);
        this.btnKaydet.Size = new System.Drawing.Size(450, 34);
        this.btnKaydet.TabIndex = 26;
        this.btnKaydet.Text = "İş Emrini Kaydet";
        this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnKaydet.ForeColor = System.Drawing.Color.White;
        this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnKaydet.UseVisualStyleBackColor = false;
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        // FrmIsEmri
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(640, 540);
        this.MinimumSize = new System.Drawing.Size(656, 579);
        this.BackColor = System.Drawing.Color.FromArgb(232, 241, 250);
        this.Controls.Add(this.lblMusteri);
        this.Controls.Add(this.cmbMusteri);
        this.Controls.Add(this.lblCihaz);
        this.Controls.Add(this.cmbCihaz);
        this.Controls.Add(this.lblTur);
        this.Controls.Add(this.cmbCihazTuru);
        this.Controls.Add(this.lblMarka);
        this.Controls.Add(this.txtMarka);
        this.Controls.Add(this.lblModel);
        this.Controls.Add(this.txtModel);
        this.Controls.Add(this.lblSeriNo);
        this.Controls.Add(this.txtSeriNo);
        this.Controls.Add(this.lblRam);
        this.Controls.Add(this.txtRam);
        this.Controls.Add(this.lblIslemci);
        this.Controls.Add(this.txtIslemci);
        this.Controls.Add(this.lblIsletim);
        this.Controls.Add(this.txtIsletimSistemi);
        this.Controls.Add(this.lblPersonel);
        this.Controls.Add(this.cmbPersonel);
        this.Controls.Add(this.lblAriza);
        this.Controls.Add(this.txtAriza);
        this.Controls.Add(this.lblUcret);
        this.Controls.Add(this.txtUcret);
        this.Controls.Add(this.lblTarih);
        this.Controls.Add(this.dtpTeslim);
        this.Controls.Add(this.btnKaydet);
        this.Name = "FrmIsEmri";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Yeni İş Emri";
        this.Load += new System.EventHandler(this.FrmIsEmri_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblMusteri;
    private System.Windows.Forms.ComboBox cmbMusteri;
    private System.Windows.Forms.Label lblCihaz;
    private System.Windows.Forms.ComboBox cmbCihaz;
    private System.Windows.Forms.Label lblTur;
    private System.Windows.Forms.ComboBox cmbCihazTuru;
    private System.Windows.Forms.Label lblMarka;
    private System.Windows.Forms.TextBox txtMarka;
    private System.Windows.Forms.Label lblModel;
    private System.Windows.Forms.TextBox txtModel;
    private System.Windows.Forms.Label lblSeriNo;
    private System.Windows.Forms.TextBox txtSeriNo;
    private System.Windows.Forms.Label lblRam;
    private System.Windows.Forms.TextBox txtRam;
    private System.Windows.Forms.Label lblIslemci;
    private System.Windows.Forms.TextBox txtIslemci;
    private System.Windows.Forms.Label lblIsletim;
    private System.Windows.Forms.TextBox txtIsletimSistemi;
    private System.Windows.Forms.Label lblPersonel;
    private System.Windows.Forms.ComboBox cmbPersonel;
    private System.Windows.Forms.Label lblAriza;
    private System.Windows.Forms.TextBox txtAriza;
    private System.Windows.Forms.Label lblUcret;
    private System.Windows.Forms.TextBox txtUcret;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtpTeslim;
    private System.Windows.Forms.Button btnKaydet;
}
