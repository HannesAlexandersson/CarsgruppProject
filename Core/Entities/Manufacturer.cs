
namespace Core.Entities;

public class Manufacturer : BaseEntity
{
    public required string Name { get; set; }
    /*   public List<Car> Cars { get; set; } */ // TODO uncomment when CArs entity exist!

    public List<Address> Addresses { get; set; } = [];
}
