using Core.Entities;

namespace Core.Specifications;

public class CustomerSpecification : BaseSpecification<Customer>
{
    public CustomerSpecification()
    {
        AddInclude("Addresses.PostalCode.City");
    }
}
