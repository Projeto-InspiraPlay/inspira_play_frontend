using Microsoft.Extensions.Logging;
using InspiraPlayApp.Services;
using InspiraPlayApp.ViewModels;
using InspiraPlayApp.Views;

namespace InspiraPlayApp;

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

		// Registrar serviços
		builder.Services.AddSingleton<IApiService, ApiService>();
		builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
		builder.Services.AddSingleton<ICategoriaService, CategoriaService>();

		// Registrar ViewModels
		builder.Services.AddTransient<UsuarioViewModel>();
		builder.Services.AddTransient<CategoriaViewModel>();

		// Registrar páginas
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<UsuariosPage>();
		builder.Services.AddTransient<CategoriasPage>();
		builder.Services.AddTransient<ConteudosPage>();
		builder.Services.AddTransient<PlaylistsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
