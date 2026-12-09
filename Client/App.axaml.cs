
using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Helpers;
using Client.Views;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Client;

public partial class App : Application
{
    private IServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            var connectionString = configuration.GetConnectionString("pgsql");

            var services = new ServiceCollection();

            services.AddDbContext<CarsDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddServices();

            _serviceProvider = services.BuildServiceProvider();

            var viewModel = _serviceProvider.GetRequiredService<ViewModels.MainViewModel>();

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
