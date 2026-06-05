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

    private void Btn_Clicked(object sender, EventArgs e)
    {

        DisplayAlert("Your BMI is:", choice, "Ok");

    }

}