
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _customerRepo;
    private readonly MainViewModel? _mainWindowViewModel;


    private string _customerId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    /*  [ObservableProperty]
        public partial ObservableCollection<CustomerListDto> Customers { get; set; } = []; */ // TODO:when we have the DTO's uncomment this!!!
    [ObservableProperty]
    public partial ObservableCollection<Customer> Customers { get; set; } = [];

    public CustomersViewModel()
    {
        PageTitle = "Customers";

    }

    public CustomersViewModel(IGenericRepository<Customer> repo, MainViewModel mainViewModel)
    {
        PageTitle = "Customers";

        _customerRepo = repo;
        _mainWindowViewModel = mainViewModel;

        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadCustomers();
    }

    [RelayCommand]
    private async Task Delete(string id)
    {
        try
        {
            _customerId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
            // TODO add delete logic IE delete from db
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Cancel()
    {
        Console.WriteLine("Jasååå, du ångrar dig, fegis!");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private async Task Edit(int id)
    {
        var customer = await _customerRepo!.FindByIdAsync(id);
        if (customer is not null)
        {
            Console.WriteLine(customer.FirstName + customer.LastName); // TODO Add view singular view for cars
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
    }

    private async void Init()
    {
        await LoadCustomers();
    }

    private async Task LoadCustomers()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            if (_customerRepo is not null)
            {
                var customers = await _customerRepo.ListAllAsync();

                Customers = new ObservableCollection<Customer>(customers);

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}
