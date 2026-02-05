using EShopp.Domain.Entities;

public interface IOrderItemRepository
{
    Task AddAsync(OrderItem orderItem);
    Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
    void RemoveRange(IEnumerable<OrderItem> items);
}
