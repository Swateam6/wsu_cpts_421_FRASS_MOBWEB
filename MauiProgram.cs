using Microsoft.Extensions.Logging;
using MOBWEB_TEST.Location;
using MOBWEB_TEST.Screens;
using MOBWEB_TEST.sqllite;
using CommunityToolkit.Maui;
namespace MOBWEB_TEST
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
            builder.Services.AddSingleton<LocalDbService>();
            builder.Services.AddSingleton<LocationService>();

            // Register Screens (CRITICAL FOR NAVIGATION)
            builder.Services.AddTransient<EntryScreen>();
            builder.Services.AddTransient<PlotCoordinateSet>();
            builder.Services.AddTransient<PlotHabitatTypeScreen>();

            #if DEBUG
            builder.Logging.AddDebug();
            #endif

            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("UnderlineColor", (handler, view) =>
            {
            #if ANDROID
                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Gray);
            #endif
            });

            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("UnderlineColor", (handler, view) =>
            {
            #if ANDROID
                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Gray);
            #endif
            });
            return builder.Build();
        }
    }
}
