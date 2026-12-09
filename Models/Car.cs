using System;

namespace carsgruppProject.Models;

public class Car
{
    public int Id { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int ModelYear { get; set; }
    public required string RegistrationNumber { get; set; }
    public string Color { get; set; }
    public int Doors { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public bool HasWinterTires { get; set; }
    public bool HasSummerTires { get; set; }
    public int NumberOfKeys { get; set; }
    public bool HasAllKeys { get; set; }
}
