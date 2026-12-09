
namespace Core.Entities;

public class Manufacturer : BaseEntity
{
    public required string Name { get; set; }
    public List<Car> Cars { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
}
