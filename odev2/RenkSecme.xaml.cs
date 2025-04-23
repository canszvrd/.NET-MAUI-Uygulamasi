namespace odev2;

public partial class RenkSecme : ContentPage
{
	public RenkSecme()
	{
		InitializeComponent();
	}
    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateBackgroundColor();
    }

    private void UpdateBackgroundColor()
    {
        // Slider deðerlerini al
        int red = (int)redSlider.Value;
        int green = (int)greenSlider.Value;
        int blue = (int)blueSlider.Value;

        // Etiketleri güncelle
        redLabel.Text = $"Kýrmýzý: {red}";
        greenLabel.Text = $"Yeþil: {green}";
        blueLabel.Text = $"Mavi: {blue}";

        // Renk kodunu oluþtur
        string colorCode = $"#{red:X2}{green:X2}{blue:X2}";
        colorCodeLabel.Text = colorCode;

        // Arka plan rengini güncelle
        this.BackgroundColor = Color.FromRgb(red, green, blue);
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string renkKodu = colorCodeLabel.Text;
        await Clipboard.SetTextAsync(renkKodu);
        await DisplayAlert("Kopyalandý", $"{renkKodu}", "OK");
    }

    private void OnRandomColorClicked(object sender, EventArgs e)
    {
        // Rastgele deðerler oluþtur
        Random random = new Random();
        redSlider.Value = random.Next(0, 256);
        greenSlider.Value = random.Next(0, 256);
        blueSlider.Value = random.Next(0, 256);

        UpdateBackgroundColor();
    }
}