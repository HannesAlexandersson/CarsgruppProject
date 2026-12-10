using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;





using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddScoped<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<CarsViewModel>();
        collection.AddTransient<CustomersViewModel>();
        collection.AddTransient<CustomerDetailsViewModel>();
        collection.AddTransient<CarDetailsViewModel>();
        collection.AddTransient<AddCarViewModel>();
        collection.AddTransient<AddCustomerViewModel>();

        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Cars => c.GetRequiredService<CarsViewModel>(),
            PageViewsEnum.Customers => c.GetRequiredService<CustomersViewModel>(),
            PageViewsEnum.EditCustomer => c.GetRequiredService<CustomerDetailsViewModel>(),
            PageViewsEnum.EditCar => c.GetRequiredService<CarDetailsViewModel>(),
            PageViewsEnum.AddCar => c.GetRequiredService<AddCarViewModel>(),
            PageViewsEnum.AddCustomer => c.GetRequiredService<AddCustomerViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
