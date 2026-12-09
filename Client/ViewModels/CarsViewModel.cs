
using System;
using System.Collections.ObjectModel;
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
    private string _carId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    /*  [ObservableProperty]
     public partial ObservableCollection<CarListDto> Cars { get; set; } = []; */ // TODO:when we have the DTO's uncomment this!!!
    [ObservableProperty]
    public partial ObservableCollection<Car> Cars { get; set; } = []; // instead of this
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
    private async Task Delete(string id)
    {
        try
        {
            _carId = id;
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
        var car = await _carRepo!.FindByIdAsync(id);
        if (car is not null)
        {
            Console.WriteLine(car.Model); // TODO Add view singular view for cars
        }
        else
        {
            Console.WriteLine("Hittade inget!!!");
        }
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
                // OBS ListAllAsync WONT load the manufacturers!!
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