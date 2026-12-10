using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class CarDetailsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Car> _carRepo;

    [ObservableProperty]
    public partial Car Car { get; set; } = null!;

    public CarDetailsViewModel(IGenericRepository<Car> carRepo)
    {
        _carRepo = carRepo;
        PageTitle = "Car Details";
    }

    public async Task Init(int carId)
    {
        var car = await _carRepo.FindByIdAsync(carId);

        if (car is not null)
        {
            Car = car;
        }
    }
}
