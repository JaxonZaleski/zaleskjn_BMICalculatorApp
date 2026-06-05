package mono.android.app;

public class ApplicationRegistration {

	public static void registerApplications ()
	{
				// Application and Instrumentation ACWs must be registered first.
		mono.android.Runtime.register ("zaleskjn_BMICalculatorApp.MainApplication, zaleskjn_BMICalculatorApp, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", crc6461c219dfc21e561e.MainApplication.class, crc6461c219dfc21e561e.MainApplication.__md_methods);
		mono.android.Runtime.register ("Microsoft.Maui.MauiApplication, Microsoft.Maui, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", crc6488302ad6e9e4df1a.MauiApplication.class, crc6488302ad6e9e4df1a.MauiApplication.__md_methods);
		
	}
}
