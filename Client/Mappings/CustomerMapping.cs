using Client.DTOs;
using Core.Entities;

namespace Client.Mappings;

public static class CustomerMapping
{
    public static CustomerListDTO MapTo(this Customer customer)
     {
         return new CustomerListDTO
         {
             Id = customer.Id,
             FirstName = customer.FirstName,
             LastName = customer.LastName,
             Email = customer.Email,
             Phone = customer.Phone
         };
     } 
}