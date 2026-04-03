using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using RNetApp.Core.Interfaces;
using RNetApp.Infrastructure.FileSystem;
using RNetApp.Infrastructure.RInterop;

namespace RNetApp.UI;

public partial class App : Application
{
    private IServiceProvider? _serviceProvider;

    public new static App Current => (App)Application.Current;

    public IServiceProvider Services
    {
        get => _serviceProvider ?? throw new InvalidOperationException("Service provider not initialized");
    }

    public App()
    {
        _serviceProvider = BuildServiceProvider();
    }

    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        // Register Core services
        services.AddSingleton<IParser, AtlasFileParser>();
        services.AddSingleton<IModelRunner, RNetModelRunner>();

        // Register ViewModels and other UI services
        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // Initialization logic here
    }
}
