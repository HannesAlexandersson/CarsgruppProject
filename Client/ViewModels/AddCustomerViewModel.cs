using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Automation.Peers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddCustomerViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _customerRepo;
    private readonly MainViewModel? _mainWindowViewModel;


    [ObservableProperty]
    public partial ObservableCollection<Customer> Customers { get; set; }
    [ObservableProperty]
    public partial string FirstName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string LastName { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    public AddCustomerViewModel() 
    {
        PageTitle = "Lägg till kund";
    }

    public AddCustomerViewModel(IGenericRepository<Customer> repo, MainViewModel mainViewModel)
    {
        _mainWindowViewModel = mainViewModel;
        _customerRepo = repo;
        PageTitle = "Lägg till kund";
    }
    public async Task Init()
    {
        await LoadCustomers();
    }

    private async Task LoadCustomers()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var customers = await _customerRepo!.ListAllAsync();

            Customers = new ObservableCollection<Customer>(customers);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        Customer customer = new()
        {
            FirstName = FirstName,
            LastName = LastName,
            Email = Email
        };

        _customerRepo.Add(customer);
        await _customerRepo.SaveAllAsync();

        ClearData();
    }

    private void ClearData()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
    }
}
