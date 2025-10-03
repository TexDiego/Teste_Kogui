using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Teste_Kogui.Models;
using Teste_Kogui.Pages;

namespace Teste_Kogui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<ChaveCorList>();

            builder.Services.AddTransient<Section_01>();
            builder.Services.AddTransient<Section_02>();
            builder.Services.AddTransient<Section_03>();

            return builder.Build();
        }
    }
}