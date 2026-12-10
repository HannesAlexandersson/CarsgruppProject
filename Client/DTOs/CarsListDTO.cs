using System.Collections.Generic;
using Core.Entities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Client.DTOs;

public class CarsListDTO
{
    public int Id { get; set; }
    public required string Model { get; set; }
    public required int ModelYear { get; set; }
    public required string RegistrationNumber { get; set; }
    public required string Color { get; set; }
    public int Doors { get; set; }
    public decimal PurchasePrice { get; set; } // what the dealership paid
    public decimal SellingPrice { get; set; } // what the dealership sold for
    public bool HasWinterTires { get; set; }
    public bool HasSummerTires { get; set; }
    public int NumberOfKeys { get; set; }
    public bool HasAllKeys { get; set; }
    // reference and navigational proeprties to manufactoerer tables
    public int ManufacturerId { get; set; }
    public required string Manufacturer { get; set; }
    public string? CarTransactions { get; set; } 
}
