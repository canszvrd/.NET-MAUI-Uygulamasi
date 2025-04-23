namespace odev2;

public partial class VKIHesap : ContentPage
{
	public VKIHesap()
	{
		InitializeComponent();
	}
    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        
        int kilo = (int)kiloSlider.Value;
        int boy = (int)boySlider.Value;

        
        kiloLabel.Text = $"Kilo: {kilo} kg";
        boyLabel.Text = $"Boy: {boy} cm";

        
        double boyMetre = boy / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        
        vkiLabel.Text = $"VKÝ: {vki:F2}";
    }
}