namespace odev2;

public partial class KrediHesap : ContentPage
{
	public KrediHesap()
	{
		InitializeComponent();
	}

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)e.NewValue;
        vadeLabel.Text = $"Seçilen Vade: {vade} Ay";
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        try
        {
            // Kullanýcýdan giriþ bilgilerini al
            string krediTuru = krediTuruPicker.SelectedItem?.ToString();
            double krediTutari = double.Parse(krediTutariEntry.Text);
            double faizOrani = double.Parse(faizOraniEntry.Text) / 100;
            int vade = (int)vadeSlider.Value;

            // Basit bir kredi hesaplama (Aylýk ödeme formülü)
            double aylikFaizOrani = faizOrani / 12;
            double aylikOdeme = (krediTutari * aylikFaizOrani) / (1 - Math.Pow(1 + aylikFaizOrani, -vade));

            // Sonucu kullanýcýya göster
            sonucLabel.Text = $"Aylýk Ödeme: {aylikOdeme:F2} TL";
        }
        catch (Exception ex)
        {
            // Hatalarý yakala ve kullanýcýya hata mesajý göster
            sonucLabel.Text = $"Hata: {ex.Message}";
        }
    }
}