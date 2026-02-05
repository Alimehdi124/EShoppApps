using EShopp.DAL.Context;
using EShopp.DAL.Respositories.Concretes;
using EShopp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(EShoppDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetAllWithItemsAsync()
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .ToListAsync();
    }
}
