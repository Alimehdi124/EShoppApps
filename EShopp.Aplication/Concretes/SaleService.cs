using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using EShopp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EShopp.Aplication.Concretes
{
    public class SaleService : ISaleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Sale> CreateSaleFromOrderAsync(int orderId)
        {
            var sale = new Sale { OrderId = orderId };
            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.SaveChangesAsync();
            return sale;
        }

        public async Task<IEnumerable<Sale>> GetAllSalesAsync()
        {
            return await _unitOfWork.Sales.GetAllWithOrderAsync();
        }
    }
}