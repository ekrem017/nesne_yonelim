using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;

namespace TeknikServisTakip;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Veritabani.Hazirla();
        }
        catch (Exception hata)
        {
            MessageBox.Show("Veritabanı hazırlanamadı:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FrmAnaMenu());
    }
}
