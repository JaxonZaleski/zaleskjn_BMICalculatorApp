namespace zaleskjn_BMICalculatorApp;

public partial class ResultPage : ContentPage
{
    public string Choice;
    public double Height = 0;
    public double Weight = 0;
    public string category = "";
    double bmi = 0;
    public ResultPage(string choice, double height, double weight)
	{
		InitializeComponent();

        Height = height;
        Weight = weight;
        Choice = choice;
        BMICalculation();
	}
    //Calculates BMI
    private void BMICalculation()
    {
        double bmiTop = Weight * 703;
        double bmiBottom = Height * Height;

        bmi = bmiTop / bmiBottom;

        category = HealthCategory();

        bmiCalc.Text = "Calculated BMI: " + bmi.ToString().Substring(0,5);
        bmiCategory.Text = "BMI Category: " + category;
    }
    private string HealthCategory()
    {
        if (Choice == "Male")
        {
            if (bmi < 18.5)
            {
                return "Underweight";
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                return "Normal Weight";
            }
            else if (bmi >= 25 && bmi < 30)
            {
                return "Overweight";
            }
            else if (bmi >= 30)
            {
                return "Obese";
            }
            return "";
        }
        else
        {
            if (bmi < 18)
            {
                return "underweight";
            }
            else if (bmi >= 18 && bmi < 24)
            {
                return "Normal Weight";
            }
            else if (bmi >= 24 && bmi < 29)
            {
                return "Overweight";
            }
            else if (bmi >= 29)
            {
                return "underweight";
            }
            return "";
        }
    }    
    private async void BtnSubmit_Clicked(object sender, EventArgs e)
    {
        await ToHealthPage(sender, e);
    }
    //Sends to result page
    async Task ToHealthPage(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HealthPage(Choice, bmi));
    }
}