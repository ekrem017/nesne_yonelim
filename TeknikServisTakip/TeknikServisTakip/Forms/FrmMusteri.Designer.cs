namespace TeknikServisTakip.Forms;

partial class FrmMusteri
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
        this.lblEposta = new System.Windows.Forms.Label();
        this.txtEposta = new System.Windows.Forms.TextBox();
        this.lblAdres = new System.Windows.Forms.Label();
        this.txtAdres = new System.Windows.Forms.TextBox();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.dgvMusteriler = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)this.dgvMusteriler).BeginInit();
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
        // lblEposta
        this.lblEposta.Name = "lblEposta";
        this.lblEposta.Location = new System.Drawing.Point(20, 136);
        this.lblEposta.Size = new System.Drawing.Size(120, 23);
        this.lblEposta.TabIndex = 4;
        this.lblEposta.Text = "E-posta";
        // txtEposta
        this.txtEposta.Name = "txtEposta";
        this.txtEposta.Location = new System.Drawing.Point(20, 160);
        this.txtEposta.Size = new System.Drawing.Size(220, 23);
        this.txtEposta.TabIndex = 5;
        // lblAdres
        this.lblAdres.Name = "lblAdres";
        this.lblAdres.Location = new System.Drawing.Point(20, 194);
        this.lblAdres.Size = new System.Drawing.Size(120, 23);
        this.lblAdres.TabIndex = 6;
        this.lblAdres.Text = "Adres";
        // txtAdres
        this.txtAdres.Name = "txtAdres";
        this.txtAdres.Location = new System.Drawing.Point(20, 218);
        this.txtAdres.Size = new System.Drawing.Size(220, 70);
        this.txtAdres.TabIndex = 7;
        this.txtAdres.Multiline = true;
        this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        // btnKaydet
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Location = new System.Drawing.Point(20, 304);
        this.btnKaydet.Size = new System.Drawing.Size(220, 34);
        this.btnKaydet.TabIndex = 8;
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnKaydet.ForeColor = System.Drawing.Color.White;
        this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnKaydet.UseVisualStyleBackColor = false;
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        // dgvMusteriler
        this.dgvMusteriler.Name = "dgvMusteriler";
        this.dgvMusteriler.Location = new System.Drawing.Point(260, 20);
        this.dgvMusteriler.Size = new System.Drawing.Size(620, 400);
        this.dgvMusteriler.TabIndex = 9;
        this.dgvMusteriler.AllowUserToAddRows = false;
        this.dgvMusteriler.AllowUserToDeleteRows = false;
        this.dgvMusteriler.ReadOnly = true;
        this.dgvMusteriler.MultiSelect = false;
        this.dgvMusteriler.RowHeadersVisible = false;
        this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
        this.dgvMusteriler.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        // FrmMusteri
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 440);
        this.MinimumSize = new System.Drawing.Size(916, 479);
        this.BackColor = System.Drawing.Color.FromArgb(232, 241, 250);
        this.Controls.Add(this.lblAdSoyad);
        this.Controls.Add(this.txtAdSoyad);
        this.Controls.Add(this.lblTelefon);
        this.Controls.Add(this.txtTelefon);
        this.Controls.Add(this.lblEposta);
        this.Controls.Add(this.txtEposta);
        this.Controls.Add(this.lblAdres);
        this.Controls.Add(this.txtAdres);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.dgvMusteriler);
        this.Name = "FrmMusteri";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Müşteri Yönetimi";
        this.Load += new System.EventHandler(this.FrmMusteri_Load);
        ((System.ComponentModel.ISupportInitialize)this.dgvMusteriler).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblEposta;
    private System.Windows.Forms.TextBox txtEposta;
    private System.Windows.Forms.Label lblAdres;
    private System.Windows.Forms.TextBox txtAdres;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.DataGridView dgvMusteriler;
}
