
using Client.DTOs;
using Core.Entities;

namespace Client.Mappings;

public static class CarMapping
{
    public static CarsListDTO MapTo(this Car car)
     {
         return new CarsListDTO
         {
             Id = car.Id,
             Model = car.Model,
             ModelYear = car.ModelYear,
             RegistrationNumber = car.RegistrationNumber,
             Color = car.Color,
             Doors = car.Doors,
             PurchasePrice = car.PurchasePrice,
             SellingPrice = car.SellingPrice,
             HasWinterTires = car.HasWinterTires,
             HasSummerTires = car.HasSummerTires,
             NumberOfKeys = car.NumberOfKeys,
             HasAllKeys = car.HasAllKeys,
             Manufacturer = car.Manufacturer is null ? "Saknas" : car.Manufacturer.Name
         };
     } 
}