using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Views;
using Client.ViewModels;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;


namespace Client;

public partial class App : Application
{
    // OBS eventually när vi haar riktig Dependency injection så använder vi den istället för denna!!!
    private IServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {

        var collection = new ServiceCollection();

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainViewModel>();
        

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            var connectionString = configuration.GetConnectionString("pgsql");

            var services = new ServiceCollection();

            services.AddDbContext<CarsDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddTransient<MainViewModel>();

            _serviceProvider = services.BuildServiceProvider();

            var viewModel = _serviceProvider.GetRequiredService<MainViewModel>();

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };

            Console.WriteLine("Starting database test...");

            _ = viewModel.TestDatabaseConnection();
        }

        base.OnFrameworkInitializationCompleted();
    }
}