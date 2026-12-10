using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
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
                SelectedManufacturer = Car.Manufacturer;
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