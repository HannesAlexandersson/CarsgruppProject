using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using System.Collections.ObjectModel;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<Customer> customers = [];

    public CustomersViewModel()
    {
        Customers.Add(new Customer
        {
            FirstName = "Kalle",
            LastName = "Anka",
            Email = "kalle.anka@test.se"
        });
    }
}
