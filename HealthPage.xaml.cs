namespace zaleskjn_BMICalculatorApp;

public partial class HealthPage : ContentPage
{
	string Choice;
	double BMI;
	public HealthPage(string choice, double bmi)
	{
		InitializeComponent();
		Choice = choice;
		BMI = bmi;
	}
}