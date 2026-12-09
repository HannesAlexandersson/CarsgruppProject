using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly CarsDbContext _context;

    [ObservableProperty]
    private ViewModelBase currentView = new CustomersViewModel();

    public MainViewModel(CarsDbContext context)
    {
        _context = context;
    }


    public async Task TestDatabaseConnection()
    {
        try
        {
            await _context.Database.OpenConnectionAsync();

            Console.WriteLine("Database connection: True");

            await _context.Database.CloseConnectionAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database error: {ex}");
        }
    }
}
