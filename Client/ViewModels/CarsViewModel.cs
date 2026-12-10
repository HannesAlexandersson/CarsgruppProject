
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

public partial class CarsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _carRepo;
    private readonly MainViewModel? _mainWindowViewModel;
    private int _carId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    /*  [ObservableProperty]
    public partial ObservableCollection<CarListDto> Cars { get; set; } = []; */ // TODO: when we have the DTOs uncomment this!!!

    [ObservableProperty]
    public partial ObservableCollection<Car> Cars { get; set; } = [];

    public CarsViewModel()
    {
        PageTitle = "Cars";
    }

    public CarsViewModel(IGenericRepository<Car> repo, MainViewModel mainViewModel)
    {
        PageTitle = "Cars";
        _carRepo = repo;
        _mainWindowViewModel = mainViewModel;

        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadCars();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            _carId = id;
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

            var car = await _carRepo!.FindByIdAsync(_carId);

            if (car is not null)
            {
                _carRepo.Delete(car);
                await _carRepo.SaveAllAsync();

                await LoadCars();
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
    private void Cancel()
    {
        Console.WriteLine("Jasååå, du ångrar dig, fegis!");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Edit(int id)
    {
        _mainWindowViewModel!.GoToCarDetailsCommand.Execute(id);
    }

    private async void Init()
    {
        await LoadCars();
    }

    private async Task LoadCars()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            if (_carRepo is not null)
            {
                var cars = await _carRepo.ListAsync(new CarSpecification());

                if (!string.IsNullOrWhiteSpace(SearchValue))
                {
                    cars = cars
                        .Where(c =>
                            c.RegistrationNumber.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            c.Manufacturer.Name.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            c.Model.Contains(SearchValue, StringComparison.OrdinalIgnoreCase) ||
                            c.Color.Contains(SearchValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // TODO: uncomment when DTOs exist
                // Cars = new ObservableCollection<CarListDto>(
                //     cars.Select(c => c.MapTo()).ToList()
                // );

                Cars = new ObservableCollection<Car>(cars);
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
