using System.Threading.Tasks;

namespace zaleskjn_BMICalculatorApp;

public partial class BMIApp : ContentPage
{
	public BMIApp()
	{
		InitializeComponent();
	}
    string choice = "Male";

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Male";
        FrameMale.BorderColor = Color.FromArgb("#0a0e29");
        FrameFemale.BorderColor = Color.FromArgb("#fdfdfd");
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        choice = "Female";
        FrameFemale.BorderColor = Color.FromArgb("#0a0e29");
        FrameMale.BorderColor = Color.FromArgb("#fdfdfd");
    }
    //Sets height to bottom label
    private void HeightSlider_Changed(object sender, ValueChangedEventArgs e)
    {
        string height = HeightSlider.Value.ToString();
        LblHeight.Text = height.Substring(0, 6);
    }
    //Sets weight to bottom label
    private void WeightSlider_Changed(object sender, ValueChangedEventArgs e)
    {
        string height = WeightSlider.Value.ToString();
        LblWeight.Text = height.Substring(0, 6);
    }
    private void BtnSubmit_Clicked(object sender, EventArgs e)
    {
        ToResultPage(sender, e);
    }
    //Sends to result page
    async void ToResultPage(object sender, EventArgs e)
    {
        double height = HeightSlider.Value;
        double weight = WeightSlider.Value;

        await Navigation.PushAsync(new ResultPage(choice, height, weight));
    }
}