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

    double bmi = 0;
    private void BMICalculation()
    {
        double height = Convert.ToDouble(HeightSlider.Value);
        double weight = Convert.ToDouble(WeightSlider.Value);

        double bmiTop = weight * 703;
        double bmiBottom = height * height;

        bmi = bmiTop / bmiBottom;

        
    }
    private void HealthRecommendations()
    {

        //What user needs to do under certain BMI categories
        string underweight = "  -Increase calorie intake with nutrient-" +
                             "rich foods (e.g., nuts, lean protein, whole grains).\n" +
                             "  -Incorporate strength training " +
                             "to build muscle mass.\n   -Consult a nutritionist " +
                             "if needed.";
        string normalWeight = " -Maintain a balanced diet with proteins, " +
                              "healthy fats, and fiber.\n   -Stay physically " +
                              "active with at least 150 minutes of excersise " +
                              "per week.\n  -Keep regular check-ups to monitor " +
                              "overall health.";
        string overweight = "   -Reduce processed foods and focus on portion control." +
                            "\n -Engage in regular aerobic excercises (e.g., jogging, " +
                            "swimming) and strength training.\n -Drink plenty of water " +
                            "and track your progress.";
        string obese = "    -Consult a doctor for personalized guidence.\n  -Start with " +
                       "low impact excersises (e.g., walking, cycling).\n   -Follow a " +
                       "structured weight-loss meal plan and consider behavioral " +
                       "therapy for lifestyle changes.\n    -Avoid sugary drinks and " +
                       "maintain a consistent sleep schedule.";



        BMICalculation();

        if (choice == "Male")
        {
            if (bmi < 18.5)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Underweight" +
                             "\nRecommendations:\n" + underweight,
                             "Ok");
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Normal Weight" +
                             "\nRecommendations:\n" + normalWeight,
                             "Ok");

            }
            else if (bmi >= 25 && bmi < 30)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Overweight" +
                             "\nRecommendations:\n" + overweight,
                             "Ok");
            }
            else if (bmi >= 30)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Obese" +
                             "\nRecommendations:\n" + obese,
                             "Ok");
            }
        }
        else if (choice == "Female")
        {
            if (bmi < 18)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Underweight" +
                             "\nRecommendations:\n" + underweight,
                             "Ok");
            }
            else if (bmi >= 18 && bmi < 24)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Normal Weight" +
                             "\nRecommendations:\n" + normalWeight,
                             "Ok");
            }
            else if (bmi >= 24 && bmi < 29)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Overweight" +
                             "\nRecommendations:\n" + overweight,
                             "Ok");
            }
            else if (bmi >= 29)
            {
                DisplayAlert("Your Calculated BMI Results Are:",
                             "Gender: " + choice +
                             "\nBMI: " + bmi.ToString().Substring(0, 4) + "\n" +
                             "Health Status: Obese" +
                             "\nRecommendations:\n" + obese,
                             "Ok");
            }
        }

    }
    private void BtnSubmit_Clicked(object sender, EventArgs e)
    {
        //DisplayAlert("Your Calculated BMI Results Are:", "1", "Ok");

        ToResultPage(sender, e);
    }
    //Sends to result page
    async void ToResultPage(object sender, EventArgs e)
    {
        //await DisplayAlert("Your Calculated BMI Results Are:", "2", "Ok");

        await Navigation.PushAsync(new ResultPage());
        //await Shell.Current.GoToAsync(nameof(ResultPage));
    }

}