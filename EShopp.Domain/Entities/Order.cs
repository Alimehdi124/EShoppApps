namespace EShopp.Domain.Entities;

public class Order : BaseEntity
{
    public decimal TotalPrice { get; set; }

    // Navigation
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
