
using Microsoft.Maui.Controls.PlatformConfiguration;

namespace zaleskjn_BMICalculatorApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //MainPage = new BMIApp();
            //Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new BMIApp()));
        }
    }
}
