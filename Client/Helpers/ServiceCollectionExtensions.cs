using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
/* using Core.Interfaces;
using Infrastructure.Repositories; */ // TODO uncomment when created
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        // TODO uncomment when we have the vm's
        /*  collection.AddTransient<CarsViewModel>();
         collection.AddTransient<CustomersViewModel>(); */
        /* collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); */

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            /*   PageViewsEnum.Cars => c.GetRequiredService<CarsViewModel>(),
              PageViewsEnum.Customers => c.GetRequiredService<CustomersViewModel>(), */ // TODO UNCOMMENT WHEN WE HAVE THE VMS
            _ => throw new InvalidOperationException()
        });
    }
}
