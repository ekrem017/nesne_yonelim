namespace TeknikServisTakip.Forms;

partial class FrmAnaMenu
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
        this.lblBaslik = new System.Windows.Forms.Label();
        this.btnMusteri = new System.Windows.Forms.Button();
        this.btnPersonel = new System.Windows.Forms.Button();
        this.btnIsEmri = new System.Windows.Forms.Button();
        this.btnTakip = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblBaslik
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Location = new System.Drawing.Point(30, 20);
        this.lblBaslik.Size = new System.Drawing.Size(300, 30);
        this.lblBaslik.TabIndex = 0;
        this.lblBaslik.Text = "Akıllı Teknik Servis Takip";
        // btnMusteri
        this.btnMusteri.Name = "btnMusteri";
        this.btnMusteri.Location = new System.Drawing.Point(70, 70);
        this.btnMusteri.Size = new System.Drawing.Size(220, 40);
        this.btnMusteri.TabIndex = 1;
        this.btnMusteri.Text = "Müşteri Yönetimi";
        this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnMusteri.ForeColor = System.Drawing.Color.White;
        this.btnMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMusteri.UseVisualStyleBackColor = false;
        this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
        // btnPersonel
        this.btnPersonel.Name = "btnPersonel";
        this.btnPersonel.Location = new System.Drawing.Point(70, 120);
        this.btnPersonel.Size = new System.Drawing.Size(220, 40);
        this.btnPersonel.TabIndex = 2;
        this.btnPersonel.Text = "Personel Yönetimi";
        this.btnPersonel.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnPersonel.ForeColor = System.Drawing.Color.White;
        this.btnPersonel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPersonel.UseVisualStyleBackColor = false;
        this.btnPersonel.Click += new System.EventHandler(this.btnPersonel_Click);
        // btnIsEmri
        this.btnIsEmri.Name = "btnIsEmri";
        this.btnIsEmri.Location = new System.Drawing.Point(70, 170);
        this.btnIsEmri.Size = new System.Drawing.Size(220, 40);
        this.btnIsEmri.TabIndex = 3;
        this.btnIsEmri.Text = "Yeni İş Emri";
        this.btnIsEmri.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnIsEmri.ForeColor = System.Drawing.Color.White;
        this.btnIsEmri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnIsEmri.UseVisualStyleBackColor = false;
        this.btnIsEmri.Click += new System.EventHandler(this.btnIsEmri_Click);
        // btnTakip
        this.btnTakip.Name = "btnTakip";
        this.btnTakip.Location = new System.Drawing.Point(70, 220);
        this.btnTakip.Size = new System.Drawing.Size(220, 40);
        this.btnTakip.TabIndex = 4;
        this.btnTakip.Text = "İş Emri Takip";
        this.btnTakip.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnTakip.ForeColor = System.Drawing.Color.White;
        this.btnTakip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTakip.UseVisualStyleBackColor = false;
        this.btnTakip.Click += new System.EventHandler(this.btnTakip_Click);
        // FrmAnaMenu
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(360, 300);
        this.MinimumSize = new System.Drawing.Size(376, 339);
        this.BackColor = System.Drawing.Color.FromArgb(232, 241, 250);
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.btnMusteri);
        this.Controls.Add(this.btnPersonel);
        this.Controls.Add(this.btnIsEmri);
        this.Controls.Add(this.btnTakip);
        this.Name = "FrmAnaMenu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Teknik Servis Takip";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Button btnMusteri;
    private System.Windows.Forms.Button btnPersonel;
    private System.Windows.Forms.Button btnIsEmri;
    private System.Windows.Forms.Button btnTakip;
}
