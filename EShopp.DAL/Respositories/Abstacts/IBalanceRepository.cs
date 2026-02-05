using EShopp.Domain.Entities;
using System.Threading.Tasks;

namespace EShopp.DAL.Respositories.Abstacts
{
    public interface IBalanceRepository : IGenericRepository<Balance>
    {
        Task<Balance> GetBalanceAsync();
    }
}