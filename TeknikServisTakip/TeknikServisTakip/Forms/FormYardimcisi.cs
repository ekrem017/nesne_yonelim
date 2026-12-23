namespace TeknikServisTakip.Forms;

/// <summary>Formlarda ortak kullanılan mesaj ve hata yönetimi.</summary>
internal static class FormYardimcisi
{
    /// <summary>İşlemi çalıştırır; hata olursa anlaşılır mesaj gösterir. Başarılıysa true döner.</summary>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata) when (hata is ArgumentException || hata is InvalidOperationException)
        {
            // Doğrulama ve iş kuralı hataları
            MessageBox.Show(hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception hata)
        {
            MessageBox.Show("Veritabanı işlemi sırasında bir hata oluştu:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    public static void Bilgi(string mesaj) =>
        MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
