using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using System;
using System.Collections.Generic;
using Core.Enums;


namespace Client.ViewModels;

public partial class CustomerDetailsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer> _customerRepo;
    private readonly MainViewModel? _mainWindowViewModel;
    private readonly IGenericRepository<Address>? _addressRepo;
    private readonly IGenericRepository<PostalCode>? _postalCodeRepo;
    private readonly IGenericRepository<City>? _cityRepo;
    private int _customerId;
    public bool HasTransactions => Transactions.Count > 0;
    [ObservableProperty]
    public partial bool ShowDialog { get; set; }
    [ObservableProperty]
    public partial Customer Customer { get; set; } = null!;

    [ObservableProperty]
    public partial ObservableCollection<EditableAddress> Addresses { get; set; } = [];
    public class EditableAddress
    {
        public int OriginalAddressId { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PostalCodeId { get; set; }
        public int AddressTypeId { get; set; }
    }
    public CustomerDetailsViewModel()
    {

    }
    public CustomerDetailsViewModel(
    IGenericRepository<Customer> customerRepo,
    IGenericRepository<Address> addressRepo,
    IGenericRepository<PostalCode> postalCodeRepo,
    IGenericRepository<City> cityRepo,
    MainViewModel mainViewModel)
    {
        PageTitle = "Customer Details";

        _customerRepo = customerRepo;
        _addressRepo = addressRepo;
        _postalCodeRepo = postalCodeRepo;
        _cityRepo = cityRepo;
        _mainWindowViewModel = mainViewModel;
    }
    [RelayCommand]
    private void Save()
    {
        ShowDialog = true;
    }

    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        await SaveChanges();
    }

    private async Task SaveChanges()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var postalCodes = await _postalCodeRepo!.ListAllAsync();
            var cities = await _cityRepo!.ListAllAsync();

            var updatedAddresses = new List<Address>();

            foreach (var editableAddress in Addresses)
            {
                var originalAddress = Customer.Addresses
                    .First(a => a.Id == editableAddress.OriginalAddressId);

                if (originalAddress.AddressLine == editableAddress.AddressLine &&
                    originalAddress.PostalCode.Code == editableAddress.PostalCode &&
                    originalAddress.PostalCode.City.Name == editableAddress.City)
                {
                    updatedAddresses.Add(originalAddress);
                    continue;
                }

                var city = cities.FirstOrDefault(c =>
                    c.Name == editableAddress.City);

                if (city is null)
                {
                    city = new City { Name = editableAddress.City };
                    _cityRepo.Add(city);
                    cities = cities.Append(city).ToList();
                }

                var postalCode = postalCodes.FirstOrDefault(p =>
                    p.Code == editableAddress.PostalCode);

                if (postalCode is not null &&
                    postalCode.CityId != city.Id &&
                    postalCode.City != city)
                {
                    throw new InvalidOperationException(
                        $"Postnummer {editableAddress.PostalCode} tillhör redan en annan ort.");
                }

                if (postalCode is null)
                {
                    postalCode = new PostalCode
                    {
                        Code = editableAddress.PostalCode,
                        City = city
                    };

                    _postalCodeRepo.Add(postalCode);
                    postalCodes = postalCodes.Append(postalCode).ToList();
                }

                var newAddress = new Address
                {
                    AddressLine = editableAddress.AddressLine,
                    PostalCode = postalCode,
                    AddressTypeId = editableAddress.AddressTypeId
                };

                _addressRepo!.Add(newAddress);
                updatedAddresses.Add(newAddress);
            }

            Customer.Addresses.Clear();

            foreach (var address in updatedAddresses)
                Customer.Addresses.Add(address);

            await _customerRepo!.SaveAllAsync();

            // Gå tillbaka till kundlistan efter att ändringarna sparats.
            _mainWindowViewModel.GoToCustomersCommand.Execute(null);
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

    public async Task Init(int customerId)
    {
        _customerId = customerId;
        await LoadCustomer(_customerId);
    }

    private async Task LoadCustomer(int customerId)
    {
        var customers = await _customerRepo!.ListAsync(new CustomerSpecification());
        Customer = customers.FirstOrDefault(c => c.Id == customerId)!;

        Transactions = new ObservableCollection<CustomerTransactionRow>(
            Customer.CarTransactions
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new CustomerTransactionRow
                {
                    Date = t.TransactionDate.ToString("yyyy-MM-dd"),

                    Transaction = t.TransactionType == TransactionTypeEnum.sälj
                        ? "Sålde bil"
                        : "Köpte bil",

                    Car = $"{t.Car.Manufacturer.Name} {t.Car.Model} ({t.Car.RegistrationNumber})",

                    Price = $"{t.Price:N0} kr"
                }));

        OnPropertyChanged(nameof(HasTransactions));

        Addresses = new ObservableCollection<EditableAddress>(
            Customer.Addresses.Select(a => new EditableAddress
            {
                OriginalAddressId = a.Id,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode.Code,
                City = a.PostalCode.City.Name,
                PostalCodeId = a.PostalCodeId,
                AddressTypeId = a.AddressTypeId
            }));
    }

    public class CustomerTransactionRow
    {
        public string Date { get; set; } = string.Empty;
        public string Transaction { get; set; } = string.Empty;
        public string Car { get; set; } = string.Empty;

        public string Price { get; set; } = string.Empty;
    }

    [ObservableProperty]
    public partial ObservableCollection<CustomerTransactionRow> Transactions { get; set; } = [];
}
