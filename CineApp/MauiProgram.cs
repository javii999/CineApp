using Microsoft.Extensions.Logging;
using CineApp.VistaModelos;
using CineApp.Vistas;
using Microsoft.Maui.Hosting;

namespace CineApp
{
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

            builder.Services.AddSingleton<PeliculasVistaModelo>();                
            builder.Services.AddTransient<Principal>();
            builder.Services.AddTransient<Alta>();
            builder.Services.AddTransient<Consulta>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}


