using EShopp.DAL.Respositories.Abstacts;

namespace EShopp.DAL.UnitOfWork
{
    public interface IUnitOfWork
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        ISaleRepository Sales { get; }
        IBalanceRepository Balances { get; }

        Task<int> SaveChangesAsync();
    }
}