
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddCarViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car>? _carRepo;
    private readonly IGenericRepository<Manufacturer>? _manufacturerRepo;
    private readonly MainViewModel? _mainWindowViewModel;

    [ObservableProperty]
    public partial Car Car { get; set; } = new()
    {
        Model = string.Empty,
        ModelYear = DateTime.Now.Year,
        RegistrationNumber = string.Empty,
        Color = string.Empty,
        Manufacturer = new Manufacturer { Name = string.Empty }
    };

    [ObservableProperty]
    public partial ObservableCollection<Manufacturer> Manufacturers { get; set; } = [];

    [ObservableProperty]
    public partial Manufacturer? SelectedManufacturer { get; set; }

    [ObservableProperty]
    public partial bool AddNewManufacturer { get; set; }

    [ObservableProperty]
    public partial string NewManufacturerName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    public AddCarViewModel()
    {
        PageTitle = "Lägg till bil";
    }

    public AddCarViewModel(
        IGenericRepository<Car> carRepo,
        IGenericRepository<Manufacturer> manufacturerRepo,
        MainViewModel mainViewModel)
    {
        PageTitle = "Lägg till bil";

        _carRepo = carRepo;
        _manufacturerRepo = manufacturerRepo;
        _mainWindowViewModel = mainViewModel;
    }

    public async Task Init()
    {
        await LoadManufacturers();
    }

    private async Task LoadManufacturers()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;

            var manufacturers = await _manufacturerRepo!.ListAllAsync();

            Manufacturers = new ObservableCollection<Manufacturer>(manufacturers);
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
    private void ShowPopUp()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Car.Model) ||
            Car.ModelYear <= 0 ||
            string.IsNullOrWhiteSpace(Car.RegistrationNumber) ||
            string.IsNullOrWhiteSpace(Car.Color))
        {
            ErrorMessage = "Fyll i alla obligatoriska fält.";
            return;
        }

        if (AddNewManufacturer && string.IsNullOrWhiteSpace(NewManufacturerName))
        {
            ErrorMessage = "Ange tillverkarens namn.";
            return;
        }

        if (!AddNewManufacturer && SelectedManufacturer is null)
        {
            ErrorMessage = "Välj en tillverkare.";
            return;
        }

        _mainWindowViewModel!.IsBusy = true;
        ShowDialog = true;
    }

    [RelayCommand]
    private async Task Confirm()
    {
        try
        {
            Manufacturer? manufacturer;

            if (AddNewManufacturer)
            {
                string name = NewManufacturerName.Trim();

                manufacturer = Manufacturers.FirstOrDefault(m =>
                    m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (manufacturer is null)
                {
                    manufacturer = new Manufacturer
                    {
                        Name = name
                    };

                    _manufacturerRepo!.Add(manufacturer);
                }
            }
            else
            {
                manufacturer = SelectedManufacturer;
            }

            if (manufacturer is null)
                return;

            Car.Manufacturer = manufacturer;
            Car.ManufacturerId = manufacturer.Id;

            _carRepo!.Add(Car);

            await _carRepo.SaveAllAsync();

            ClearData();
            ShowDialog = false;

            _mainWindowViewModel!.GoToCarsCommand.Execute(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            ErrorMessage = "Det gick inte att spara bilen.";
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }

    [RelayCommand]
    private void Abort()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void ClearData()
    {
        Car = new Car
        {
            Model = string.Empty,
            ModelYear = DateTime.Now.Year,
            RegistrationNumber = string.Empty,
            Color = string.Empty,
            Manufacturer = new Manufacturer { Name = string.Empty }
        };

        SelectedManufacturer = null;
        NewManufacturerName = string.Empty;
        AddNewManufacturer = false;
        ErrorMessage = string.Empty;
    }
}
