namespace Client.DTOs;

public class CustomerListDTO
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Addresses { get; set; }
    public string? CarTransactions { get; set; }
}
