using EShopp.DAL.UnitOfWork;
using EShopp.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddOrderAsync(Dictionary<int, int> productQuantities)
    {
        var order = new Order();
        decimal total = 0;

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        foreach (var item in productQuantities.Where(pq => pq.Value > 0))
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.Key);
            if (product == null) continue;

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Value,
                UnitPrice = product.Price
            };

            total += product.Price * item.Value;
            await _unitOfWork.OrderItems.AddAsync(orderItem);
        }

        order.TotalPrice = total;
        _unitOfWork.Orders.Update(order);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _unitOfWork.Orders.GetAllWithItemsAsync();
    }

    public async Task RemoveOrderAsync(int id)
    {
        var saleExists = (await _unitOfWork.Sales.GetAllAsync())
            .Any(s => s.OrderId == id);

        if (saleExists)
        {
            throw new System.Exception("Cannot delete an order that has been sold!");
        }

        var items = await _unitOfWork.OrderItems.GetByOrderIdAsync(id);
        _unitOfWork.OrderItems.RemoveRange(items);

        _unitOfWork.Orders.Delete(id);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Order> GetOrderByIdAsync(int id)
    {
        var orders = await _unitOfWork.Orders.GetAllWithItemsAsync();
        return orders.FirstOrDefault(o => o.Id == id);
    }

    public async Task<bool> ProcessOrderPurchaseAsync(int orderId, decimal currentBalance)
    {
        var order = await GetOrderByIdAsync(orderId);
        if (order == null) return false;

        var existingSale = (await _unitOfWork.Sales.GetAllAsync())
            .FirstOrDefault(s => s.OrderId == orderId);

        if (existingSale != null) return false;

        var sale = new Sale { OrderId = orderId };
        await _unitOfWork.Sales.AddAsync(sale);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}