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
        HealthRecommend();
	}

	public void HealthRecommend()
	{
        //What user needs to do under certain BMI categories
        string underweight = "-Increase calorie intake with nutrient-" +
                             "rich foods (e.g., nuts, lean protein, whole grains).\n" +
                             "  -Incorporate strength training " +
                             "to build muscle mass.\n   -Consult a nutritionist " +
                             "if needed.";
        string normalWeight = "-Maintain a balanced diet with proteins, " +
                              "healthy fats, and fiber.\n   -Stay physically " +
                              "active with at least 150 minutes of excersise " +
                              "per week.\n  -Keep regular check-ups to monitor " +
                              "overall health.";
        string overweight = "-Reduce processed foods and focus on portion control." +
                            "\n -Engage in regular aerobic excercises (e.g., jogging, " +
                            "swimming) and strength training.\n -Drink plenty of water " +
                            "and track your progress.";
        string obese = "-Consult a doctor for personalized guidence.\n  -Start with " +
                       "low impact excersises (e.g., walking, cycling).\n   -Follow a " +
                       "structured weight-loss meal plan and consider behavioral " +
                       "therapy for lifestyle changes.\n    -Avoid sugary drinks and " +
                       "maintain a consistent sleep schedule.";

        if (Choice == "Male")
        {
            if (BMI < 18.5)
            {
                HealthRecommendation.Text = underweight;
            }
            else if (BMI >= 18.5 && BMI < 25)
            {
                HealthRecommendation.Text = normalWeight;
            }
            else if (BMI >= 25 && BMI < 30)
            {
                HealthRecommendation.Text = overweight;
            }
            else if (BMI >= 30)
            {
                HealthRecommendation.Text = obese;
            }
        }
        else
        {
            if (BMI < 18)
            {
                HealthRecommendation.Text = underweight;
            }
            else if (BMI >= 18 && BMI < 24)
            {
                HealthRecommendation.Text = normalWeight;
            }
            else if (BMI >= 24 && BMI < 29)
            {
                HealthRecommendation.Text = overweight;
            }
            else if (BMI >= 29)
            {
                HealthRecommendation.Text = obese;
            }
        }
    }
    private async void BtnSubmit_Clicked(object sender, EventArgs e)
    {
        await ToHealthPage(sender, e);
    }
    //Sends to result page
    async Task ToHealthPage(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BMIApp());
    }
}