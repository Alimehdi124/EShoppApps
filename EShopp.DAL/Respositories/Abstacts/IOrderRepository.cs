using EShopp.DAL.Respositories.Abstacts;
using EShopp.Domain.Entities;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetAllWithItemsAsync();
}
