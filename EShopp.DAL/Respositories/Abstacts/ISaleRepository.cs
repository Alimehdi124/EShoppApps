using EShopp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EShopp.DAL.Respositories.Abstacts
{
    public interface ISaleRepository : IGenericRepository<Sale>
    {
        Task<IEnumerable<Sale>> GetAllWithOrderAsync();
    }
}