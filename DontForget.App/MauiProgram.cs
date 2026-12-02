using DontForget.App.Services;
using DontForget.App.ViewModels;
using DontForget.App.Pages;
using Microsoft.Extensions.Logging;

namespace DontForget.App;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// L'émulateur Android voit le PC via 10.0.2.2 (localhost = l'émulateur lui-même).
		var apiBaseUrl = DeviceInfo.Platform == DevicePlatform.Android
			? "http://10.0.2.2:5062"
			: "https://localhost:7050";


		builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
		builder.Services.AddSingleton<NotesApiClient>();
		builder.Services.AddTransient<NotesViewModel>();
		builder.Services.AddTransient<NotesPage>();
		builder.Services.AddTransient<AddNoteViewModel>();
		builder.Services.AddTransient<AddNotePage>();
		builder.Services.AddTransient<EditNoteViewModel>();
		builder.Services.AddTransient<NoteDetailPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
