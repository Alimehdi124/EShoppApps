using EShopp.DAL.Context;
using EShopp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly EShoppDbContext _context;

    public OrderItemRepository(EShoppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(OrderItem orderItem)
    {
        await _context.OrderItems.AddAsync(orderItem);
    }

    public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
    {
        return await _context.OrderItems
            .Where(x => x.OrderId == orderId)
            .ToListAsync();
    }

    public void RemoveRange(IEnumerable<OrderItem> items)
    {
        _context.OrderItems.RemoveRange(items);
    }
}
