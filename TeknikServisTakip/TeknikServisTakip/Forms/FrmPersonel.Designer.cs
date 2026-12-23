namespace TeknikServisTakip.Forms;

partial class FrmPersonel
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
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblPersonelNo = new System.Windows.Forms.Label();
        this.txtPersonelNo = new System.Windows.Forms.TextBox();
        this.lblUzmanlik = new System.Windows.Forms.Label();
        this.txtUzmanlik = new System.Windows.Forms.TextBox();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.dgvPersoneller = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)this.dgvPersoneller).BeginInit();
        this.SuspendLayout();
        // lblAdSoyad
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Location = new System.Drawing.Point(20, 20);
        this.lblAdSoyad.Size = new System.Drawing.Size(120, 23);
        this.lblAdSoyad.TabIndex = 0;
        this.lblAdSoyad.Text = "Ad Soyad";
        // txtAdSoyad
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Location = new System.Drawing.Point(20, 44);
        this.txtAdSoyad.Size = new System.Drawing.Size(220, 23);
        this.txtAdSoyad.TabIndex = 1;
        // lblTelefon
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Location = new System.Drawing.Point(20, 78);
        this.lblTelefon.Size = new System.Drawing.Size(120, 23);
        this.lblTelefon.TabIndex = 2;
        this.lblTelefon.Text = "Telefon";
        // txtTelefon
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.Location = new System.Drawing.Point(20, 102);
        this.txtTelefon.Size = new System.Drawing.Size(220, 23);
        this.txtTelefon.TabIndex = 3;
        // lblPersonelNo
        this.lblPersonelNo.Name = "lblPersonelNo";
        this.lblPersonelNo.Location = new System.Drawing.Point(20, 136);
        this.lblPersonelNo.Size = new System.Drawing.Size(120, 23);
        this.lblPersonelNo.TabIndex = 4;
        this.lblPersonelNo.Text = "Personel No";
        // txtPersonelNo
        this.txtPersonelNo.Name = "txtPersonelNo";
        this.txtPersonelNo.Location = new System.Drawing.Point(20, 160);
        this.txtPersonelNo.Size = new System.Drawing.Size(220, 23);
        this.txtPersonelNo.TabIndex = 5;
        // lblUzmanlik
        this.lblUzmanlik.Name = "lblUzmanlik";
        this.lblUzmanlik.Location = new System.Drawing.Point(20, 194);
        this.lblUzmanlik.Size = new System.Drawing.Size(120, 23);
        this.lblUzmanlik.TabIndex = 6;
        this.lblUzmanlik.Text = "Uzmanlık";
        // txtUzmanlik
        this.txtUzmanlik.Name = "txtUzmanlik";
        this.txtUzmanlik.Location = new System.Drawing.Point(20, 218);
        this.txtUzmanlik.Size = new System.Drawing.Size(220, 23);
        this.txtUzmanlik.TabIndex = 7;
        // btnKaydet
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Location = new System.Drawing.Point(20, 260);
        this.btnKaydet.Size = new System.Drawing.Size(220, 34);
        this.btnKaydet.TabIndex = 8;
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnKaydet.ForeColor = System.Drawing.Color.White;
        this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnKaydet.UseVisualStyleBackColor = false;
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        // dgvPersoneller
        this.dgvPersoneller.Name = "dgvPersoneller";
        this.dgvPersoneller.Location = new System.Drawing.Point(260, 20);
        this.dgvPersoneller.Size = new System.Drawing.Size(620, 400);
        this.dgvPersoneller.TabIndex = 9;
        this.dgvPersoneller.AllowUserToAddRows = false;
        this.dgvPersoneller.AllowUserToDeleteRows = false;
        this.dgvPersoneller.ReadOnly = true;
        this.dgvPersoneller.MultiSelect = false;
        this.dgvPersoneller.RowHeadersVisible = false;
        this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPersoneller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPersoneller.BackgroundColor = System.Drawing.Color.White;
        this.dgvPersoneller.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        // FrmPersonel
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 440);
        this.MinimumSize = new System.Drawing.Size(916, 479);
        this.BackColor = System.Drawing.Color.FromArgb(232, 241, 250);
        this.Controls.Add(this.lblAdSoyad);
        this.Controls.Add(this.txtAdSoyad);
        this.Controls.Add(this.lblTelefon);
        this.Controls.Add(this.txtTelefon);
        this.Controls.Add(this.lblPersonelNo);
        this.Controls.Add(this.txtPersonelNo);
        this.Controls.Add(this.lblUzmanlik);
        this.Controls.Add(this.txtUzmanlik);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.dgvPersoneller);
        this.Name = "FrmPersonel";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Personel Yönetimi";
        this.Load += new System.EventHandler(this.FrmPersonel_Load);
        ((System.ComponentModel.ISupportInitialize)this.dgvPersoneller).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblPersonelNo;
    private System.Windows.Forms.TextBox txtPersonelNo;
    private System.Windows.Forms.Label lblUzmanlik;
    private System.Windows.Forms.TextBox txtUzmanlik;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.DataGridView dgvPersoneller;
}
