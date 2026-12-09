using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Client.Factories;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;
    private readonly CarsDbContext _context;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }
    public MainViewModel()
    {

    }
    public MainViewModel(CarsDbContext context, PageViewFactory pageViewFactory)
    {
        _context = context;
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Home);
    [RelayCommand]
    private void GoToCars() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Cars);
    [RelayCommand]
    private void GoToCustomers() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Customers);



}
