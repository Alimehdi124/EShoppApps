using System.Threading.Tasks;

namespace EShopp.Aplication.Abstacts
{
    public interface IBalanceService
    {
        Task<decimal> GetBalanceAsync();
        Task UpdateBalanceAsync(decimal amount);
    }
}