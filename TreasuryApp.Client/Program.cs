using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.ReactiveUI;
using Microsoft.Extensions.DependencyInjection;
using TreasuryApp.Client.ViewModels;
using TreasuryApp.Client.Services;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Controls;
using Microsoft.Extensions.Hosting;

namespace TreasuryApp.Client
{
    internal class Program
    {
        // Entry point
        [STAThread]
        public static void Main(string[] args)
        {
            var builder = BuildAvaloniaApp();

            // Configure DI
            var services = new ServiceCollection();
            services.AddHttpClient<ApiService>();
            var serviceProvider = services.BuildServiceProvider();
            App.ServiceProvider = serviceProvider;

            builder.AfterSetup(_ =>
            {
                App.ServiceProvider = serviceProvider;
            });

            builder.StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace()
                .UseReactiveUI();
    }
}