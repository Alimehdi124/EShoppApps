using EShopp.DAL.Context;
using EShopp.DAL.Respositories.Abstacts;
using EShopp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EShopp.DAL.Respositories.Concretes
{
    public class SaleRepository : GenericRepository<Sale>, ISaleRepository
    {
        public SaleRepository(EShoppDbContext context) : base(context) { }

        public async Task<IEnumerable<Sale>> GetAllWithOrderAsync()
        {
            return await _context.Set<Sale>()
                .Include(s => s.Order)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }
    }
}