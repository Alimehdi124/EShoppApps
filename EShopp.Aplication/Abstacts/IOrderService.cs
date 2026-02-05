using EShopp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IOrderService
{
    Task AddOrderAsync(Dictionary<int, int> productQuantities);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task RemoveOrderAsync(int id);
    Task<Order> GetOrderByIdAsync(int id);
}