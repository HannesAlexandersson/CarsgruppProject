using Core.Enums;

namespace Core.Entities;

// varje CarTransaction referear till en kund och en bil, båda kan ha flera transaktioner!!
public class CarTransaction : BaseEntity
{
    public int CarId { get; set; }
    public Car Car { get; set; } = null!;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public required TransactionTypeEnum TransactionType { get; set; } // sälj eller köp
    public DateTime TransactionDate { get; set; }
    public decimal Price { get; set; }

}
