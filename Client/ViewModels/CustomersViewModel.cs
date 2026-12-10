
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Mappings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _customerRepo;
    private readonly MainViewModel? _mainWindowViewModel;


    private int _customerId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<CustomerListDTO> Customers { get; set; } = [];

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
    private async Task Delete(int id)
    {
        try
        {
            _customerId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;

        try
        {
            _mainWindowViewModel!.IsBusy = true;
            //TODO uncomment this when DTO' exists
            var entities = await _customerRepo.ListAsync(new CustomerSpecification());

            Customers = new ObservableCollection<CustomerListDTO>(
                entities.Select(c => c.MapTo()).ToList()
                );

            var customers = await _customerRepo!.ListAsync(new CustomerSpecification());

            var customer = customers.FirstOrDefault(c => c.Id == _customerId);

            if (customer is not null)
            {
                customer.Addresses.Clear();

                _customerRepo.Delete(customer);
                await _customerRepo!.SaveAllAsync();

                await LoadCustomers();
            }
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
    private void Cancel()
    {
        Console.WriteLine("Jasååå, du ångrar dig, fegis!");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Edit(int id)
    {
        _mainWindowViewModel!.GoToCustomerDetailsCommand.Execute(id);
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

                if (!string.IsNullOrWhiteSpace(SearchValue))
                {
                    customers = customers
                        .Where(c =>
                            c.FirstName.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            c.LastName.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            c.Email.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            (c.Phone != null &&
                            c.Phone.Contains(SearchValue, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }

                Customers = new ObservableCollection<CustomerListDTO>(
                    customers.Select(customer => new CustomerListDTO
                    {
                        FirstName = customer.FirstName,
                        LastName = customer.LastName,
                        Email = customer.Email
                    }));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            Console.WriteLine("INNER EXCEPTION:");
            Console.WriteLine(ex.InnerException?.ToString());
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}
