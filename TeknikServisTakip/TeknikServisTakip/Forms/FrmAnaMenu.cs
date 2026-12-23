namespace TeknikServisTakip.Forms;

public partial class FrmAnaMenu : Form
{
    public FrmAnaMenu()
    {
        InitializeComponent();
        lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(16, 38, 77);
        lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
    }

    private void btnMusteri_Click(object sender, EventArgs e) => Ac(new FrmMusteri());
    private void btnPersonel_Click(object sender, EventArgs e) => Ac(new FrmPersonel());
    private void btnIsEmri_Click(object sender, EventArgs e) => Ac(new FrmIsEmri());
    private void btnTakip_Click(object sender, EventArgs e) => Ac(new FrmTakip());

    private void Ac(Form form)
    {
        using (form)
            form.ShowDialog(this);
    }
}
