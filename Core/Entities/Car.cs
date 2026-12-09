namespace Core.Entities;

public class Car : BaseEntity
{
    public required string Make { get; set; }
    public required string Model { get; set; }
    public required int ModelYear { get; set; }
    public required string RegistrationNumber { get; set; }
    public required string Color { get; set; }
    public int Doors { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public bool HasWinterTires { get; set; }
    public bool HasSummerTires { get; set; }
    public int NumberOfKeys { get; set; }
    public bool HasAllKeys { get; set; }
    // reference and navigational proeprties to manufactoerer tables
    public int ManufacturerId { get; set; }
    public required Manufacturer Manufacturer { get; set; }
}