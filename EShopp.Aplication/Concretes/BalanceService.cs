using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using System.Threading.Tasks;

namespace EShopp.Aplication.Concretes
{
    public class BalanceService : IBalanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BalanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<decimal> GetBalanceAsync()
        {
            var balance = await _unitOfWork.Balances.GetBalanceAsync();
            return balance.TotalAmount;
        }

        public async Task UpdateBalanceAsync(decimal amount)
        {
            var balance = await _unitOfWork.Balances.GetBalanceAsync();
            balance.TotalAmount = amount;
            _unitOfWork.Balances.Update(balance);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}