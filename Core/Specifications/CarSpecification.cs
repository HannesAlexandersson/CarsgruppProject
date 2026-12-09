using Core.Entities;

namespace Core.Specifications;

public class CarSpecification : BaseSpecification<Car>
{
    public CarSpecification()
    {
        AddInclude(c => c.Manufacturer);
    }
}