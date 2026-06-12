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

        //What user needs to do under certain BMI categories
        //string underweight = "  -Increase calorie intake with nutrient-" +
        //                     "rich foods (e.g., nuts, lean protein, whole grains).\n" +
        //                     "  -Incorporate strength training " +
        //                     "to build muscle mass.\n   -Consult a nutritionist " +
        //                     "if needed.";
        //string normalWeight = " -Maintain a balanced diet with proteins, " +
        //                      "healthy fats, and fiber.\n   -Stay physically " +
        //                      "active with at least 150 minutes of excersise " +
        //                      "per week.\n  -Keep regular check-ups to monitor " +
        //                      "overall health.";
        //string overweight = "   -Reduce processed foods and focus on portion control." +
        //                    "\n -Engage in regular aerobic excercises (e.g., jogging, " +
        //                    "swimming) and strength training.\n -Drink plenty of water " +
        //                    "and track your progress.";
        //string obese = "    -Consult a doctor for personalized guidence.\n  -Start with " +
        //               "low impact excersises (e.g., walking, cycling).\n   -Follow a " +
        //               "structured weight-loss meal plan and consider behavioral " +
        //               "therapy for lifestyle changes.\n    -Avoid sugary drinks and " +
        //               "maintain a consistent sleep schedule.";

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
        await Navigation.PushAsync(new HealthPage(category, bmi));
    }

}