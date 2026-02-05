using EShopp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EShopp.Aplication.Abstacts
{
    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetAllSalesAsync();
        Task<Sale> CreateSaleFromOrderAsync(int orderId);
    }
}