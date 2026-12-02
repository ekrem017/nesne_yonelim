using System;
using System.Windows.Forms;
using KutuphaneOtomasyon.Data;
using KutuphaneOtomasyon.Forms;

namespace KutuphaneOtomasyon
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Veritabanı ve tablolar yoksa otomatik oluşturulur
                Veritabani.Hazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}
