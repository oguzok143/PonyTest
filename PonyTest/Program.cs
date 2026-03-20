using Avalonia;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PonyTest.Models;
using PonyTest.ViewModels;
using PonyTest.Views;

namespace PonyTest;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json").AddEnvironmentVariables();
            })
            .ConfigureServices((context, service) =>
            {
                service.Configure<DBSettings>(context.Configuration.GetSection("DBSettings"));
                service.AddTransient<TestRepository>();
                service.AddTransient<MainWindow>();
                service.AddTransient<MainWindowViewModel>();
                service.AddTransient<TestWindow>();
                service.AddTransient<TestWindowViewModel>();
                service.AddSingleton<TestRepository>();
                service.AddSingleton<QuestionRepository>();
                service.AddSingleton<ResultRepository>();
            }).Build();
        
        BuildAvaloniaApp(host.Services)
            .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp(IServiceProvider hostServices)
        => AppBuilder.Configure(() => new App(hostServices))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}