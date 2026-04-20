using Microsoft.Extensions.Logging;
using MetronomApp.Services;

namespace MetronomApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		// Register services
		// Use SoundPool for better performance with fast repeated sounds
		builder.Services.AddSingleton<IAudioService, SoundPoolAudioService>();
		builder.Services.AddSingleton<MetronomeService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
