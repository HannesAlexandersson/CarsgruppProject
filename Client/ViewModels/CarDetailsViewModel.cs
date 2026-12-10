
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class CarDetailsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _carRepo;
    private readonly IGenericRepository<Manufacturer>? _manufacturerRepo;
    private readonly MainViewModel? _mainWindowViewModel;

    private int _carId;

    [ObservableProperty]
    public partial Car Car { get; set; } = null!;

    [ObservableProperty]
    public partial ObservableCollection<Manufacturer> Manufacturers { get; set; } = [];

    [ObservableProperty]
    public partial Manufacturer? SelectedManufacturer { get; set; }

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<CarTransactionRow> Transactions { get; set; } = [];

    public bool HasTransactions => Transactions.Count > 0;

    public class CarTransactionRow
    {
        public string Date { get; set; } = string.Empty;
        public string Transaction { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
    }

    public CarDetailsViewModel()
    {
        PageTitle = "Redigera bil";
    }

    public CarDetailsViewModel(
        IGenericRepository<Car> carRepo,
        IGenericRepository<Manufacturer> manufacturerRepo,
        MainViewModel mainViewModel)
    {
        PageTitle = "Redigera bil";
        _carRepo = carRepo;
        _manufacturerRepo = manufacturerRepo;
        _mainWindowViewModel = mainViewModel;
    }

    public async Task Init(int carId)
    {
        _carId = carId;

        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var manufacturers = await _manufacturerRepo!.ListAllAsync();
            Manufacturers = new ObservableCollection<Manufacturer>(manufacturers);

            var cars = await _carRepo!.ListAsync(new CarSpecification());
            Car = cars.FirstOrDefault(c => c.Id == _carId)!;

            if (Car is not null)
            {
                SelectedManufacturer = Car.Manufacturer;

                Transactions = new ObservableCollection<CarTransactionRow>(
                    Car.CarTransactions
                        .OrderByDescending(t => t.TransactionDate)
                        .Select(t => new CarTransactionRow
                        {
                            Date = t.TransactionDate.ToString("yyyy-MM-dd"),

                            Transaction = t.TransactionType == TransactionTypeEnum.köp
                                ? "Inköp"
                                : "Försäljning",

                            Customer = $"{t.Customer.FirstName} {t.Customer.LastName}",

                            Price = $"{t.Price:N0} kr"
                        }));

                OnPropertyChanged(nameof(HasTransactions));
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

            if (Car is null || SelectedManufacturer is null)
                return;

            Car.Manufacturer = SelectedManufacturer;
            Car.ManufacturerId = SelectedManufacturer.Id;

            await _carRepo!.SaveAllAsync();

            _mainWindowViewModel.GoToCarsCommand.Execute(null);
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
